using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class EditDataForm : Form
    {
        public int DataId { get; set; }
        public string QRCode { get; set; }
        public string ProductName { get; set; }
        public string Remarks { get; set; }

        public EditDataForm()
        {
            InitializeComponent();
        }

        public EditDataForm(int id, string qrCode, string productName, string remarks) : this()
        {
            DataId = id;
            txtQRCode.Text = qrCode;
            txtProductName.Text = productName;
            txtRemarks.Text = remarks;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 验证必填项
            if (string.IsNullOrWhiteSpace(txtQRCode.Text))
            {
                MessageBox.Show("二维码不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 保存修改的值
            QRCode = txtQRCode.Text.Trim();
            ProductName = txtProductName.Text.Trim();
            Remarks = txtRemarks.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
