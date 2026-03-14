using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class SavaData
    {
        // 获取当天日期对应的文件路径
        public string GetFilePathForToday()
        {
            string folderPath = string.Empty;
            try
            {
                string drivePath = "D:\\"; // 直接指定D盘为根路径
                folderPath = Path.Combine(drivePath, "数据采集");
                // 确保目录存在
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string date = DateTime.Today.ToString("yyyyMMdd");
                // 将文件扩展名更改为 .csv
                return Path.Combine(folderPath, $"data_{date}.csv");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show($"没有权限在 '{folderPath}' 中创建目录或文件。\n请检查文件夹权限。\n\n错误详情: {ex.Message}", "权限错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建路径时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // 创建 CSV 文件并添加表头
        public void CreateSpreadsheet(string filePath)
        {
            try
            {
                // CSV文件的表头
                string header = "\"二维码数据\",\"PLC检测数据\",\"时间\"";
                // 使用带BOM的UTF-8编码，让Excel正确识别CSV格式
                File.WriteAllText(filePath, header + Environment.NewLine, new UTF8Encoding(true));
            }
            catch (IOException ex)
            {
                MessageBox.Show($"创建文件时发生IO错误，文件可能被占用或路径无效。\n\n文件路径: {filePath}\n错误详情: {ex.Message}", "文件创建失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建CSV文件时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 在现有 CSV 文件中添加新的数据行
        public bool AddRowToSpreadsheet(string filePath, float FValue, string data, string datetime)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("文件路径无效，无法保存数据。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                // 格式化CSV行，确保包含逗号或引号的值被正确处理
                string csvRow = $"\"{data}\",\"{FValue}\",\"{datetime}\"";
                // 使用带BOM的UTF-8编码，保持与表头一致
                File.AppendAllText(filePath, csvRow + Environment.NewLine, new UTF8Encoding(true));
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show($"无法写入文件，文件可能被Excel或其他程序打开。\n请关闭文件后重试。\n\n文件路径: {filePath}\n错误详情: {ex.Message}", "文件被占用", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"向CSV文件添加数据时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // 检查当天的数据中是否存在相同的二维码
        public bool IsQrCodeExists(string filePath, string qrCode)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                // 读取所有行并检查第一列
                var lines = File.ReadAllLines(filePath, Encoding.UTF8);
                // 跳过标题行，并检查其余行
                foreach (var line in lines.Skip(1))
                {
                    var columns = line.Split(',');
                    if (columns.Length > 0)
                    {
                        // 去除可能存在的引号
                        string existingQrCode = columns[0].Trim('"');
                        if (existingQrCode == qrCode)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"无法读取文件进行重复检查，文件可能被占用。\n\n文件路径: {filePath}\n错误详情: {ex.Message}", "文件读取失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // 如果无法读取，我们假设二维码不存在，以允许尝试写入（写入时会再次处理IO错误）
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"检查重复二维码时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return false;
        }

        // 获取当天日期对应的日志文件路径
        public string GetLogFilePathForToday()
        {
            string folderPath = string.Empty;
            try
            {
                string drivePath = "D:\\"; // 直接指定D盘为根路径
                folderPath = Path.Combine(drivePath, "数据采集");
                // 确保目录存在
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string date = DateTime.Today.ToString("yyyyMMdd");
                // 日志文件以 "log_" 开头
                return Path.Combine(folderPath, $"log_{date}.csv");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show($"没有权限在 '{folderPath}' 中创建目录或文件。\n请检查文件夹权限。\n\n错误详情: {ex.Message}", "权限错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建日志路径时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // 创建日志 CSV 文件并添加表头
        public void CreateLogFile(string filePath)
        {
            try
            {
                // 日志文件的表头
                string header = "\"时间\",\"原始字节数据\"";
                // 使用带BOM的UTF-8编码，让Excel正确识别CSV格式
                File.WriteAllText(filePath, header + Environment.NewLine, new UTF8Encoding(true));
            }
            catch (IOException ex)
            {
                MessageBox.Show($"创建日志文件时发生IO错误，文件可能被占用或路径无效。\n\n文件路径: {filePath}\n错误详情: {ex.Message}", "文件创建失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建日志CSV文件时发生未知错误。\n\n错误详情: {ex.Message}", "未知错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 在现有日志 CSV 文件中添加新的数据行
        public void AppendToLogFile(string filePath, byte[] rawBytes)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                // 对于日志，我们不在UI上显示错误，避免打扰用户
                Console.WriteLine("日志文件路径无效，无法保存日志。");
                return;
            }
            try
            {
                string datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                // 将字节数组转换为十六进制字符串，例如 "0A-1B-2C-3D"
                string rawBytesHex = BitConverter.ToString(rawBytes);
                // 格式化CSV行
                string csvRow = $"\"{datetime}\",\"{rawBytesHex}\"";
                // 使用带BOM的UTF-8编码，保持与表头一致
                File.AppendAllText(filePath, csvRow + Environment.NewLine, new UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                // 将日志记录错误写入控制台，而不是弹出MessageBox
                Console.WriteLine($"向日志文件写入数据时发生错误: {ex.Message}");
            }
        }
    }
}
