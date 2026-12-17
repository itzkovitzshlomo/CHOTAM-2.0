#include "chotam/text_analysis.hpp"
#include "chotam/shaping.hpp"

#include <cstdlib>
#include <iostream>
#include <string>

namespace {
int failures = 0;
void expect(bool value, const std::string& message) {
    if (!value) { std::cerr << "FAIL: " << message << '\n'; ++failures; }
}

void test_hebrew_bidi_run() {
    const auto result = chotam::TextAnalyzer::analyze(U"שלום עולם",
        {chotam::TextDirection::Auto, "he"});
    expect(!result.visual_runs.empty(), "Hebrew text produces a BiDi run");
    expect(result.visual_runs.front().direction == chotam::TextDirection::RightToLeft,
           "Hebrew paragraph is detected as right-to-left");
}

void test_mixed_direction_runs() {
    const auto result = chotam::TextAnalyzer::analyze(U"שלום ABC 123 עולם",
        {chotam::TextDirection::Auto, "he"});
    bool has_rtl = false;
    bool has_ltr = false;
    for (const auto& run : result.visual_runs) {
        has_rtl |= run.direction == chotam::TextDirection::RightToLeft;
        has_ltr |= run.direction == chotam::TextDirection::LeftToRight;
        expect(run.length_codepoints > 0, "BiDi run has a non-empty codepoint range");
    }
    expect(has_rtl && has_ltr, "mixed Hebrew and Latin text produces both directions");
}

void test_combining_marks_keep_codepoint_mapping() {
    const auto result = chotam::TextAnalyzer::analyze(U"שָׁלוֹם",
        {chotam::TextDirection::Auto, "he"});
    expect(!result.visual_runs.empty(), "vocalized Hebrew is analyzed");
    for (const auto& run : result.visual_runs)
        expect(run.start_codepoint + run.length_codepoints <= 7,
               "UTF-16 offsets map back to valid UTF-32 codepoint ranges");
}

void test_empty_text() {
    const auto result = chotam::TextAnalyzer::analyze(U"");
    expect(result.visual_runs.empty() && result.line_breaks_codepoint.empty(),
           "empty text produces no runs or line breaks");
}

void test_shaper_rejects_missing_font() {
    bool rejected = false;
    try {
        (void)chotam::TextShaper::shape(U"שלום", nullptr, 11.0,
            chotam::TextDirection::RightToLeft);
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    expect(rejected, "shaper rejects a null font");
}
}

int main() {
    test_hebrew_bidi_run();
    test_mixed_direction_runs();
    test_combining_marks_keep_codepoint_mapping();
    test_empty_text();
    test_shaper_rejects_missing_font();
    if (failures != 0) return EXIT_FAILURE;
    std::cout << "All Unicode and shaping interface tests passed.\n";
    return EXIT_SUCCESS;
}
