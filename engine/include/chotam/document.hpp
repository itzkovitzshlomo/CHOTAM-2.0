#pragma once

#include "chotam/geometry.hpp"

#include <cstdint>
#include <optional>
#include <string>
#include <vector>

namespace chotam {

using ObjectId = std::string;

enum class TextDirection { Auto, LeftToRight, RightToLeft };
enum class ParagraphAlignment { Start, End, Center, Justified };

struct CharacterStyle {
    ObjectId id;
    std::string name;
    std::string font_family;
    double font_size_pt{11.0};
    bool bold{};
    bool italic{};
    double tracking_pt{};
    TextDirection direction{TextDirection::Auto};
};

struct ParagraphStyle {
    ObjectId id;
    std::string name;
    ParagraphAlignment alignment{ParagraphAlignment::Justified};
    double line_height_multiplier{1.0};
    double space_before_pt{};
    double space_after_pt{};
    double first_line_indent_pt{};
    bool keep_with_next{};
    bool keep_lines_together{};
};

struct Paragraph {
    std::u32string text;
    ObjectId paragraph_style_id;
    ObjectId character_style_id;
};

struct Story {
    ObjectId id;
    std::string name;
    std::vector<Paragraph> paragraphs;
};

struct TextFrame {
    ObjectId id;
    std::size_t page_index{};
    Rect bounds_pt;
    ObjectId story_id;
    std::optional<ObjectId> next_frame_id;
};

struct Document {
    ObjectId id;
    std::string name;
    PageGeometry page_geometry;
    std::size_t page_count{1};
    bool facing_pages{true};
    std::vector<CharacterStyle> character_styles;
    std::vector<ParagraphStyle> paragraph_styles;
    std::vector<Story> stories;
    std::vector<TextFrame> text_frames;

    // Returns validation errors; an empty vector means the model is structurally valid.
    [[nodiscard]] std::vector<std::string> validate() const;
};

} // namespace chotam
