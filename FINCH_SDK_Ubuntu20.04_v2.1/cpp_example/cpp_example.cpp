// example.cpp : 此文件包含 "main" 函数。程序执行将在此处开始并结束。
//

#include <iostream>
#include <string.h>
#include "camera_cpp_ex.h"

using namespace CAMERA;

// 打印相机信息

int main()
{
	/*****************************************************************************************************/
	int ret_code = 0;

	//创建相机
	LCamera* p_camera = (LCamera*)createLCamera();

	//连接相机 
	ret_code = p_camera->connect("192.168.9.112");
  
  float laser = 0.0f;
  float shell = 0.0f;
  
  int ret =  p_camera->getCameraProjectorTemperature(&laser, &shell);
  
  if (ret == 0) {
      std::cout << "laser temp: " << laser << std::endl;
      std::cout << "shell temp: " << shell << std::endl;
  } else {
      std::cout << "call failed" << std::endl;
  }

	int width = 0, height = 0;
	int channels = 0;

	//set patam json
	char status_json[20480];
	char config_json[20480];
	int num = 0;
	p_camera->readJson(config_json, "config.json");
	p_camera->setParamJson(config_json, status_json, num);

	ret_code = p_camera->getCameraResolution(&width, &height);
	std::cout << "Width: " << width << "    Height: " << height << std::endl;
	// 获取图像通道数
	ret_code = p_camera->getCameraChannels(&channels);
	std::cout << "channels: " << channels << std::endl;
	//获取相机的标定参数
	CalibrationParam calib_param;
	ret_code = p_camera->getCalibrationParam(&calib_param);

	//分配内存保存采集结果
	float* point_cloud_data = (float*)malloc(sizeof(float) * width * height * 3);
	memset(point_cloud_data, 0, sizeof(float) * width * height * 3);

	float* depth_data = (float*)malloc(sizeof(float) * width * height);
	memset(depth_data, 0, sizeof(float) * width * height);

	char* timestamp_data = (char*)malloc(sizeof(char) * 30);
	memset(timestamp_data, 0, sizeof(char) * 30);

	unsigned char* brightness_data = (unsigned char*)malloc(sizeof(unsigned char) * width * height * channels);
	memset(brightness_data, 0, sizeof(unsigned char) * width * height * channels);

	int capture_num = 0;

	if (channels == 3) {
		//使用彩色时可设置曝光
		p_camera->setParamRGBCameraUseAutoExposure(false);
		p_camera->setParamRGBCameraExposure(50000);
		p_camera->setParamRGBCameraGain(5);
	}

	ret_code = p_camera->captureData(num, timestamp_data);

	if (1 == channels)
	{
		//获取亮度图数据并保存
		ret_code = p_camera->getBrightnessData(brightness_data);
	
		//获取深度图数据并保存
		ret_code = p_camera->getDepthDataFloat(depth_data);

	

		//获取点云数据并保存（2选1）
		ret_code = p_camera->getPointcloudData(point_cloud_data);
		if (0 == ret_code)
		{
			std::cout << "Get Pointcloud!" << std::endl;
			const char* pcd = "1.pcd";
			const char* ply = "1.ply";
			p_camera->savePointcloudToPcd(point_cloud_data, brightness_data, channels, height, width, pcd);
			p_camera->savePointcloudToPly(point_cloud_data, brightness_data, channels, height, width, ply);
		}
	}
	else if (3 == channels)
	{
		//获取亮度图数据并保存
		ret_code = p_camera->getBrightnessData(brightness_data);
	
		//获取深度图数据并保存
		ret_code = p_camera->getDepthDataFloat(depth_data);

		//获取点云数据并保存（2选1）
		ret_code = p_camera->getPointcloudData(point_cloud_data);
		if (0 == ret_code)
		{
			std::cout << "Get Pointcloud!" << std::endl;
			const char* pcd = "point_cloud.pcd";
			const char* ply = "point_cloud.ply";
			p_camera->savePointcloudToPcd(point_cloud_data, brightness_data, channels, height, width, pcd);
			p_camera->savePointcloudToPly(point_cloud_data, brightness_data, channels, height, width, ply);
		}
	}
	capture_num++;
	std::cout << "Capture num: " << capture_num << std::endl;


	

	free(brightness_data);
	free(depth_data);
	free(point_cloud_data);
	free(timestamp_data);


	//p_camera->disconnect(pBaseinfo[0].ip);
	p_camera->disconnect("192.168.9.112");

	destroyLCamera(p_camera);

}


