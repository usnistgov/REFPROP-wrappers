# Builds the REFPROP add-in (custom functions) DLL for PTC Mathcad Prime.
# Mathcad Prime is 64-bit and Windows only, so this always builds 64-bit Release.
cmake_minimum_required(VERSION 3.21)   # The first version that supports Visual Studio 2022

# These must come before project().
if(CMAKE_GENERATOR MATCHES "^Visual Studio")
  set(CMAKE_GENERATOR_PLATFORM x64 CACHE INTERNAL "" FORCE)   # Replaces any -A option
endif()
set(CMAKE_CONFIGURATION_TYPES Release)   # Visual Studio generators
set(CMAKE_BUILD_TYPE Release)            # Ninja and NMake generators

# The add-in version is set in one place: rpVersion in Refprop.cpp. Reconfigure when that file changes.
set_property(DIRECTORY APPEND PROPERTY CMAKE_CONFIGURE_DEPENDS src/Refprop.cpp)
file(STRINGS src/Refprop.cpp VERSION_LINE REGEX "^std::string rpVersion *= *\"[0-9]+\\.[0-9]+\\.[0-9]+\"")
if(NOT VERSION_LINE MATCHES "\"([0-9]+\\.[0-9]+\\.[0-9]+)\"")
  message(FATAL_ERROR "No version such as \"2.1.0\" was found for rpVersion in src/Refprop.cpp.")
endif()

project(PrimeREFPROPWrapper VERSION ${CMAKE_MATCH_1} LANGUAGES CXX)
message(STATUS "Building version ${PROJECT_VERSION} of the add-in")

# Only Microsoft C++ is set up here. CMake can pick another compiler, such as GCC when MSYS2 is first
# on the PATH. Others can be made to work; see "Using a Different Compiler" in README.md.
if(NOT CMAKE_CXX_COMPILER_ID STREQUAL "MSVC" OR NOT CMAKE_CXX_COMPILER_ARCHITECTURE_ID STREQUAL "x64")
  message(FATAL_ERROR "This build is set up for the 64-bit (x64) Microsoft C++ compiler, but CMake selected "
    "${CMAKE_CXX_COMPILER_ID} (${CMAKE_CXX_COMPILER_ARCHITECTURE_ID}). "
    "Delete this build directory's contents and name your version of Visual Studio or its Build Tools, "
    "for example: cmake .. -G \"Visual Studio 17 2022\"\n"
    "To use another compiler, see \"Using a Different Compiler\" in README.md.")
endif()

# Find the newest Mathcad Prime that has the files needed to build custom functions.
# To pick another one: -DREFPROP_PRIME_ROOT="C:/Program Files/PTC/Mathcad Prime 10.0.0.0"
if(NOT REFPROP_PRIME_ROOT)
  file(GLOB PRIME_LIBS "C:/Program Files/PTC/Mathcad Prime */Custom Functions/mcaduser.lib")
  list(SORT PRIME_LIBS COMPARE NATURAL ORDER DESCENDING)
  if(PRIME_LIBS)
    list(GET PRIME_LIBS 0 PRIME_LIB)
    cmake_path(GET PRIME_LIB PARENT_PATH PRIME_SDK)
    cmake_path(GET PRIME_SDK PARENT_PATH REFPROP_PRIME_ROOT)
  endif()
endif()
file(TO_CMAKE_PATH "${REFPROP_PRIME_ROOT}" REFPROP_PRIME_ROOT)   # Accept a path typed with backslashes
set(PRIME_SDK "${REFPROP_PRIME_ROOT}/Custom Functions")
if(NOT EXISTS "${PRIME_SDK}/mcaduser.lib" OR NOT EXISTS "${PRIME_SDK}/MCADINCL.H")
  message(FATAL_ERROR "mcaduser.lib and MCADINCL.H were not found in \"${PRIME_SDK}\". "
    "Set the Mathcad Prime folder with, for example: "
    "-DREFPROP_PRIME_ROOT=\"C:/Program Files/PTC/Mathcad Prime 12.0.1.0\"")
endif()
message(STATUS "Using Mathcad Prime at ${REFPROP_PRIME_ROOT}")

# Download REFPROP_lib.h into the build folder, pinned to the same commit that CoolProp uses.
# To use a local copy instead: -DFETCHCONTENT_SOURCE_DIR_REFPROP_HEADERS="C:/path/to/REFPROP-headers"
include(FetchContent)
FetchContent_Declare(refprop_headers
  GIT_REPOSITORY https://github.com/CoolProp/REFPROP-headers.git
  GIT_TAG        b4faab1b73911c32c4b69c526c7e92f74edb67de
  SOURCE_SUBDIR  none   # No such folder. This skips that repository's CMakeLists.txt, too old for CMake 4.
)
FetchContent_MakeAvailable(refprop_headers)

file(GLOB WRAPPER_HEADERS "${CMAKE_CURRENT_SOURCE_DIR}/includes/*.h")   # Listed so they show in Visual Studio
configure_file(src/PrimeREFPROPWrapper.rc.in PrimeREFPROPWrapper.rc @ONLY)   # Version info for the DLL's Properties dialog
add_library(PrimeREFPROPWrapper SHARED src/Refprop.cpp src/RPstrings.cpp ${WRAPPER_HEADERS}
  "${CMAKE_CURRENT_BINARY_DIR}/PrimeREFPROPWrapper.rc")
target_include_directories(PrimeREFPROPWrapper PRIVATE includes "${refprop_headers_SOURCE_DIR}" "${PRIME_SDK}")
target_link_libraries(PrimeREFPROPWrapper PRIVATE "${PRIME_SDK}/mcaduser.lib")
# Refprop.cpp supplies its own entry point. Without this the DLL loads but registers no functions.
target_link_options(PrimeREFPROPWrapper PRIVATE "/ENTRY:DllEntryPoint")

# "cmake --install ." copies the DLL into Mathcad Prime's Custom Functions folder.
install(TARGETS PrimeREFPROPWrapper RUNTIME DESTINATION "${PRIME_SDK}")
