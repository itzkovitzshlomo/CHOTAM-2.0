#include "chotam/document.hpp"

#include <cmath>
#include <unordered_map>
#include <unordered_set>

namespace chotam {

std::vector<std::string> Document::validate() const {
    std::vector<std::string> errors;
    if (id.empty()) errors.emplace_back("Document ID must not be empty.");
    if (!page_geometry.is_valid()) errors.emplace_back("Page geometry is invalid.");
    if (page_count == 0) errors.emplace_back("A document must contain at least one page.");

    std::unordered_set<ObjectId> character_style_ids;
    for (const auto& style : character_styles) {
        if (style.id.empty() || !character_style_ids.insert(style.id).second)
            errors.emplace_back("Character style IDs must be non-empty and unique.");
        if (!std::isfinite(style.font_size_pt) || style.font_size_pt <= 0.0 ||
            !std::isfinite(style.tracking_pt))
            errors.emplace_back("Character style metrics are invalid.");
    }

    std::unordered_set<ObjectId> paragraph_style_ids;
    for (const auto& style : paragraph_styles) {
        if (style.id.empty() || !paragraph_style_ids.insert(style.id).second)
            errors.emplace_back("Paragraph style IDs must be non-empty and unique.");
        if (!std::isfinite(style.line_height_multiplier) || style.line_height_multiplier <= 0.0 ||
            !std::isfinite(style.space_before_pt) || style.space_before_pt < 0.0 ||
            !std::isfinite(style.space_after_pt) || style.space_after_pt < 0.0 ||
            !std::isfinite(style.first_line_indent_pt))
            errors.emplace_back("Paragraph style metrics are invalid.");
    }

    std::unordered_set<ObjectId> story_ids;
    for (const auto& story : stories) {
        if (story.id.empty() || !story_ids.insert(story.id).second)
            errors.emplace_back("Story IDs must be non-empty and unique.");
        for (const auto& paragraph : story.paragraphs) {
            if (!paragraph_style_ids.contains(paragraph.paragraph_style_id))
                errors.emplace_back("A paragraph references an unknown paragraph style.");
            if (!character_style_ids.contains(paragraph.character_style_id))
                errors.emplace_back("A paragraph references an unknown character style.");
        }
    }

    std::unordered_set<ObjectId> frame_ids;
    for (const auto& frame : text_frames) {
        if (frame.id.empty() || !frame_ids.insert(frame.id).second)
            errors.emplace_back("Text frame IDs must be non-empty and unique.");
        if (frame.page_index >= page_count)
            errors.emplace_back("A text frame references a page outside the document.");
        if (!frame.bounds_pt.is_valid())
            errors.emplace_back("Text frame bounds are invalid.");
        if (!story_ids.contains(frame.story_id))
            errors.emplace_back("A text frame references an unknown story.");
    }

    for (const auto& frame : text_frames) {
        if (frame.next_frame_id && !frame_ids.contains(*frame.next_frame_id))
            errors.emplace_back("A text frame links to an unknown next frame.");
        if (frame.next_frame_id && *frame.next_frame_id == frame.id)
            errors.emplace_back("A text frame cannot link to itself.");
    }

    return errors;
}

} // namespace chotam
