cmake_minimum_required(VERSION 3.20)
project(ChotamEngine VERSION 0.2.0 LANGUAGES CXX)

find_package(ICU REQUIRED COMPONENTS uc i18n)
find_package(harfbuzz CONFIG REQUIRED)

add_library(chotam_engine STATIC
    src/document.cpp
    src/geometry.cpp
    src/text_analysis.cpp
    src/shaping.cpp
    src/line_composer.cpp
)
target_include_directories(chotam_engine PUBLIC include)
target_compile_features(chotam_engine PUBLIC cxx_std_20)
target_link_libraries(chotam_engine
    PUBLIC
        ICU::uc
        ICU::i18n
        harfbuzz::harfbuzz
)

if(MSVC)
    target_compile_options(chotam_engine PRIVATE /W4 /permissive- /EHsc)
else()
    target_compile_options(chotam_engine PRIVATE -Wall -Wextra -Wpedantic -Wconversion -Wshadow)
endif()

option(CHOTAM_BUILD_TESTS "Build Chotam engine tests" ON)
if(CHOTAM_BUILD_TESTS)
    enable_testing()

    add_executable(chotam_engine_tests tests/engine_tests.cpp)
    target_link_libraries(chotam_engine_tests PRIVATE chotam_engine)
    add_test(NAME chotam_engine_tests COMMAND chotam_engine_tests)

    add_executable(chotam_text_engine_tests tests/text_engine_tests.cpp)
    target_link_libraries(chotam_text_engine_tests PRIVATE chotam_engine)
    add_test(NAME chotam_text_engine_tests COMMAND chotam_text_engine_tests)
endif()
