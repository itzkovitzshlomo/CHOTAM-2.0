#include "chotam/line_composer.hpp"

#include <algorithm>
#include <cmath>
#include <stdexcept>
#include <utility>

namespace chotam {
namespace {

struct MeasuredLine {
    double width_pt{};
    std::vector<ComposedVisualRun> visual_runs;
};

MeasuredLine shape_visual_runs(
    std::u32string_view text,
    std::size_t source_start,
    hb_font_t* font,
    double font_size_pt,
    TextDirection base_direction,
    std::string_view language) {

    const auto analysis = TextAnalyzer::analyze(
        text, {base_direction, std::string(language)});

    MeasuredLine measured;
    measured.visual_runs.reserve(analysis.visual_runs.size());

    double x = 0.0;
    std::size_t covered_codepoints = 0;
    for (const auto& run : analysis.visual_runs) {
        if (run.length_codepoints == 0 ||
            run.start_codepoint > text.size() ||
            run.length_codepoints > text.size() - run.start_codepoint) {
            throw std::runtime_error("ICU returned an invalid BiDi run range.");
        }

        auto shaped = TextShaper::shape(
            text.substr(run.start_codepoint, run.length_codepoints),
            font, font_size_pt, run.direction, language);

        ComposedVisualRun visual_run;
        visual_run.start_codepoint = source_start + run.start_codepoint;
        visual_run.length_codepoints = run.length_codepoints;
        visual_run.direction = run.direction;
        visual_run.x_offset_pt = x;
        visual_run.shaped = std::move(shaped);
        x += visual_run.shaped.advance_width_pt;
        measured.visual_runs.push_back(std::move(visual_run));
        covered_codepoints += run.length_codepoints;
    }

    if (covered_codepoints != text.size()) {
        throw std::runtime_error("ICU BiDi runs do not cover the complete line.");
    }

    measured.width_pt = x;
    return measured;
}

} // namespace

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
    if (paragraph.empty()) return {};

    const auto analysis = TextAnalyzer::analyze(
        paragraph, {direction, std::string(language)});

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
        MeasuredLine best_measurement;
        std::size_t first_end = 0;
        MeasuredLine first_measurement;

        for (const auto candidate_end : boundaries) {
            if (candidate_end <= line_start) continue;

            auto candidate = shape_visual_runs(
                paragraph.substr(line_start, candidate_end - line_start),
                line_start, font, font_size_pt, direction, language);

            if (first_end == 0) {
                first_end = candidate_end;
                first_measurement = candidate;
            }

            if (candidate.width_pt <= available_width_pt) {
                best_end = candidate_end;
                best_measurement = std::move(candidate);
            }
        }

        bool overflow = false;
        if (best_end == 0) {
            // Preserve an unbreakable word/segment instead of splitting at an
            // illegal position; report when it exceeds the available measure.
            best_end = first_end;
            best_measurement = std::move(first_measurement);
            overflow = best_measurement.width_pt > available_width_pt;
        }

        if (best_end <= line_start)
            throw std::runtime_error("Line composer failed to advance through the paragraph.");

        ComposedLine line;
        line.start_codepoint = line_start;
        line.length_codepoints = best_end - line_start;
        line.advance_width_pt = best_measurement.width_pt;
        line.visual_runs = std::move(best_measurement.visual_runs);
        result.lines.push_back(std::move(line));

        result.overflowed_unbreakable_word |= overflow;
        line_start = best_end;
    }

    result.consumed_codepoints = line_start;
    return result;
}

} // namespace chotam
