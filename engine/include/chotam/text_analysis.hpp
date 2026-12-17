#pragma once

#include "chotam/document.hpp"

#include <cstddef>
#include <cstdint>
#include <string>
#include <string_view>
#include <vector>

namespace chotam {

struct BidiRun {
    std::size_t start_codepoint{};
    std::size_t length_codepoints{};
    TextDirection direction{TextDirection::LeftToRight};
};

struct TextAnalysis {
    std::vector<BidiRun> visual_runs;
    std::vector<std::size_t> line_breaks_codepoint;
};

struct TextAnalysisOptions {
    TextDirection base_direction{TextDirection::Auto};
    std::string language{"he"};
};

class TextAnalyzer {
public:
    // Run ranges are expressed in logical Unicode code-point offsets.
    // visual_runs are ordered for visual placement, not source storage.
    [[nodiscard]] static TextAnalysis analyze(
        std::u32string_view text,
        const TextAnalysisOptions& options = {});
};

} // namespace chotam
