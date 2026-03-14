using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ChangePasswordForm : Form
    {
        private UserRole currentUserRole;

        public ChangePasswordForm(UserRole userRole = UserRole.Admin)
        {
            InitializeComponent();
            currentUserRole = userRole;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(txtAdminPassword.Text))
            {
                MessageBox.Show("管理员密码不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOperatorPassword.Text))
            {
                MessageBox.Show("操作员密码不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOperatorPassword.Focus();
                return;
            }

            // 密码长度验证
            if (txtAdminPassword.Text.Length < 4)
            {
                MessageBox.Show("管理员密码长度至少4位", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdminPassword.Focus();
                return;
            }

            if (txtOperatorPassword.Text.Length < 4)
            {
                MessageBox.Show("操作员密码长度至少4位", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOperatorPassword.Focus();
                return;
            }

            try
            {
                // 保存密码到Settings
                Properties.Settings.Default.AdminPassword = txtAdminPassword.Text;
                Properties.Settings.Default.OperatorPassword = txtOperatorPassword.Text;
                Properties.Settings.Default.Save();

                MessageBox.Show("密码修改成功！\n下次登录时将使用新密码。", "成功", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存密码失败：{ex.Message}", "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
            // 加载当前密码（用于显示）
            txtAdminPassword.Text = Properties.Settings.Default.AdminPassword;
            txtOperatorPassword.Text = Properties.Settings.Default.OperatorPassword;

            // 如果是超级用户，显示特殊提示
            if (currentUserRole == UserRole.SuperUser)
            {
                this.Text = "密码管理 - 超级用户（只能修改其他用户密码）";
                label4.Text = "提示：超级用户密码已锁定，无法修改。您只能修改管理员和操作员的密码。";
                label4.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69); // 红色提示
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // 切换密码显示/隐藏
            if (chkShowPassword.Checked)
            {
                txtAdminPassword.PasswordChar = '\0';
                txtOperatorPassword.PasswordChar = '\0';
            }
            else
            {
                txtAdminPassword.PasswordChar = '●';
                txtOperatorPassword.PasswordChar = '●';
            }
        }
    }
}
