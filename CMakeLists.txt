# 设置 vcpkg 工具链路径
set(CMAKE_TOOLCHAIN_FILE "D:/vcpkg/scripts/buildsystems/vcpkg.cmake" CACHE STRING "")
add_definitions(-D_CRT_SECURE_NO_WARNINGS)

cmake_minimum_required(VERSION 3.10)

project(OpenGL_PBR_Bloom)

# 设置 C++ 标准
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED True)

# 设置 CMake 查找库的路径
set(CMAKE_PREFIX_PATH "D:/vcpkg/installed/x64-windows")

# 找到 OpenGL 和 GLFW
find_package(OpenGL REQUIRED)
find_package(glfw3 REQUIRED)
find_package(GLEW REQUIRED)  # 如果使用 GLEW

# 找到 GLM 和 TinyObjLoader 库
# 你可以通过 vcpkg 安装，或者手动将它们包含在项目中
find_package(glm REQUIRED)
find_package(TinyObjLoader REQUIRED)

# 设置源文件路径
set(SOURCE_FILES
        main.cpp
        shaders/pbr.vs
        shaders/pbr.fs
        shaders/quad.vs
        shaders/bright_extract.fs
        shaders/gaussian_blur.fs
        shaders/bloom_combine.fs
)

# 添加库文件路径
link_directories(D:/vcpkg/installed/x64-windows/lib)

# 定义可执行文件
add_executable(OpenGL_PBR_Bloom ${SOURCE_FILES})

# 设置 GLAD 头文件目录
set(GLAD_INCLUDE_DIR "D:/vcpkg/installed/x64-mingw-dynamic/include")

# 1. 将 GLAD 头文件目录加到编译器的头文件搜索路径中
target_include_directories(OpenGL_PBR_Bloom PRIVATE "${GLAD_INCLUDE_DIR}")

# 2. 设置 GLAD 静态库路径（库文件）
set(GLAD_LIB_DIR "D:/vcpkg/installed/x64-mingw-dynamic/lib")

# 3. 链接 GLAD 静态库
target_link_libraries(OpenGL_PBR_Bloom PRIVATE
        "${GLAD_LIB_DIR}/libglad.a"   # 使用静态库
        opengl32
)

# 链接其他库
target_link_libraries(OpenGL_PBR_Bloom
        PRIVATE
        glfw
        glm
        tinyobjloader
        OpenGL32
)
