using Aliyun.OSS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.OSSModel;

namespace WindowsFormsApp1.Services
{
    public class OssHelperService
    {
        //日志事件，供调用方，订阅后自己写入日志窗口
        public event Action<string,LogLevel> OnLog;
        public enum LogLevel
        {
            Info,
            Warning,
            Error,
            Success
        }
        public async Task<bool> BackupDatabaseToOssAsync(string dbFilePath, string OssFolderPrefix = "db_backup/")
        {
            if ((string.IsNullOrEmpty(dbFilePath))|| (!File.Exists(dbFilePath)))
            {
                OnLog?.Invoke("数据库文件路径无效或文件不存在", LogLevel.Error);
                return false;
            }
            string tempBackuppath = Path.Combine(Path.GetTempPath(), $"AppData_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            try
            {
                //step1，复制数据库文件到临时路径
                OnLog?.Invoke("开始复制数据库文件到临时路径", LogLevel.Info);
                File.Copy(dbFilePath, tempBackuppath, overwrite: true);
                //step 2,生成oss上的目标文件名
                string dataStr = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"AppData_{dataStr}.db";
                string osskey = OssFolderPrefix.TrimEnd('/') + "/" + fileName;

                OnLog?.Invoke($"开始备份文件到Oss:{osskey}", LogLevel.Info);

                //step 3,上传文件到Oss
                var ossClient = OssClientProvider.GetOssClient();
                var bucketName = OssClientProvider.BucketName;

                await Task.Run(() =>
                {
                    using (var fileStream = new FileStream(tempBackuppath, FileMode.Open, FileAccess.Read))
                    {
                        var putRequest = new PutObjectRequest(bucketName, osskey, fileStream);
                        putRequest.Metadata.AddHeader("x-oss-meta-backup-time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        ossClient.PutObject(putRequest);
                    }
                });
                OnLog?.Invoke($"文件备份到Oss成功: {osskey}", LogLevel.Success);
                return true;

            }
            catch (Exception ex)
            {
                //上传日志失败
                OnLog?.Invoke($"文件备份到Oss失败: {ex.Message}", LogLevel.Error);
                return false;
            }
            finally
            {
                //删除临时文件
                if (File.Exists(tempBackuppath))
                {
                    try
                    {
                        File.Delete(tempBackuppath);
                    }
                    catch (Exception ex)
                    {
                        OnLog?.Invoke($"删除临时文件失败: {ex.Message}", LogLevel.Error);
                    }
                }
            }
        }

        /// <summary>
        /// 列出Oss上的所有数据库备份文件
        /// </summary>
        /// 
        public ObjectListing ListDatabaseBackups(string ossFolderPrefix = "db_backup/")
        {
            var ossClient = OssClientProvider.GetOssClient();
            var bucketName = OssClientProvider.BucketName;

            var request = new ListObjectsRequest(bucketName)
            {
                Prefix = ossFolderPrefix.TrimEnd('/') + "/" 
            };
            return ossClient.ListObjects(request);
         }
        
        
    /// <summary>
    /// 从oss 下载指定备份文件到本地
    /// </summary>
    public async Task<bool> DownloadDatabaseBackupFromOssAsync(string osskey,string localPath)
        {
        try {
        OnLog?.Invoke($"开始从Oss下载备份文件: {osskey}",LogLevel.Info);

        var ossClient= OssClientProvider.GetOssClient();
        var bucketName=OssClientProvider.BucketName;
        await Task.Run(()=>{
            var ossObject=ossClient.GetObject(bucketName,osskey);
            using(var requestStream=ossObject.Content)
            {
                using(var fs=new FileStream(localPath,FileMode.Create,FileAccess.Write))
                {
                    requestStream.CopyTo(fs);
                }
            }
        });
        OnLog?.Invoke($"文件下载到本地成功: {localPath}",LogLevel.Success);
        return true;
        }
        catch(Exception ex)
        {
            OnLog?.Invoke($"文件下载到本地失败: {ex.Message}",LogLevel.Error);
            return false;
        }
      }
        /// <summary>
        /// 删除 OSS 上的指定备份文件
        /// </summary>
        public bool DeleteBackupFromOss(string ossKey)
        {
            try
            {
                var ossClient = OssClientProvider.GetOssClient();
                var bucketName = OssClientProvider.BucketName;
                ossClient.DeleteObject(bucketName, ossKey);
                OnLog?.Invoke($"✓ 已删除 OSS 备份文件：{ossKey}", LogLevel.Success);
                return true;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"✗ 删除 OSS 备份文件失败：{ex.Message}", LogLevel.Error);
                return false;
            }
        }


    }

}
