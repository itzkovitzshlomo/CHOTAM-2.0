#include "chotam/shaping.hpp"

#include <hb-ot.h>

#include <cmath>
#include <limits>
#include <vector>
#include <memory>
#include <stdexcept>

namespace chotam {
namespace {

struct BufferDeleter {
    void operator()(hb_buffer_t* value) const noexcept { if (value) hb_buffer_destroy(value); }
};
struct FontDeleter {
    void operator()(hb_font_t* value) const noexcept { if (value) hb_font_destroy(value); }
};
using BufferHandle = std::unique_ptr<hb_buffer_t, BufferDeleter>;
using FontHandle = std::unique_ptr<hb_font_t, FontDeleter>;

hb_direction_t to_hb_direction(TextDirection direction) {
    return direction == TextDirection::RightToLeft ? HB_DIRECTION_RTL : HB_DIRECTION_LTR;
}

} // namespace

ShapedRun TextShaper::shape(std::u32string_view text, hb_font_t* font,
                            double font_size_pt, TextDirection direction,
                            std::string_view language) {
    if (font == nullptr) throw std::invalid_argument("A valid HarfBuzz font is required.");
    if (!std::isfinite(font_size_pt) || font_size_pt <= 0.0 || font_size_pt > 1000.0)
        throw std::invalid_argument("Font size must be a finite value between 0 and 1000 points.");
    if (text.size() > static_cast<std::size_t>(std::numeric_limits<int>::max()))
        throw std::length_error("Text run is too long for HarfBuzz.");

    ShapedRun result;
    result.direction = direction;

    BufferHandle buffer(hb_buffer_create());
    if (!buffer) throw std::runtime_error("HarfBuzz could not create a shaping buffer.");

    FontHandle scaled_font(hb_font_create_sub_font(font));
    if (!scaled_font) throw std::runtime_error("HarfBuzz could not create a font instance.");

    const int scale = static_cast<int>(std::lround(font_size_pt * 64.0));
    hb_font_set_scale(scaled_font.get(), scale, scale);

    std::vector<std::uint32_t> codepoints;
    codepoints.reserve(text.size());
    for (const char32_t value : text) {
        if (value > 0x10FFFF || (value >= 0xD800 && value <= 0xDFFF))
            throw std::invalid_argument("Text contains an invalid Unicode scalar value.");
        codepoints.push_back(static_cast<std::uint32_t>(value));
    }

    hb_buffer_set_direction(buffer.get(), to_hb_direction(direction));
    hb_buffer_set_language(buffer.get(),
        hb_language_from_string(language.data(), static_cast<int>(language.size())));
    hb_buffer_add_utf32(buffer.get(), codepoints.data(),
        static_cast<int>(codepoints.size()), 0, static_cast<int>(codepoints.size()));
    hb_buffer_guess_segment_properties(buffer.get());

    hb_shape(scaled_font.get(), buffer.get(), nullptr, 0);

    unsigned int info_count = 0;
    unsigned int position_count = 0;
    const hb_glyph_info_t* infos = hb_buffer_get_glyph_infos(buffer.get(), &info_count);
    const hb_glyph_position_t* positions = hb_buffer_get_glyph_positions(buffer.get(), &position_count);
    if (info_count != position_count) throw std::runtime_error("HarfBuzz returned inconsistent glyph data.");

    result.glyphs.reserve(info_count);
    for (unsigned int i = 0; i < info_count; ++i) {
        const auto& pos = positions[i];
        ShapedGlyph glyph;
        glyph.glyph_id = infos[i].codepoint;
        glyph.cluster_codepoint = infos[i].cluster;
        glyph.x_advance_pt = static_cast<double>(pos.x_advance) / 64.0;
        glyph.y_advance_pt = static_cast<double>(pos.y_advance) / 64.0;
        glyph.x_offset_pt = static_cast<double>(pos.x_offset) / 64.0;
        glyph.y_offset_pt = static_cast<double>(pos.y_offset) / 64.0;
        result.advance_width_pt += glyph.x_advance_pt;
        result.glyphs.push_back(glyph);
    }

    return result;
}

} // namespace chotam
