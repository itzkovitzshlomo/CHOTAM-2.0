#include "chotam/document.hpp"
#include "chotam/geometry.hpp"

#include <cmath>
#include <cstdlib>
#include <iostream>
#include <string>

namespace {
int failures = 0;

void expect(bool condition, const std::string& message) {
    if (!condition) {
        std::cerr << "FAIL: " << message << '\n';
        ++failures;
    }
}

void test_default_page_geometry() {
    chotam::PageGeometry page;
    expect(page.is_valid(), "default page geometry is valid");
    const auto content = page.content_rect();
    expect(std::abs(content.x - page.margins_pt.left) < 0.001, "content begins after left margin");
    expect(content.width > 0.0 && content.height > 0.0, "content area has positive dimensions");
}

void test_rtl_columns_are_right_to_left() {
    chotam::PageGeometry page;
    page.columns = 3;
    const auto columns = page.column_rects_rtl();
    expect(columns.size() == 3, "three columns are returned");
    expect(columns[0].x > columns[1].x && columns[1].x > columns[2].x,
           "first RTL column is the rightmost");
    expect(std::abs(columns[0].right() - page.content_rect().right()) < 0.001,
           "first RTL column aligns with the right content edge");
}

void test_facing_page_margins() {
    const auto right = chotam::margins_for_page(10, 12, 30, 20, chotam::PageSide::Right, true);
    const auto left = chotam::margins_for_page(10, 12, 30, 20, chotam::PageSide::Left, true);
    expect(right.left == 30 && right.right == 20, "right page has inside margin on the left");
    expect(left.left == 20 && left.right == 30, "left page has inside margin on the right");
}

void test_invalid_geometry_is_rejected() {
    chotam::PageGeometry page;
    page.columns = 0;
    expect(!page.is_valid(), "zero columns are invalid");
}

void test_document_validation() {
    chotam::Document document;
    document.id = "doc-1";
    document.character_styles.push_back({"char-1", "Default", "Frank Ruhl CLM", 11.0});
    document.paragraph_styles.push_back({"para-1", "Body"});
    document.stories.push_back({"story-1", "Main", {{U"שלום עולם", "para-1", "char-1"}}});
    document.text_frames.push_back({"frame-1", 0, {10, 10, 200, 300}, "story-1", std::nullopt});
    document.page_count = 1;
    expect(document.validate().empty(), "valid document model passes validation");

    document.stories[0].paragraphs[0].paragraph_style_id = "missing";
    expect(!document.validate().empty(), "unknown paragraph style is reported");

    document.stories[0].paragraphs[0].paragraph_style_id = "para-1";
    document.text_frames[0].page_index = 1;
    expect(!document.validate().empty(), "frame referencing a missing page is reported");
}
}

int main() {
    test_default_page_geometry();
    test_rtl_columns_are_right_to_left();
    test_facing_page_margins();
    test_invalid_geometry_is_rejected();
    test_document_validation();

    if (failures != 0) {
        std::cerr << failures << " test(s) failed.\n";
        return EXIT_FAILURE;
    }
    std::cout << "All Chotam engine tests passed.\n";
    return EXIT_SUCCESS;
}
