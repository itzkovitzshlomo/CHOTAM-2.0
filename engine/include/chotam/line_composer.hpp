#pragma once

#include "chotam/shaping.hpp"
#include "chotam/text_analysis.hpp"

#include <cstddef>
#include <string>
#include <string_view>
#include <vector>

namespace chotam {

struct ComposedVisualRun {
    // Logical source range; visual_runs themselves are stored in visual order.
    std::size_t start_codepoint{};
    std::size_t length_codepoints{};
    TextDirection direction{TextDirection::LeftToRight};
    double x_offset_pt{};
    ShapedRun shaped;
};

struct ComposedLine {
    // Half-open range in the original logical UTF-32 paragraph.
    std::size_t start_codepoint{};
    std::size_t length_codepoints{};
    double advance_width_pt{};
    std::vector<ComposedVisualRun> visual_runs;
};

struct LineComposition {
    std::vector<ComposedLine> lines;
    std::size_t consumed_codepoints{};
    bool overflowed_unbreakable_word{};
};

class LineComposer {
public:
    // Composes paragraphs containing mixed-direction text. ICU determines
    // visual BiDi runs and legal break points; HarfBuzz shapes each run.
    // direction is the paragraph base direction and may be Auto.
    [[nodiscard]] static LineComposition compose(
        std::u32string_view paragraph,
        hb_font_t* font,
        double font_size_pt,
        double available_width_pt,
        TextDirection direction,
        std::string_view language = "he");
};

} // namespace chotam
