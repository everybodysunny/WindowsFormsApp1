using Aliyun.OSS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.OSSModel
{
    public static class OssClientProvider
    {
        private static OssClient _ossClient;
        public static OssClient GetOssClient()
        {
            if (_ossClient == null)
            {
                // 在这里初始化OssClient实例，使用你的AccessKeyId、AccessKeySecret和Endpoint
                string endpoint = ConfigurationManager.AppSettings["OssEndpoint"];
                string accessKeyId = ConfigurationManager.AppSettings["OssAccessKey"];
                string accessKeySecret = ConfigurationManager.AppSettings["OssAccessSecret"];             
                _ossClient = new OssClient(endpoint, accessKeyId, accessKeySecret);
            }
            return _ossClient;
        }
        public static string BucketName => ConfigurationManager.AppSettings["OssBucketName"];
    }
}
