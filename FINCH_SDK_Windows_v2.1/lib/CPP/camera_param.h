#ifndef CAMERA_PARAM_H
#define CAMERA_PARAM_H

#define WRITE_PACKAGE_SIZE      256//1024
#define READ_PACKAGE_SIZE       256

struct CameraCalibParam
{
    float camera_intrinsic[9];
    float camera_distortion[5];
    float rgb_camera_intrinsic[9];
    float rgb_camera_distortion[5];
    float rotation_matrix[9];
    float translation_matrix[3];
};

struct CameraCalibParamOri
{
    double camera_intrinsic_l[9];
    double camera_distortion_l[5];
    double camera_intrinsic_r[9];
    double camera_distortion_r[5];
    double camera_intrinsic_rgb[9];
    double camera_distortion_rgb[5];
    double rotation_matrix_l2r[9];
    double translation_matrix_l2r[3];
    double rotation_matrix_l2rgb[9];
    double translation_matrix_l2rgb[3];
};

#endif
