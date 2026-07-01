using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace WindowsFormsApp1.PrintMachineServices
{
    /// <summary>
    /// 打印服务类 - 提供标签打印和报告打印功能
    /// </summary>
    public class PrintService
    {
        private string selectedPrinter = "";
        private PrintDocument printDocument;

        // 打印内容数据
        private string qrCodeData = "";
        private string productName = "";
        private double plcData = 0;
        private DateTime scanTime;
        private string remarks = "";

        // 批量打印数据
        private List<BatchPrintItem> batchPrintItems = new List<BatchPrintItem>();

        // 批量打印设置
        private int batchPrintCount = 10;        // 批量打印数量（可配置）
        private bool isSingleRowLayout = true;    // true=单排居中, false=双排
        private int batchRowGap = 0;              // 双排布局中间隔字符数（0=连续不空，N=空N个字符）

        /// <summary>
        /// 批量打印数据项
        /// </summary>
        public class BatchPrintItem
        {
            public string QRCode { get; set; }
            public string ProductName { get; set; }
            public double PLCData { get; set; }
            public DateTime ScanTime { get; set; }
            public string Remark { get; set; } = string.Empty;
        }

        // 打印设置
        private int marginLeft = 0;   // 左边距（1/100英寸）
        private int marginRight = 0;  // 右边距
        private int marginTop = 0;    // 上边距
        private int marginBottom = 0; // 下边距
        
        private int paperWidth = 827;  // 纸张宽度（1/100英寸，默认210mm = 827）
        private int paperHeight = 1169; // 纸张高度（1/100英寸，默认297mm = 1169）
        
        private int titleFontSize = 16;   // 标题字体大小
        private int contentFontSize = 12; // 内容字体大小
        private int smallFontSize = 10;   // 小字体大小
        
        private bool printQRCode = true;  // 是否打印二维码

        public PrintService()
        {
            printDocument = new PrintDocument();
        }

        /// <summary>
        /// 设置打印机
        /// </summary>
        public void SetPrinter(string printerName)
        {
            if (!string.IsNullOrEmpty(printerName))
            {
                selectedPrinter = printerName;
                printDocument.PrinterSettings.PrinterName = printerName;
            }
        }

        /// <summary>
        /// 设置打印数据
        /// </summary>
        public void SetPrintData(string qrCode, string product, double plcValue, DateTime time, string remark = "")
        {
            qrCodeData = qrCode;
            productName = product;
            plcData = plcValue;
            scanTime = time;
            remarks = remark;
        }

        /// <summary>
        /// 设置页边距（单位：毫米）
        /// </summary>
        public void SetMargins(double left, double right, double top, double bottom)
        {
            // 将毫米转换为1/100英寸（1英寸 = 25.4毫米）
            marginLeft = (int)(left / 25.4 * 100);
            marginRight = (int)(right / 25.4 * 100);
            marginTop = (int)(top / 25.4 * 100);
            marginBottom = (int)(bottom / 25.4 * 100);
        }

        /// <summary>
        /// 设置纸张大小（单位：毫米）
        /// </summary>
        public void SetPaperSize(double width, double height)
        {
            // 将毫米转换为1/100英寸
            paperWidth = (int)(width / 25.4 * 100);
            paperHeight = (int)(height / 25.4 * 100);
        }

        /// <summary>
        /// 设置字体大小
        /// </summary>
        public void SetFontSizes(int titleSize, int contentSize, int smallSize)
        {
            titleFontSize = titleSize;
            contentFontSize = contentSize;
            smallFontSize = smallSize;
        }

        /// <summary>
        /// 设置是否打印二维码
        /// </summary>
        public void SetPrintQRCode(bool print)
        {
            printQRCode = print;
        }

        /// <summary>
        /// 设置批量打印数据（10个二维码）
        /// </summary>
        public void SetBatchPrintData(List<BatchPrintItem> items)
        {
            batchPrintItems = items ?? new List<BatchPrintItem>();
        }

        /// <summary>
        /// 设置批量打印数量
        /// </summary>
        public void SetBatchPrintCount(int count)
        {
            batchPrintCount = Math.Max(1, count); // 至少1个
        }

        /// <summary>
        /// 设置布局模式
        /// </summary>
        /// <param name="singleRow">true=单排居中, false=双排</param>
        public void SetLayoutMode(bool singleRow)
        {
            isSingleRowLayout = singleRow;
        }

        /// <summary>
        /// 设置双排布局中间隔字符数（用于在左右两列之间填充空格）
        /// </summary>
        public void SetBatchRowGap(int gapChars)
        {
            // 0=连续不空，N=空N个字符；最大 100 字符
            batchRowGap = Math.Max(0, Math.Min(100, gapChars));
        }

        /// <summary>
        /// 获取当前双排间隔字符数
        /// </summary>
        public int GetBatchRowGap()
        {
            return batchRowGap;
        }

        /// <summary>
        /// 批量打印10个二维码（只打印二维码信息，打印在一张纸上）
        /// </summary>
        public bool PrintBatchQRCodes()
        {
            try
            {
                if (batchPrintItems == null || batchPrintItems.Count == 0)
                {
                    MessageBox.Show("没有要打印的数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // 设置打印事件
                printDocument.PrintPage -= PrintDocument_PrintBatchQRCodes;
                printDocument.PrintPage += PrintDocument_PrintBatchQRCodes;

                // 设置打印机
                if (!string.IsNullOrEmpty(selectedPrinter))
                {
                    printDocument.PrinterSettings.PrinterName = selectedPrinter;
                }

                // 设置页边距
                printDocument.DefaultPageSettings.Margins = new Margins(marginLeft, marginRight, marginTop, marginBottom);

                // 设置纸张大小
                PaperSize paperSize = new PaperSize("Custom", paperWidth, paperHeight);
                printDocument.DefaultPageSettings.PaperSize = paperSize;

                // 执行打印
                printDocument.Print();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量打印二维码失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 打印标签（包含二维码、产品信息、游隙数据）
        /// </summary>
        public bool PrintLabel()
        {
            try
            {
                // 设置打印事件
                printDocument.PrintPage -= PrintDocument_PrintLabel;
                printDocument.PrintPage += PrintDocument_PrintLabel;

                // 设置打印机
                if (!string.IsNullOrEmpty(selectedPrinter))
                {
                    printDocument.PrinterSettings.PrinterName = selectedPrinter;
                }

                // 设置页边距
                printDocument.DefaultPageSettings.Margins = new Margins(marginLeft, marginRight, marginTop, marginBottom);

                // 设置纸张大小
                PaperSize paperSize = new PaperSize("Custom", paperWidth, paperHeight);
                printDocument.DefaultPageSettings.PaperSize = paperSize;

                // 执行打印
                printDocument.Print();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印标签失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 打印检测报告
        /// </summary>
        public bool PrintReport()
        {
            try
            {
                // 设置打印事件
                printDocument.PrintPage -= PrintDocument_PrintReport;
                printDocument.PrintPage += PrintDocument_PrintReport;

                // 设置打印机
                if (!string.IsNullOrEmpty(selectedPrinter))
                {
                    printDocument.PrinterSettings.PrinterName = selectedPrinter;
                }

                // 设置页边距
                printDocument.DefaultPageSettings.Margins = new Margins(marginLeft, marginRight, marginTop, marginBottom);

                // 设置纸张大小
                PaperSize paperSize = new PaperSize("Custom", paperWidth, paperHeight);
                printDocument.DefaultPageSettings.PaperSize = paperSize;

                // 执行打印
                printDocument.Print();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印报告失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 打印标签页面事件
        /// </summary>
        private void PrintDocument_PrintLabel(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                
                // 使用可配置的字体大小
                Font titleFont = new Font("微软雅黑", titleFontSize, FontStyle.Bold);
                Font contentFont = new Font("微软雅黑", contentFontSize, FontStyle.Regular);
                Font smallFont = new Font("微软雅黑", smallFontSize, FontStyle.Regular);
                
                Brush blackBrush = Brushes.Black;
                
                // 计算起始位置（将1/100英寸转换为像素）
                float dpiX = g.DpiX; // 获取打印机X方向DPI
                float dpiY = g.DpiY; // 获取打印机Y方向DPI
                
                // 计算可打印区域的宽度（考虑左右边距）
                int leftMarginPixels = (int)(marginLeft * dpiX / 100);
                int rightMarginPixels = (int)(marginRight * dpiX / 100);
                int topMarginPixels = (int)(marginTop * dpiY / 100);
                
                // 可打印区域宽度
                int printableWidth = e.PageBounds.Width - leftMarginPixels - rightMarginPixels;
                
                // 计算居中的X坐标（纸张中心）
                int centerX = e.PageBounds.Width / 2;
                
                int y = topMarginPixels;
                int lineHeight = contentFontSize + 10;

                // 标题（居中）
                string titleText = "产品质量检测标签";
                SizeF titleSize = g.MeasureString(titleText, titleFont);
                int titleX = centerX - (int)(titleSize.Width / 2);
                g.DrawString(titleText, titleFont, blackBrush, titleX, y);
                y += titleFontSize + 20;

                // 绘制二维码（可选，居中）
                if (printQRCode && !string.IsNullOrEmpty(qrCodeData))
                {
                    Bitmap qrCodeImage = GenerateQRCode(qrCodeData, 150, 150);
                    if (qrCodeImage != null)
                    {
                        int qrX = centerX - 75; // 150/2 = 75
                        g.DrawImage(qrCodeImage, qrX, y, 150, 150);
                        y += 160;
                    }
                }

                // 产品信息（居中）
                string line1 = $"产品名称: {productName}";
                SizeF line1Size = g.MeasureString(line1, contentFont);
                int line1X = centerX - (int)(line1Size.Width / 2);
                g.DrawString(line1, contentFont, blackBrush, line1X, y);
                y += lineHeight;

                string line2 = $"二维码: {qrCodeData}";
                SizeF line2Size = g.MeasureString(line2, contentFont);
                int line2X = centerX - (int)(line2Size.Width / 2);
                g.DrawString(line2, contentFont, blackBrush, line2X, y);
                y += lineHeight;

                string line3 = $"游隙值: {plcData:F3} mm";
                SizeF line3Size = g.MeasureString(line3, contentFont);
                int line3X = centerX - (int)(line3Size.Width / 2);
                g.DrawString(line3, contentFont, blackBrush, line3X, y);
                y += lineHeight;

                string line4 = $"检测时间: {scanTime:yyyy-MM-dd HH:mm:ss}";
                SizeF line4Size = g.MeasureString(line4, contentFont);
                int line4X = centerX - (int)(line4Size.Width / 2);
                g.DrawString(line4, contentFont, blackBrush, line4X, y);
                y += lineHeight;

                if (!string.IsNullOrEmpty(remarks))
                {
                    string line5 = $"备注: {remarks}";
                    SizeF line5Size = g.MeasureString(line5, smallFont);
                    int line5X = centerX - (int)(line5Size.Width / 2);
                    g.DrawString(line5, smallFont, blackBrush, line5X, y);
                    y += smallFontSize + 10;
                }

                // 底部信息（居中）
                y += 10;
                string separator = "━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
                SizeF sepSize = g.MeasureString(separator, smallFont);
                int sepX = centerX - (int)(sepSize.Width / 2);
                g.DrawString(separator, smallFont, blackBrush, sepX, y);
                y += smallFontSize + 15;
                
                string printTime = $"打印时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                SizeF printTimeSize = g.MeasureString(printTime, smallFont);
                int printTimeX = centerX - (int)(printTimeSize.Width / 2);
                g.DrawString(printTime, smallFont, blackBrush, printTimeX, y);

                // 清理资源
                titleFont.Dispose();
                contentFont.Dispose();
                smallFont.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印标签页面错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 批量打印二维码页面事件（支持单排/双排布局）
        /// </summary>
        private void PrintDocument_PrintBatchQRCodes(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;

                // 使用可配置的字体大小
                Font companyFont = new Font("微软雅黑", titleFontSize - 3, FontStyle.Bold);
                Font contentFont = new Font("微软雅黑", contentFontSize, FontStyle.Regular);
                Font smallFont = new Font("微软雅黑", smallFontSize, FontStyle.Regular);

                Brush blackBrush = Brushes.Black;

                // 计算起始位置
                float dpiX = g.DpiX;
                float dpiY = g.DpiY;

                int leftMarginPixels = (int)(marginLeft * dpiX / 100);
                int topMarginPixels = (int)(marginTop * dpiY / 100);

                // 计算居中的X坐标
                int centerX = e.PageBounds.Width / 2;

                int y = topMarginPixels;
                int lineHeight = contentFontSize + 5;

                // 公司名称（居中，加粗）
                string companyName = "上海云明汽车部件有限公司";
                SizeF companySize = g.MeasureString(companyName, companyFont);
                int companyX = centerX - (int)(companySize.Width / 2);
                g.DrawString(companyName, companyFont, blackBrush, companyX, y);
                y += (titleFontSize - 3) + 10;

                // 打印时间（居中）
                string printTimeText = $"打印时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                SizeF printTimeSize = g.MeasureString(printTimeText, contentFont);
                int printTimeX = centerX - (int)(printTimeSize.Width / 2);
                g.DrawString(printTimeText, contentFont, blackBrush, printTimeX, y);
                y += contentFontSize + 20;

                // 根据布局模式打印二维码
                int count = Math.Min(batchPrintItems.Count, batchPrintCount);

                if (isSingleRowLayout)
                {
                    // ========== 单排布局：居中对齐 ==========
                    for (int i = 0; i < count; i++)
                    {
                        var item = batchPrintItems[i];

                        // 二维码数据（居中显示）
                        string qrText = item.QRCode;
                        SizeF qrSize = g.MeasureString(qrText, contentFont);
                        int qrX = centerX - (int)(qrSize.Width / 2);
                        g.DrawString(qrText, contentFont, blackBrush, qrX, y);
                        y += lineHeight;
                    }
                }
                else
                {
                    // ========== 双排布局 ==========
                    // 改为每行拼接：左QR + 空格 + 右QR
                    // gap=0 则两个QR紧贴无空格，gap=N则中间空N个字符

                    // 使用空格填充双排中间空位（间隔字符数，0=紧贴连续）
                    string gapPadding = batchRowGap > 0 ? new string(' ', batchRowGap) : "";

                    // 每两个二维码一行（最后一行的单个二维码处理）
                    for (int row = 0; row < (count + 1) / 2; row++)
                    {
                        int leftIndex = row * 2;
                        int rightIndex = leftIndex + 1;

                        string leftQR = leftIndex < count ? batchPrintItems[leftIndex].QRCode : "";
                        string rightQR = rightIndex < count ? batchPrintItems[rightIndex].QRCode : "";

                        // 拼接：左QR + 间隔 + 右QR（只有两边都有内容才加间隔）
                        string rowText;
                        if (!string.IsNullOrEmpty(rightQR))
                        {
                            // 左右都有，拼在一起
                            rowText = leftQR + gapPadding + rightQR;
                        }
                        else
                        {
                            // 只有左边（奇数个时最后一行）
                            rowText = leftQR;
                        }

                        // 整行绘制（从左边界开始）
                        g.DrawString(rowText, contentFont, blackBrush, leftMarginPixels + 20, y);
                        y += lineHeight;
                    }
                }

                // 清理资源
                companyFont.Dispose();
                contentFont.Dispose();
                smallFont.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量打印二维码页面错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 打印报告页面事件
        /// </summary>
        private void PrintDocument_PrintReport(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                
                // 设置字体
                Font titleFont = new Font("微软雅黑", 20, FontStyle.Bold);
                Font subtitleFont = new Font("微软雅黑", 14, FontStyle.Bold);
                Font contentFont = new Font("微软雅黑", 12, FontStyle.Regular);
                Font smallFont = new Font("微软雅黑", 10, FontStyle.Regular);
                
                Brush blackBrush = Brushes.Black;
                Pen blackPen = new Pen(Color.Black, 2);
                
                int x = 80;
                int y = 80;
                int lineHeight = 35;
                int pageWidth = e.PageBounds.Width - 160;

                // 标题
                string title = "产品质量检测报告";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, y);
                y += 60;

                // 分隔线
                g.DrawLine(blackPen, x, y, x + pageWidth, y);
                y += 30;

                // 基本信息
                g.DrawString("一、基本信息", subtitleFont, blackBrush, x, y);
                y += 40;

                g.DrawString($"产品名称：{productName}", contentFont, blackBrush, x + 20, y);
                y += lineHeight;

                g.DrawString($"产品编号：{qrCodeData}", contentFont, blackBrush, x + 20, y);
                y += lineHeight;

                g.DrawString($"检测时间：{scanTime:yyyy年MM月dd日 HH:mm:ss}", contentFont, blackBrush, x + 20, y);
                y += lineHeight + 20;

                // 检测数据
                g.DrawString("二、检测数据", subtitleFont, blackBrush, x, y);
                y += 40;

                g.DrawString($"游隙测量值：{plcData:F3} mm", contentFont, blackBrush, x + 20, y);
                y += lineHeight;

                // 判断结果（这里需要从配置获取上下限）
                string result = "合格"; // 实际应该根据上下限判断
                Color resultColor = Color.Green;
                g.DrawString($"检测结果：", contentFont, blackBrush, x + 20, y);
                g.DrawString(result, contentFont, new SolidBrush(resultColor), x + 140, y);
                y += lineHeight + 20;

                // 备注信息
                if (!string.IsNullOrEmpty(remarks))
                {
                    g.DrawString("三、备注信息", subtitleFont, blackBrush, x, y);
                    y += 40;
                    g.DrawString(remarks, contentFont, blackBrush, x + 20, y);
                    y += lineHeight + 20;
                }

                // 二维码
                y += 20;
                g.DrawString("产品二维码：", contentFont, blackBrush, x, y);
                y += 35;
                
                if (!string.IsNullOrEmpty(qrCodeData))
                {
                    Bitmap qrCodeImage = GenerateQRCode(qrCodeData, 200, 200);
                    if (qrCodeImage != null)
                    {
                        g.DrawImage(qrCodeImage, x + 20, y, 200, 200);
                        y += 220;
                    }
                }

                // 底部签名区
                y += 40;
                g.DrawLine(blackPen, x, y, x + pageWidth, y);
                y += 30;

                g.DrawString($"检测员：___________     审核员：___________     日期：{DateTime.Now:yyyy-MM-dd}", 
                    smallFont, blackBrush, x + 20, y);
                y += 40;

                g.DrawString($"报告生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}", 
                    smallFont, blackBrush, x + 20, y);

                // 清理资源
                titleFont.Dispose();
                subtitleFont.Dispose();
                contentFont.Dispose();
                smallFont.Dispose();
                blackPen.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印报告页面错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        private Bitmap GenerateQRCode(string content, int width, int height)
        {
            try
            {
                // 使用 ZXing 生成二维码
                BarcodeWriter writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new QrCodeEncodingOptions
                    {
                        Width = width,
                        Height = height,
                        Margin = 1,
                        CharacterSet = "UTF-8"
                    }
                };

                return writer.Write(content);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"生成二维码失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// 打印预览
        /// </summary>
        public void ShowPrintPreview(bool isLabel = true)
        {
            try
            {
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                
                // 设置打印事件
                if (isLabel)
                {
                    printDocument.PrintPage -= PrintDocument_PrintLabel;
                    printDocument.PrintPage += PrintDocument_PrintLabel;
                }
                else
                {
                    printDocument.PrintPage -= PrintDocument_PrintReport;
                    printDocument.PrintPage += PrintDocument_PrintReport;
                }

                previewDialog.Document = printDocument;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印预览失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 显示批量二维码打印预览
        /// </summary>
        public void ShowBatchPrintPreview()
        {
            try
            {
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();

                printDocument.PrintPage -= PrintDocument_PrintBatchQRCodes;
                printDocument.PrintPage += PrintDocument_PrintBatchQRCodes;

                previewDialog.Document = printDocument;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量打印预览失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 获取可用打印机列表
        /// </summary>
        public static List<string> GetAvailablePrinters()
        {
            List<string> printers = new List<string>();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                printers.Add(printer);
            }
            return printers;
        }

        /// <summary>
        /// 获取默认打印机
        /// </summary>
        public static string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();
            return settings.PrinterName;
        }
    }
}
