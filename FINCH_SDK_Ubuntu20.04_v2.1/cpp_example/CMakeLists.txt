cmake_minimum_required(VERSION 3.4.1)

add_compile_options(-fPIC)
add_definitions(-std=c++17)

set(CMAKE_CXX_FLAGS "-Wl,-rpath=./")

project(example CXX)

set(APP_SRC cpp_example.cpp)
find_package(OpenCV CONFIG REQUIRED)

#print message
message(${PROJECT_SOURCE_DIR})   


link_libraries(${PROJECT_SOURCE_DIR}/libcamera_cpp.so)   
add_executable(${PROJECT_NAME} ${APP_SRC}) 
target_link_libraries(${PROJECT_NAME}
${OpenCV_LIBS}
)
file(COPY configuring_ip_info.cfg DESTINATION ${CMAKE_CURRENT_BINARY_DIR})

