#pragma once

#include "chotam/shaping.hpp"
#include "chotam/text_analysis.hpp"

#include <cstddef>
#include <string>
#include <string_view>
#include <vector>

namespace chotam {

struct ComposedLine {
    // Half-open range in the original logical UTF-32 paragraph.
    std::size_t start_codepoint{};
    std::size_t length_codepoints{};
    double advance_width_pt{};
    ShapedRun shaped;
};

struct LineComposition {
    std::vector<ComposedLine> lines;
    std::size_t consumed_codepoints{};
    bool overflowed_unbreakable_word{};
};

class LineComposer {
public:
    // Initial implementation composes a single-direction paragraph using ICU
    // legal line-break opportunities and HarfBuzz-measured candidate widths.
    // Mixed-direction paragraphs and font fallback are intentionally rejected
    // until visual-run composition is implemented.
    [[nodiscard]] static LineComposition compose(
        std::u32string_view paragraph,
        hb_font_t* font,
        double font_size_pt,
        double available_width_pt,
        TextDirection direction,
        std::string_view language = "he");
};

} // namespace chotam
