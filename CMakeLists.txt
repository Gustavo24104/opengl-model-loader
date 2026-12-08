cmake_minimum_required(VERSION 4.0.2)
project(modeloOpenGL)

set(CMAKE_CXX_STANDARD 20)

add_executable(modeloOpenGL main.cpp
        stb_image.h
        shader.h
        Mesh.h
        Model.h
        camera.h
        filesystem.h
)
target_link_libraries(modeloOpenGL PRIVATE glfw)
target_link_libraries(modeloOpenGL PRIVATE assimp)
target_link_libraries(modeloOpenGL PRIVATE GL)
target_link_libraries(modeloOpenGL PRIVATE glm)

