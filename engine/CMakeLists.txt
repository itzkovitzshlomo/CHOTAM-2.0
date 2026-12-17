cmake_minimum_required(VERSION 3.20)
project(ChotamEngine VERSION 0.1.0 LANGUAGES CXX)

add_library(chotam_engine STATIC
    src/document.cpp
    src/geometry.cpp
)
target_include_directories(chotam_engine PUBLIC include)
target_compile_features(chotam_engine PUBLIC cxx_std_20)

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
endif()
