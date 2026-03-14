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
    public partial class LoginForm : Form
    {
        public UserRole UserRole { get; private set; }
        public string Username { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            UserRole = UserRole.None;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入用户名和密码", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 从Settings获取密码
            string adminPassword = Properties.Settings.Default.AdminPassword;
            string operatorPassword = Properties.Settings.Default.OperatorPassword;
            
            // 超级用户密码（硬编码，不可修改）
            const string superUserName = "shym000";
            const string superUserPassword = "shym888";

            // 验证用户身份
            if (username.ToLower() == superUserName && password == superUserPassword)
            {
                // 超级用户
                UserRole = UserRole.SuperUser;
                Username = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (username.ToLower() == "admin" && password == adminPassword)
            {
                UserRole = UserRole.Admin;
                Username = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (username.ToLower() == "operator" && password == operatorPassword)
            {
                UserRole = UserRole.Operator;
                Username = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("用户名或密码错误！", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }

    /// <summary>
    /// 用户角色枚举
    /// </summary>
    public enum UserRole
    {
        None = 0,      // 无权限
        Operator = 1,  // 操作员
        Admin = 2,     // 管理员
        SuperUser = 3  // 超级用户（最高权限，密码不可修改）
    }
}
