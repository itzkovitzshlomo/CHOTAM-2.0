#include "chotam/text_analysis.hpp"

#include <unicode/ubidi.h>
#include <unicode/ubrk.h>
#include <unicode/ustring.h>

#include <algorithm>
#include <limits>
#include <memory>
#include <stdexcept>
#include <string>
#include <vector>

namespace chotam {
namespace {

struct UCharDeleter {
    void operator()(UChar* value) const noexcept { delete[] value; }
};

struct BidiDeleter {
    void operator()(UBiDi* value) const noexcept { if (value) ubidi_close(value); }
};

struct BreakDeleter {
    void operator()(UBreakIterator* value) const noexcept { if (value) ubrk_close(value); }
};

using U16Buffer = std::unique_ptr<UChar[], UCharDeleter>;
using BidiHandle = std::unique_ptr<UBiDi, BidiDeleter>;
using BreakHandle = std::unique_ptr<UBreakIterator, BreakDeleter>;

struct ConvertedText {
    U16Buffer utf16;
    int32_t length{};
    std::vector<std::size_t> utf16_to_codepoint;
};

ConvertedText to_utf16(std::u32string_view text) {
    if (text.size() > static_cast<std::size_t>(std::numeric_limits<int32_t>::max())) {
        throw std::length_error("Text exceeds ICU's supported length.");
    }

    std::vector<UChar32> codepoints;
    codepoints.reserve(text.size());
    for (const char32_t value : text) {
        if (value > 0x10FFFF || (value >= 0xD800 && value <= 0xDFFF)) {
            throw std::invalid_argument("Text contains an invalid Unicode scalar value.");
        }
        codepoints.push_back(static_cast<UChar32>(value));
    }

    UErrorCode status = U_ZERO_ERROR;
    int32_t required = 0;
    u_strFromUTF32(nullptr, 0, &required,
                   codepoints.data(),
                   static_cast<int32_t>(codepoints.size()), &status);
    if (status != U_BUFFER_OVERFLOW_ERROR && U_FAILURE(status)) {
        throw std::runtime_error("ICU could not measure UTF-16 conversion.");
    }

    status = U_ZERO_ERROR;
    U16Buffer buffer(new UChar[static_cast<std::size_t>(required) + 1U]{});
    int32_t actual = 0;
    u_strFromUTF32(buffer.get(), required + 1, &actual,
                   codepoints.data(),
                   static_cast<int32_t>(codepoints.size()), &status);
    if (U_FAILURE(status)) {
        throw std::runtime_error("ICU could not convert UTF-32 text.");
    }

    constexpr std::size_t invalid_offset = std::numeric_limits<std::size_t>::max();
    std::vector<std::size_t> map(static_cast<std::size_t>(actual) + 1U, invalid_offset);
    int32_t offset = 0;
    for (std::size_t cp = 0; cp < text.size(); ++cp) {
        map[static_cast<std::size_t>(offset)] = cp;
        const char32_t value = text[cp];
        offset += value > 0xFFFF ? 2 : 1;
        if (offset <= actual) {
            map[static_cast<std::size_t>(offset)] = cp + 1U;
        }
    }
    map[static_cast<std::size_t>(actual)] = text.size();

    return {std::move(buffer), actual, std::move(map)};
}

UBiDiLevel base_level(TextDirection direction) {
    switch (direction) {
        case TextDirection::LeftToRight: return 0;
        case TextDirection::RightToLeft: return 1;
        case TextDirection::Auto: return UBIDI_DEFAULT_LTR;
    }
    return UBIDI_DEFAULT_LTR;
}

} // namespace

TextAnalysis TextAnalyzer::analyze(std::u32string_view text, const TextAnalysisOptions& options) {
    TextAnalysis result;
    if (text.empty()) return result;

    const auto converted = to_utf16(text);
    UErrorCode status = U_ZERO_ERROR;
    BidiHandle bidi(ubidi_open());
    if (!bidi) throw std::runtime_error("ICU could not create a BiDi processor.");

    ubidi_setPara(bidi.get(), converted.utf16.get(), converted.length,
                  base_level(options.base_direction), nullptr, &status);
    if (U_FAILURE(status)) throw std::runtime_error("ICU BiDi analysis failed.");

    const int32_t run_count = ubidi_countRuns(bidi.get(), &status);
    if (U_FAILURE(status)) throw std::runtime_error("ICU could not enumerate BiDi runs.");

    result.visual_runs.reserve(static_cast<std::size_t>(run_count));
    for (int32_t visual = 0; visual < run_count; ++visual) {
        int32_t logical_start = 0;
        int32_t run_length = 0;
        const UBiDiDirection direction = ubidi_getVisualRun(
            bidi.get(), visual, &logical_start, &run_length);

        const auto start_offset = static_cast<std::size_t>(logical_start);
        const auto end_offset = static_cast<std::size_t>(logical_start + run_length);
        const auto start = converted.utf16_to_codepoint[start_offset];
        const auto end = converted.utf16_to_codepoint[end_offset];
        if (start == std::numeric_limits<std::size_t>::max() ||
            end == std::numeric_limits<std::size_t>::max()) {
            throw std::runtime_error("ICU returned a BiDi boundary inside a Unicode surrogate pair.");
        }
        result.visual_runs.push_back({
            start,
            end - start,
            direction == UBIDI_RTL ? TextDirection::RightToLeft : TextDirection::LeftToRight
        });
    }

    status = U_ZERO_ERROR;
    BreakHandle breaks(ubrk_open(UBRK_LINE,
        options.language.empty() ? nullptr : options.language.c_str(),
        converted.utf16.get(), converted.length, &status));
    if (U_FAILURE(status) || !breaks) {
        throw std::runtime_error("ICU could not create a line-break iterator.");
    }

    for (int32_t boundary = ubrk_first(breaks.get());
         boundary != UBRK_DONE;
         boundary = ubrk_next(breaks.get())) {
        const auto index = static_cast<std::size_t>(boundary);
        if (index < converted.utf16_to_codepoint.size()) {
            const auto cp = converted.utf16_to_codepoint[index];
            if (cp == std::numeric_limits<std::size_t>::max()) {
                throw std::runtime_error("ICU returned a line-break boundary inside a Unicode surrogate pair.");
            }
            if (cp > 0U && cp <= text.size()) result.line_breaks_codepoint.push_back(cp);
        }
    }

    std::sort(result.line_breaks_codepoint.begin(), result.line_breaks_codepoint.end());
    result.line_breaks_codepoint.erase(
        std::unique(result.line_breaks_codepoint.begin(), result.line_breaks_codepoint.end()),
        result.line_breaks_codepoint.end());

    return result;
}

} // namespace chotam
