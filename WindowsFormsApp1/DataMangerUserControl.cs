using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class DataMangerUserControl : UserControl
    {
        private DataManager dataManager;
        private UserRole currentUserRole = UserRole.None;
        private string currentUsername = "";

        // 定义返回事件
        public event EventHandler BackToMainRequested;

        public DataMangerUserControl()
        {
            InitializeComponent();
            InitializeDataManager();
            InitializeSearchType();
            
            // 默认隐藏所有功能
            SetUIPermissions(UserRole.None);
        }

        /// <summary>
        /// 初始化查询类型下拉框
        /// </summary>
        private void InitializeSearchType()
        {
            cmbSearchType.Items.Add("综合查询");
            cmbSearchType.SelectedIndex = 0; // 默认选择综合查询

            // 综合查询模式：始终显示所有查询条件
            dtpStartDate.Visible = true;
            dtpEndDate.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            txtSearch.Visible = true;
            
            // 设置日期选择器默认值为最近30天
            dtpEndDate.Value = DateTime.Today;
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            
            // 创建提示信息
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtSearch, "输入二维码或产品名称进行搜索，留空则查询所有数据");
        }

        /// <summary>
        /// 初始化数据库管理器
        /// </summary>
        private void InitializeDataManager()
        {
            try
            {
                dataManager = new DataManager();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化数据库失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 加载数据到 DataGridView
        /// </summary>
        private void LoadData()
        {
            try
            {
                if (dataManager != null)
                {
                    DataTable dt = dataManager.GetAllData();
                    dataGridView.DataSource = dt;

                    // 设置列标题
                    if (dataGridView.Columns.Count > 0)
                    {
                        dataGridView.Columns["Id"].HeaderText = "ID";
                        dataGridView.Columns["QRCode"].HeaderText = "二维码";
                        dataGridView.Columns["ProductName"].HeaderText = "产品名称";
                        
                        // 检查是否存在PLCData列
                        if (dataGridView.Columns.Contains("PLCData"))
                        {
                            dataGridView.Columns["PLCData"].HeaderText = "纵向游隙";
                            dataGridView.Columns["PLCData"].Width = 150;
                        }
                        
                        dataGridView.Columns["TestDate"].HeaderText = "测试时间";
                        dataGridView.Columns["Remarks"].HeaderText = "备注";

                        // 设置列宽
                        dataGridView.Columns["Id"].Width = 50;
                        dataGridView.Columns["QRCode"].Width = 200;
                        dataGridView.Columns["ProductName"].Width = 150;
                        dataGridView.Columns["TestDate"].Width = 180;
                        dataGridView.Columns["Remarks"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                        // 设置时间列显示格式
                        dataGridView.Columns["TestDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 更新统计信息
        /// </summary>
        private void UpdateStatistics()
        {
            try
            {
                if (dataManager != null)
                {
                    var stats = dataManager.GetStatistics();
                    lblTotalCount.Text = $"总记录: {stats.Item1}";
                    lblTodayCount.Text = $"今日: {stats.Item2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新统计信息失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 刷新数据
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            UpdateStatistics();
        }

        /// <summary>
        /// 搜索数据 - 综合查询模式
        /// 关键字为空时：按时间范围查询所有数据
        /// 关键字不为空时：按时间范围+关键字（匹配二维码或产品名称）查询
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // 获取查询条件
                string keyword = txtSearch.Text.Trim();
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date;
                
                // 验证日期范围
                if (startDate > endDate)
                {
                    MessageBox.Show("开始日期不能大于结束日期", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 调用综合查询方法
                // 如果keyword为空，则查询时间范围内的所有数据
                // 如果keyword不为空，则查询时间范围内匹配二维码或产品名称的数据
                DataTable dt = dataManager.SearchDataAdvanced(
                    startDate: startDate,
                    endDate: endDate,
                    keyword: string.IsNullOrWhiteSpace(keyword) ? null : keyword
                );

                if (dt != null)
                {
                    dataGridView.DataSource = dt;
                    
                    // 构建查询条件描述
                    string searchDescription = BuildSearchDescription(startDate, endDate, keyword);
                    MessageBox.Show($"查询条件：{searchDescription}\n\n找到 {dt.Rows.Count} 条记录", 
                        "查询结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"搜索失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 构建查询条件描述
        /// </summary>
        private string BuildSearchDescription(DateTime startDate, DateTime endDate, string searchText)
        {
            List<string> conditions = new List<string>();
            
            // 时间范围
            conditions.Add($"时间：{startDate:yyyy-MM-dd} 至 {endDate:yyyy-MM-dd}");
            
            // 二维码/产品名称
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                conditions.Add($"关键字：{searchText}（匹配二维码或产品名称）");
            }
            else
            {
                conditions.Add("关键字：无（查询所有数据）");
            }
            
            return string.Join("\n", conditions);
        }

        /// <summary>
        /// 修改选中的数据
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要修改的数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView.SelectedRows.Count > 1)
            {
                MessageBox.Show("一次只能修改一条数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 获取选中的行数据
                DataGridViewRow row = dataGridView.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["Id"].Value);
                string qrCode = row.Cells["QRCode"].Value?.ToString() ?? "";
                string productName = row.Cells["ProductName"].Value?.ToString() ?? "";
                string remarks = row.Cells["Remarks"].Value?.ToString() ?? "";

                // 打开编辑对话框（简化版）
                using (EditDataForm editForm = new EditDataForm(id, qrCode, productName, remarks))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        // 更新数据
                        dataManager.UpdateData(
                            id: editForm.DataId,
                            qrCode: editForm.QRCode,
                            productName: editForm.ProductName,
                            remarks: editForm.Remarks
                        );

                        MessageBox.Show("修改成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        UpdateStatistics();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除选中的数据
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要删除的数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("确定要删除选中的数据吗？", "确认删除", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView.SelectedRows)
                    {
                        int id = Convert.ToInt32(row.Cells["Id"].Value);
                        dataManager.DeleteData(id);
                    }

                    MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"删除失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 清空所有数据
        /// </summary>
        private void btnClearAll_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("确定要清空所有数据吗？此操作不可恢复！", "警告", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataManager.ClearAllData();
                    MessageBox.Show("数据已清空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"清空数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 导出CSV
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("没有数据可以导出", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 创建保存文件对话框
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV文件 (*.csv)|*.csv";
                saveFileDialog.Title = "导出数据";
                saveFileDialog.FileName = $"产品数据_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCSV(saveFileDialog.FileName);
                    MessageBox.Show($"数据已成功导出到：\n{saveFileDialog.FileName}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 导出DataGridView数据到CSV文件
        /// </summary>
        private void ExportToCSV(string filePath)
        {
            System.Text.StringBuilder csv = new System.Text.StringBuilder();

            // 添加列标题
            List<string> headers = new List<string>();
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                headers.Add($"\"{column.HeaderText}\"");
            }
            csv.AppendLine(string.Join(",", headers));

            // 添加数据行
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;

                List<string> cells = new List<string>();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    string cellValue = cell.Value?.ToString() ?? "";
                    // 转义双引号并用双引号包裹（处理包含逗号的内容）
                    cellValue = cellValue.Replace("\"", "\"\"");
                    cells.Add($"\"{cellValue}\"");
                }
                csv.AppendLine(string.Join(",", cells));
            }

            // 写入文件（UTF-8 with BOM，以便Excel正确识别中文）
            System.IO.File.WriteAllText(filePath, csv.ToString(), System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// 返回主页面按钮点击事件
        /// </summary>
        private void btnBackToMain_Click(object sender, EventArgs e)
        {
            // 触发返回事件，通知父窗体
            BackToMainRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 搜索框回车事件
        /// </summary>
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        /// <summary>
        /// 设置UI权限
        /// </summary>
        private void SetUIPermissions(UserRole role)
        {
            currentUserRole = role;

            switch (role)
            {
                case UserRole.None:
                    // 无权限：隐藏所有按钮，清空数据
                    dataGridView.DataSource = null;
                    lblTotalCount.Text = "总记录: 请登录";
                    lblTodayCount.Text = "今日: --";
                    
                    // 隐藏所有控制按钮
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnClearAll.Visible = false;
                    btnRefresh.Visible = false;
                    btnSearch.Visible = false;
                    btnExport.Visible = false;
                    btnChangePassword.Visible = false;
                    
                    // 隐藏搜索控件
                    cmbSearchType.Visible = false;
                    txtSearch.Visible = false;
                    dtpStartDate.Visible = false;
                    dtpEndDate.Visible = false;
                    label2.Visible = false;
                    label3.Visible = false;
                    label4.Visible = false;
                    label5.Visible = false;
                    
                    // 修改标题显示登录提示
                    label1.Text = "数据管理中心 - 未登录";
                    break;

                case UserRole.Operator:
                    // 操作员：只能查询和导出
                    label1.Text = $"数据管理中心 - 操作员: {currentUsername}";
                    
                    // 显示查询相关控件
                    cmbSearchType.Visible = true;
                    txtSearch.Visible = true;
                    dtpStartDate.Visible = true;
                    dtpEndDate.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    btnSearch.Visible = true;
                    btnRefresh.Visible = true;
                    btnExport.Visible = true;
                    
                    // 隐藏编辑、删除、清空、密码管理按钮
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnClearAll.Visible = false;
                    btnChangePassword.Visible = false;
                    
                    // 加载数据
                    LoadData();
                    UpdateStatistics();
                    break;

                case UserRole.Admin:
                    // 管理员：所有功能
                    label1.Text = $"数据管理中心 - 管理员: {currentUsername}";
                    
                    // 显示所有控件
                    cmbSearchType.Visible = true;
                    txtSearch.Visible = true;
                    dtpStartDate.Visible = true;
                    dtpEndDate.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    btnClearAll.Visible = true;
                    btnRefresh.Visible = true;
                    btnSearch.Visible = true;
                    btnExport.Visible = true;
                    btnChangePassword.Visible = true;  // 管理员可以修改密码
                    
                    // 加载数据
                    LoadData();
                    UpdateStatistics();
                    break;

                case UserRole.SuperUser:
                    // 超级用户：完全权限
                    label1.Text = $"数据管理中心 - 超级用户: {currentUsername}";
                    
                    // 显示所有控件
                    cmbSearchType.Visible = true;
                    txtSearch.Visible = true;
                    dtpStartDate.Visible = true;
                    dtpEndDate.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    btnClearAll.Visible = true;
                    btnRefresh.Visible = true;
                    btnSearch.Visible = true;
                    btnExport.Visible = true;
                    btnChangePassword.Visible = true;  // 超级用户可以修改其他人密码
                    
                    // 加载数据
                    LoadData();
                    UpdateStatistics();
                    break;
            }
        }

        /// <summary>
        /// 登录按钮点击事件
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    currentUsername = loginForm.Username;
                    SetUIPermissions(loginForm.UserRole);
                    MessageBox.Show($"登录成功！\n用户：{currentUsername}\n角色：{GetRoleName(loginForm.UserRole)}", 
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 获取角色名称
        /// </summary>
        private string GetRoleName(UserRole role)
        {
            switch (role)
            {
                case UserRole.SuperUser: return "超级用户";
                case UserRole.Admin: return "管理员";
                case UserRole.Operator: return "操作员";
                default: return "无权限";
            }
        }

        /// <summary>
        /// 注销登录
        /// </summary>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("确定要注销登录吗？", "确认", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                currentUsername = "";
                SetUIPermissions(UserRole.None);
                MessageBox.Show("已注销登录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 修改密码按钮点击事件
        /// </summary>
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            // 只有管理员和超级用户可以修改密码
            if (currentUserRole != UserRole.Admin && currentUserRole != UserRole.SuperUser)
            {
                MessageBox.Show("只有管理员或超级用户才能修改密码！", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (ChangePasswordForm changePasswordForm = new ChangePasswordForm(currentUserRole))
            {
                if (changePasswordForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("密码已更新，下次登录时生效。", "提示", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
