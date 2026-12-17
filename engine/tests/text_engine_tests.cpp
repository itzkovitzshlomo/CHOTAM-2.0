#include "chotam/text_analysis.hpp"
#include "chotam/shaping.hpp"

#include <cstdlib>
#include <algorithm>
#include <filesystem>
#include <stdexcept>

#include <hb-ot.h>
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

void test_line_break_opportunities() {
    const auto result = chotam::TextAnalyzer::analyze(U"שלום עולם. עוד שורה",
        {chotam::TextDirection::Auto, "he"});
    expect(!result.line_breaks_codepoint.empty(), "ICU returns line-break opportunities");
    expect(result.line_breaks_codepoint.back() <= 19,
           "line-break offsets remain within the original codepoint range");
}

void test_supplementary_unicode_offsets() {
    const std::u32string text = U"😀 שלום עולם";
    const auto result = chotam::TextAnalyzer::analyze(text,
        {chotam::TextDirection::Auto, "he"});
    expect(!result.visual_runs.empty(), "text after a supplementary character is analyzed");
    for (const auto& run : result.visual_runs) {
        expect(run.start_codepoint + run.length_codepoints <= text.size(),
               "BiDi offsets after a surrogate pair remain in UTF-32 codepoint units");
    }
    expect(std::find(result.line_breaks_codepoint.begin(),
                     result.line_breaks_codepoint.end(), 2U) != result.line_breaks_codepoint.end(),
           "line-break mapping counts a supplementary character as one codepoint");
}

void test_invalid_unicode_is_rejected() {
    bool rejected = false;
    try {
        (void)chotam::TextAnalyzer::analyze(std::u32string(1, static_cast<char32_t>(0xD800)));
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    expect(rejected, "invalid surrogate scalar is rejected");
}

void test_harfbuzz_shapes_hebrew_when_font_is_available() {
    const std::filesystem::path font_path = "C:/Windows/Fonts/arial.ttf";
    if (!std::filesystem::exists(font_path)) {
        std::cout << "SKIP: Arial system font is not installed; HarfBuzz integration smoke test.\\n";
        return;
    }

    hb_blob_t* blob = hb_blob_create_from_file(font_path.string().c_str());
    expect(hb_blob_get_length(blob) > 0, "system font file loads into HarfBuzz");
    hb_face_t* face = hb_face_create(blob, 0);
    hb_font_t* font = hb_font_create(face);
    hb_ot_font_set_funcs(font);

    const auto shaped = chotam::TextShaper::shape(
        U"שָׁלוֹם", font, 11.0, chotam::TextDirection::RightToLeft, "he");
    expect(!shaped.glyphs.empty(), "HarfBuzz returns glyphs for vocalized Hebrew");
    expect(shaped.advance_width_pt > 0.0, "HarfBuzz returns positive horizontal advance");

    hb_font_destroy(font);
    hb_face_destroy(face);
    hb_blob_destroy(blob);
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
    test_line_break_opportunities();
    test_supplementary_unicode_offsets();
    test_invalid_unicode_is_rejected();
    test_harfbuzz_shapes_hebrew_when_font_is_available();
    test_shaper_rejects_missing_font();
    if (failures != 0) return EXIT_FAILURE;
    std::cout << "All Unicode and shaping interface tests passed.\n";
    return EXIT_SUCCESS;
}
