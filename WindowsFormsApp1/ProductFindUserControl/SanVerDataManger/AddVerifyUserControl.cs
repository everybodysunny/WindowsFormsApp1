using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1.ProductFindUserControl.SanVerDataManger
{
    public partial class AddVerifyUserControl : UserControl
    {
        private ScanDataVerifyManger dataManager;
        
        // 数据变更事件 - 用于通知主页面刷新产品列表
        public event EventHandler DataChanged;

        public AddVerifyUserControl()
        {
            InitializeComponent();
            dataManager = new ScanDataVerifyManger();

            // 订阅按钮点击事件
            ConfirmButton.Click += ConfirmButton_Click;
            Cancelbutton.Click += Cancelbutton_Click;
        }

        /// <summary>
        /// 确认按钮点击 - 保存数据到数据库
        /// </summary>
        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            // 验证必填字段
            if (string.IsNullOrWhiteSpace(ProductNametextBox.Text))
            {
                MessageBox.Show("请输入产品名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ExpectedValuetextBox.Text))
            {
                MessageBox.Show("请输入校验字符", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 获取输入值
            string productName = ProductNametextBox.Text.Trim();
            int startPosition = (int)StartPositionnumericUpDown.Value;
            int endPosition = (int)EndPositionnumericUpDown.Value;
            string expectedValue = ExpectedValuetextBox.Text.Trim();
            string description = DescriptiontextBox.Text.Trim();

            // 插入数据库
            bool success = dataManager.InsertRule(productName, startPosition, endPosition, expectedValue, description);

            if (success)
            {
                MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 触发数据变更事件
                DataChanged?.Invoke(this, EventArgs.Empty);
                // 关闭窗体
                this.ParentForm?.Close();
            }
            else
            {
                MessageBox.Show("保存失败，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 取消按钮点击 - 关闭窗体
        /// </summary>
        private void Cancelbutton_Click(object sender, EventArgs e)
        {
            this.ParentForm?.Close();
        }
    }
}
