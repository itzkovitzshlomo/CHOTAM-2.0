#include "chotam/line_composer.hpp"

#include <algorithm>
#include <cmath>
#include <stdexcept>

namespace chotam {

LineComposition LineComposer::compose(
    std::u32string_view paragraph,
    hb_font_t* font,
    double font_size_pt,
    double available_width_pt,
    TextDirection direction,
    std::string_view language) {

    if (font == nullptr) throw std::invalid_argument("A valid HarfBuzz font is required.");
    if (!std::isfinite(available_width_pt) || available_width_pt <= 0.0)
        throw std::invalid_argument("Available line width must be finite and positive.");
    if (direction == TextDirection::Auto)
        throw std::invalid_argument("Line composition requires an explicit paragraph direction.");
    if (paragraph.empty()) return {};

    const auto analysis = TextAnalyzer::analyze(
        paragraph, {direction, std::string(language)});

    if (analysis.visual_runs.size() != 1 ||
        analysis.visual_runs.front().start_codepoint != 0 ||
        analysis.visual_runs.front().length_codepoints != paragraph.size() ||
        analysis.visual_runs.front().direction != direction) {
        throw std::invalid_argument(
            "This line composer currently requires one uniform-direction text run.");
    }

    std::vector<std::size_t> boundaries;
    boundaries.reserve(analysis.line_breaks_codepoint.size() + 1U);
    for (const auto boundary : analysis.line_breaks_codepoint) {
        if (boundary > 0U && boundary <= paragraph.size())
            boundaries.push_back(boundary);
    }
    boundaries.push_back(paragraph.size());
    std::sort(boundaries.begin(), boundaries.end());
    boundaries.erase(std::unique(boundaries.begin(), boundaries.end()), boundaries.end());

    LineComposition result;
    std::size_t line_start = 0;
    while (line_start < paragraph.size()) {
        std::size_t best_end = 0;
        ShapedRun best_shape;
        std::size_t first_end = 0;
        ShapedRun first_shape;

        for (const auto candidate_end : boundaries) {
            if (candidate_end <= line_start) continue;

            auto candidate = TextShaper::shape(
                paragraph.substr(line_start, candidate_end - line_start),
                font, font_size_pt, direction, language);

            if (first_end == 0) {
                first_end = candidate_end;
                first_shape = candidate;
            }

            if (candidate.advance_width_pt <= available_width_pt) {
                best_end = candidate_end;
                best_shape = std::move(candidate);
            }
        }

        bool overflow = false;
        if (best_end == 0) {
            // An unbreakable word (or glyph cluster) is wider than the frame.
            // Keep it intact rather than splitting at an illegal position.
            best_end = first_end;
            best_shape = std::move(first_shape);
            overflow = best_shape.advance_width_pt > available_width_pt;
        }

        if (best_end <= line_start)
            throw std::runtime_error("Line composer failed to advance through the paragraph.");

        ComposedLine line;
        line.start_codepoint = line_start;
        line.length_codepoints = best_end - line_start;
        line.advance_width_pt = best_shape.advance_width_pt;
        line.shaped = std::move(best_shape);
        result.lines.push_back(std::move(line));

        result.overflowed_unbreakable_word |= overflow;
        line_start = best_end;
    }

    result.consumed_codepoints = line_start;
    return result;
}

} // namespace chotam
