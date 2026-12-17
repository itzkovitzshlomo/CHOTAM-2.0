#pragma once

#include <vector>

namespace chotam {

struct Point {
    double x{};
    double y{};
};

struct Size {
    double width{};
    double height{};
};

struct Rect {
    double x{};
    double y{};
    double width{};
    double height{};

    [[nodiscard]] double right() const noexcept { return x + width; }
    [[nodiscard]] double bottom() const noexcept { return y + height; }
    [[nodiscard]] bool is_valid() const noexcept;
};

struct Insets {
    double top{};
    double right{};
    double bottom{};
    double left{};
};

enum class PageSide {
    Right,
    Left
};

struct PageGeometry {
    Size page_size_pt{481.89, 680.31}; // 17 x 24 cm, points
    Insets margins_pt{62.36, 56.69, 62.36, 70.87}; // top, right, bottom, left
    unsigned columns{2};
    double column_gutter_pt{14.17};

    [[nodiscard]] Rect content_rect() const;
    // Hebrew/RtL reading order: the first column is the rightmost column.
    [[nodiscard]] std::vector<Rect> column_rects_rtl() const;
    [[nodiscard]] bool is_valid() const noexcept;
};

[[nodiscard]] Insets margins_for_page(
    double top,
    double bottom,
    double inside,
    double outside,
    PageSide side,
    bool facing_pages);

} // namespace chotam
