using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    static class DataViewerProgram
    {
        /// <summary>
        /// PLC数据查看器的主入口点
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // 检查是否有命令行参数指定CSV文件
            PLCDataViewer viewer = new PLCDataViewer();
            
            if (args.Length > 0 && System.IO.File.Exists(args[0]))
            {
                // 如果有命令行参数且文件存在，自动加载文件
                // 这个功能需要在PLCDataViewer中添加公共方法来支持
            }
            
            Application.Run(viewer);
        }
    }
}
