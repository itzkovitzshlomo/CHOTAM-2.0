#pragma once

#include "chotam/document.hpp"

#include <cstdint>
#include <string>
#include <string_view>
#include <vector>

#include <hb.h>

namespace chotam {

struct ShapedGlyph {
    std::uint32_t glyph_id{};
    std::uint32_t cluster_codepoint{};
    double x_advance_pt{};
    double y_advance_pt{};
    double x_offset_pt{};
    double y_offset_pt{};
};

struct ShapedRun {
    TextDirection direction{TextDirection::LeftToRight};
    std::vector<ShapedGlyph> glyphs;
    double advance_width_pt{};
};

class TextShaper {
public:
    // The supplied HarfBuzz font is borrowed and remains owned by the caller.
    // The shaper uses a private sub-font scaled to the requested point size.
    [[nodiscard]] static ShapedRun shape(
        std::u32string_view text,
        hb_font_t* font,
        double font_size_pt,
        TextDirection direction,
        std::string_view language = "he");
};

} // namespace chotam
