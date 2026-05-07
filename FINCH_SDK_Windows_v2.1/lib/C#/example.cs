using CameraCsharp;
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;

namespace example
{
    class Program
    {

        static void Main()
        {

            //string cameraId = args[1];
            CAMERA camera = new CAMERA();

            string cameraId = "192.168.8.21";
            int ret_code;
            ret_code = camera.DfConnect_Csharp(cameraId);

            int width = 0;
            int height = 0;
            int num;
            int channels=0;
            string path = "config.json";
            StringBuilder config_json = new StringBuilder(20480);
            StringBuilder status_json = new StringBuilder(20480);
           
            ret_code=camera.readJson_Csharp(config_json, path);
            ret_code=camera.setParamJson_Csharp(config_json, status_json, out num);

            if (ret_code == 0)
            {

                ret_code = camera.DfGetCameraResolution_Csharp(out width, out height);
                ret_code = camera.DfGetCameraChannels_Csharp(out channels);
                Console.WriteLine("width:{0}", width);
                Console.WriteLine("height:{0}", height);
                Console.WriteLine("channels:{0}", channels);
            }
            else
            {
                Console.WriteLine("Connect camera Error!!");
            }

            CalibrationParam calibrationParam;
            ret_code = camera.DfGetCalibrationParam_Csharp(out calibrationParam);
            if (ret_code == 0)
            {
                Console.WriteLine("内参：");
                for (int i = 0; i < calibrationParam.intrinsic.Length; i++)
                {
                    Console.WriteLine(calibrationParam.intrinsic[i]);
                }
            }
            else
            {
                Console.WriteLine("Get Calibration Data Error!!");
            }

            //分配内存保存采集结果

            StringBuilder timestamp = new StringBuilder(30);

            byte[] brightnessArray = new byte[width * height];
            IntPtr brightnessPtr = Marshal.AllocHGlobal(brightnessArray.Length);

            byte[] brightnessArrayColor = new byte[width * height * 3];
            IntPtr brightnessPtrColor = Marshal.AllocHGlobal(brightnessArrayColor.Length);

            float[] depthArray = new float[width * height];
            IntPtr depthPtr = Marshal.AllocHGlobal(depthArray.Length * sizeof(float));

            float[] point_cloud_Array = new float[width * height * 3];
            IntPtr point_cloud_Ptr = Marshal.AllocHGlobal(depthArray.Length * sizeof(float) * 3);

            if (channels == 3)
            {
                //彩色图手动设置曝光增益；获取灰度图则不用设置
                camera.DfSetParamRGBCameraExposure_Csharp(500000);
                camera.DfSetParamRGBCameraGain_Csharp(5);
                //彩色图设置自动曝光；获取灰度图则不用设置
                //camera.DfSetParamRGBCameraUseAutoExposure_Csharp(true);
            }

            ret_code = camera.DfCaptureData_Csharp(num, timestamp);

            if (channels == 1)
            {
                //获取亮度图数据
                ret_code = camera.DfGetBrightnessData_Csharp(brightnessPtr);
                //获取深度图数据
                ret_code = camera.DfGetDepthDataFloat_Csharp(depthPtr);
                //获取点云数据
                ret_code = camera.DfGetPointcloudData_Csharp(point_cloud_Ptr);

                string ply = "1.ply";
                string pcd = "1.pcd";
                camera.savePointcloudToPly_Csharp(point_cloud_Ptr, brightnessPtr, channels,height,width, ply);
                camera.savePointcloudToPcd_Csharp(point_cloud_Ptr, brightnessPtr, channels,height,width, pcd);

                Marshal.Copy(brightnessPtr, brightnessArray, 0, brightnessArray.Length);
                Marshal.Copy(depthPtr, depthArray, 0, depthArray.Length);
                Marshal.Copy(point_cloud_Ptr, point_cloud_Array, 0, point_cloud_Array.Length);
                Marshal.FreeHGlobal(brightnessPtr);
                Marshal.FreeHGlobal(depthPtr);
                Marshal.FreeHGlobal(point_cloud_Ptr);

            }
            else if (channels == 3)
            {

                //获取亮度图数据
                ret_code = camera.DfGetBrightnessData_Csharp(brightnessPtrColor);
                //获取深度图数据
                ret_code = camera.DfGetDepthDataFloat_Csharp(depthPtr);
                //获取点云数据
                ret_code = camera.DfGetPointcloudData_Csharp(point_cloud_Ptr);

                string ply = "1.ply";
                string pcd = "1.pcd";
                camera.savePointcloudToPly_Csharp(point_cloud_Ptr, brightnessPtrColor, channels, height, width, ply);
                camera.savePointcloudToPcd_Csharp(point_cloud_Ptr, brightnessPtrColor, channels, height, width, pcd);

                Marshal.Copy(brightnessPtrColor, brightnessArrayColor, 0, brightnessArrayColor.Length);
                Marshal.Copy(depthPtr, depthArray, 0, depthArray.Length);
                Marshal.Copy(point_cloud_Ptr, point_cloud_Array, 0, point_cloud_Array.Length);
                Marshal.FreeHGlobal(brightnessPtrColor);
                Marshal.FreeHGlobal(depthPtr);
                Marshal.FreeHGlobal(point_cloud_Ptr);

            }

            ret_code = camera.DfDisconnect_Csharp(cameraId);
            if (ret_code == 0)
            {
                Console.WriteLine("Camera Disconnect!!");
                Console.ReadKey();
            }

        }

    }
}