#include "chotam/geometry.hpp"

#include <cmath>
#include <stdexcept>

namespace chotam {
namespace {
bool finite_non_negative(double value) noexcept {
    return std::isfinite(value) && value >= 0.0;
}
}

bool Rect::is_valid() const noexcept {
    return std::isfinite(x) && std::isfinite(y) &&
        std::isfinite(width) && std::isfinite(height) &&
        width > 0.0 && height > 0.0;
}

bool PageGeometry::is_valid() const noexcept {
    if (!std::isfinite(page_size_pt.width) || !std::isfinite(page_size_pt.height) ||
        page_size_pt.width <= 0.0 || page_size_pt.height <= 0.0 ||
        !finite_non_negative(margins_pt.top) ||
        !finite_non_negative(margins_pt.right) ||
        !finite_non_negative(margins_pt.bottom) ||
        !finite_non_negative(margins_pt.left) ||
        !finite_non_negative(column_gutter_pt) || columns == 0 || columns > 32) {
        return false;
    }

    const double content_width = page_size_pt.width - margins_pt.left - margins_pt.right;
    const double content_height = page_size_pt.height - margins_pt.top - margins_pt.bottom;
    const double total_gutters = static_cast<double>(columns - 1) * column_gutter_pt;
    return content_width > total_gutters && content_height > 0.0;
}

Rect PageGeometry::content_rect() const {
    if (!is_valid()) {
        throw std::invalid_argument("Invalid page geometry");
    }

    return {
        margins_pt.left,
        margins_pt.top,
        page_size_pt.width - margins_pt.left - margins_pt.right,
        page_size_pt.height - margins_pt.top - margins_pt.bottom
    };
}

std::vector<Rect> PageGeometry::column_rects_rtl() const {
    const Rect content = content_rect();
    const double total_gutters = static_cast<double>(columns - 1) * column_gutter_pt;
    const double column_width = (content.width - total_gutters) / static_cast<double>(columns);

    std::vector<Rect> result;
    result.reserve(columns);
    for (unsigned index = 0; index < columns; ++index) {
        const double x = content.right() - column_width -
            static_cast<double>(index) * (column_width + column_gutter_pt);
        result.push_back({x, content.y, column_width, content.height});
    }
    return result;
}

Insets margins_for_page(double top, double bottom, double inside, double outside,
                        PageSide side, bool facing_pages) {
    if (!facing_pages) {
        return {top, outside, bottom, inside};
    }

    // In a facing-page document, the binding margin is on the right of a left page
    // and on the left of a right page.
    return side == PageSide::Right
        ? Insets{top, outside, bottom, inside}
        : Insets{top, inside, bottom, outside};
}

} // namespace chotam
