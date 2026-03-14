using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.ProductFindUserControl.SanVerDataManger;

namespace WindowsFormsApp1.ProductFindUserControl
{
    public partial class ProductVerifyInfo : UserControl
    {
        // 数据库管理对象
        private SanVerDataManger.ScanDataVerifyManger dataManager;

        /// <summary>
        /// 当勾选启用时触发，将校验规则信息传递给前端
        /// </summary>
        public event EventHandler<VerifyRuleSelectedEventArgs> VerifyRuleSelected;

        /// <summary>
        /// 当产品数据变更时触发（新增/编辑/删除），通知主界面刷新
        /// </summary>
        public event EventHandler DataChanged;

        public ProductVerifyInfo()
        {
            InitializeComponent();
            CreateNewItemButton.Click += CreateNewItemButton_Click;
            SearchButton.Click += SearchButton_Click;

            // 监听复选框点击事件
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;

            // 禁止自动生成列（防止列重复）
            dataGridView1.AutoGenerateColumns = false;

            // 右键菜单事件
            编辑ToolStripMenuItem.Click += EditMenuItem_Click;
            删除ToolStripMenuItem.Click += DeleteMenuItem_Click;

            // 初始化数据库管理器
            dataManager = new SanVerDataManger.ScanDataVerifyManger();

            // 加载数据到 DataGridView
            LoadData();
        }

        /// <summary>
        /// 当点击单元格内容时（包括复选框）
        /// </summary>
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 检查是否点击的是"启用"列（colIsEnabled）
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "colIsEnabled")
            {
                // 获取当前行的数据
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // 获取复选框的当前值（数据库是 INTEGER 0/1）
                var cellValue = row.Cells["colIsEnabled"].Value;
                bool currentValue = false;
                if (cellValue != null && cellValue != DBNull.Value)
                {
                    currentValue = Convert.ToInt64(cellValue) == 1;
                }
                
                // 点击后的新值是相反的
                bool isChecked = !currentValue;

                // 单选逻辑：如果是勾选操作，先取消其他行的勾选
                if (isChecked)
                {
                    foreach (DataGridViewRow otherRow in dataGridView1.Rows)
                    {
                        if (otherRow.Index != e.RowIndex)
                        {
                            otherRow.Cells["colIsEnabled"].Value = 0;
                        }
                    }
                }

                // 构建事件参数（安全处理 DBNull）
                var startPosValue = row.Cells["colStartPosition"].Value;
                var endPosValue = row.Cells["colEndPosition"].Value;
                
                var args = new VerifyRuleSelectedEventArgs
                {
                    ProductName = row.Cells["colProductName"].Value?.ToString() ?? "",
                    StartPosition = (startPosValue == null || startPosValue == DBNull.Value) ? 0 : Convert.ToInt32(startPosValue),
                    EndPosition = (endPosValue == null || endPosValue == DBNull.Value) ? 0 : Convert.ToInt32(endPosValue),
                    ExpectedValue = row.Cells["colExpectedValue"].Value?.ToString() ?? "",
                    Description = row.Cells["colDescription"].Value?.ToString() ?? "",
                    IsEnabled = isChecked
                };

                // 触发事件，将数据传递给前端
                VerifyRuleSelected?.Invoke(this, args);
            }
        }

        /// <summary>
        /// 查询按钮点击事件 - 根据产品名称搜索
        /// </summary>
        private void SearchButton_Click(object sender, EventArgs e)
        {
            // 获取搜索关键字
            string keyword = SearchTextbox.Text.Trim();

            DataTable dt;
            if (string.IsNullOrEmpty(keyword))
            {
                // 如果搜索框为空，显示全部数据
                dt = dataManager.GetAllRules();
            }
            else
            {
                // 根据产品名称搜索
                dt = dataManager.SearchByProductName(keyword);
            }

            // 绑定搜索结果到 DataGridView
            dataGridView1.DataSource = dt;

            // 显示查询结果数量
            SearchResultlable.Text = $"共查询到 {dt.Rows.Count} 条记录";
        }

        /// <summary>
        /// 从数据库加载数据并绑定到 DataGridView
        /// </summary>
        private void LoadData()
        {
            // 设置列与数据字段的绑定关系
            dataGridView1.Columns["colId"].DataPropertyName = "Id";
            dataGridView1.Columns["colProductName"].DataPropertyName = "ProductName";
            dataGridView1.Columns["colStartPosition"].DataPropertyName = "StartPosition";
            dataGridView1.Columns["colEndPosition"].DataPropertyName = "EndPosition";
            dataGridView1.Columns["colExpectedValue"].DataPropertyName = "ExpectedValue";
            dataGridView1.Columns["colDescription"].DataPropertyName = "Description";
            dataGridView1.Columns["colIsEnabled"].DataPropertyName = "IsEnabled";

            // 从数据库获取所有规则
            DataTable dt = dataManager.GetAllRules();

            // 获取保存的产品名称
            string savedProductName = Properties.Settings.Default.proname ?? "";

            // 根据保存的产品名称设置启用状态（单选）并记录匹配行
            System.Data.DataRow matchedRow = null;
            foreach (System.Data.DataRow row in dt.Rows)
            {
                string productName = row["ProductName"]?.ToString() ?? "";
                if (productName == savedProductName)
                {
                    row["IsEnabled"] = 1;
                    matchedRow = row;
                }
                else
                {
                    row["IsEnabled"] = 0;
                }
            }

            // 绑定到 DataGridView
            dataGridView1.DataSource = dt;

            // 如果有匹配的产品，触发事件同步主页面
            if (matchedRow != null)
            {
                var startPosValue = matchedRow["StartPosition"];
                var endPosValue = matchedRow["EndPosition"];
                
                var args = new VerifyRuleSelectedEventArgs
                {
                    ProductName = matchedRow["ProductName"]?.ToString() ?? "",
                    StartPosition = (startPosValue == null || startPosValue == DBNull.Value) ? 0 : Convert.ToInt32(startPosValue),
                    EndPosition = (endPosValue == null || endPosValue == DBNull.Value) ? 0 : Convert.ToInt32(endPosValue),
                    ExpectedValue = matchedRow["ExpectedValue"]?.ToString() ?? "",
                    Description = matchedRow["Description"]?.ToString() ?? "",
                    IsEnabled = true
                };
                VerifyRuleSelected?.Invoke(this, args);
            }
        }

        private void CreateNewItemButton_Click(object sender, EventArgs e)
        {
            //创建一个窗体作为容器
            Form AddForm = new Form();
            AddForm.Text = "新建产品信息";
            AddForm.Size = new Size(750, 450);
            //创建用户窗体控件
            var addControl = new SanVerDataManger.AddVerifyUserControl();
            //订阅数据变更事件
            addControl.DataChanged += (s, args) =>
            {
                LoadData(); // 刷新本地列表
                DataChanged?.Invoke(this, EventArgs.Empty); // 通知主页面刷新
            };
            //将窗体填满
            addControl.Dock= DockStyle.Fill;
            //将用户窗体放进去
            AddForm.Controls.Add(addControl);
            //显示窗体
            AddForm.ShowDialog();
        }

        /// <summary>
        /// 根据产品名称更新勾选状态（供外部调用）
        /// </summary>
        public void UpdateSelectionByProductName(string productName)
        {
            if (string.IsNullOrEmpty(productName)) return;
            
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string rowProductName = row.Cells["colProductName"].Value?.ToString() ?? "";
                if (rowProductName == productName)
                {
                    row.Cells["colIsEnabled"].Value = 1;
                }
                else
                {
                    row.Cells["colIsEnabled"].Value = 0;
                }
            }
        }

        public event EventHandler BackToMainRequested;
        private void BackMainButton_Click(object sender, EventArgs e)
        {
            //触发事件
            BackToMainRequested?.Invoke(this, EventArgs.Empty);
            

        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //右击时
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                //清除之前选中行
                dataGridView1.ClearSelection();
                // 选中用户右键点击的那一行
                // e.RowIndex 是点击位置的行索引（0, 1, 2...）
                // Selected = true 表示选中这一行（会高亮显示）
                dataGridView1.Rows[e.RowIndex].Selected = true;
                // 设置当前单元格为这一行的第一个单元格
                // CurrentCell 是当前焦点所在的单元格
                // Cells[0] 表示第一列的单元格
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[0];
            }
        }

        /// <summary>
        /// 编辑菜单项点击事件
        /// </summary>
        private void EditMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要编辑的行", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            var idValue = row.Cells["colId"].Value;
            
            // 检查是否是空行
            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("无法编辑空行", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int id = Convert.ToInt32(idValue);
            string productName = row.Cells["colProductName"].Value?.ToString() ?? "";
            
            var startPosValue = row.Cells["colStartPosition"].Value;
            var endPosValue = row.Cells["colEndPosition"].Value;
            int startPosition = (startPosValue == null || startPosValue == DBNull.Value) ? 0 : Convert.ToInt32(startPosValue);
            int endPosition = (endPosValue == null || endPosValue == DBNull.Value) ? 0 : Convert.ToInt32(endPosValue);
            
            string expectedValue = row.Cells["colExpectedValue"].Value?.ToString() ?? "";
            string description = row.Cells["colDescription"].Value?.ToString() ?? "";

            // 创建编辑窗体
            Form editForm = new Form();
            editForm.Text = "编辑产品校验信息";
            editForm.Size = new Size(400, 350);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            // 创建控件
            Label lblProductName = new Label() { Text = "产品名称:", Location = new Point(20, 20), AutoSize = true };
            TextBox txtProductName = new TextBox() { Text = productName, Location = new Point(120, 17), Width = 230 };

            Label lblStartPos = new Label() { Text = "开始位置:", Location = new Point(20, 60), AutoSize = true };
            NumericUpDown numStartPos = new NumericUpDown() { Value = startPosition, Location = new Point(120, 57), Width = 100, Maximum = 9999 };

            Label lblEndPos = new Label() { Text = "结束位置:", Location = new Point(20, 100), AutoSize = true };
            NumericUpDown numEndPos = new NumericUpDown() { Value = endPosition, Location = new Point(120, 97), Width = 100, Maximum = 9999 };

            Label lblExpectedValue = new Label() { Text = "期望值:", Location = new Point(20, 140), AutoSize = true };
            TextBox txtExpectedValue = new TextBox() { Text = expectedValue, Location = new Point(120, 137), Width = 230 };

            Label lblDescription = new Label() { Text = "描述:", Location = new Point(20, 180), AutoSize = true };
            TextBox txtDescription = new TextBox() { Text = description, Location = new Point(120, 177), Width = 230, Height = 60, Multiline = true };

            Button btnSave = new Button() { Text = "保存", Location = new Point(100, 260), Width = 80 };
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;

            Button btnCancel = new Button() { Text = "取消", Location = new Point(200, 260), Width = 80 };
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;

            // 保存按钮事件
            btnSave.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("产品名称不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool success = dataManager.UpdateRule(
                    id,
                    txtProductName.Text.Trim(),
                    (int)numStartPos.Value,
                    (int)numEndPos.Value,
                    txtExpectedValue.Text.Trim(),
                    txtDescription.Text.Trim()
                );

                if (success)
                {
                    MessageBox.Show("修改成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    editForm.Close();
                    LoadData(); // 刷新数据
                    DataChanged?.Invoke(this, EventArgs.Empty); // 通知主界面刷新
                }
                else
                {
                    MessageBox.Show("修改失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancel.Click += (s, args) => editForm.Close();

            // 添加控件到窗体
            editForm.Controls.AddRange(new Control[] {
                lblProductName, txtProductName,
                lblStartPos, numStartPos,
                lblEndPos, numEndPos,
                lblExpectedValue, txtExpectedValue,
                lblDescription, txtDescription,
                btnSave, btnCancel
            });

            editForm.ShowDialog();
        }

        /// <summary>
        /// 删除菜单项点击事件
        /// </summary>
        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择要删除的行", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            var idValue = row.Cells["colId"].Value;
            
            // 检查是否是空行
            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("无法删除空行", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int id = Convert.ToInt32(idValue);
            string productName = row.Cells["colProductName"].Value?.ToString() ?? "";

            // 确认删除
            DialogResult result = MessageBox.Show(
                $"确定要删除产品 \"{productName}\" 的校验规则吗？",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                bool success = dataManager.DeleteRule(id);
                if (success)
                {
                    MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(); // 刷新数据
                    DataChanged?.Invoke(this, EventArgs.Empty); // 通知主界面刷新
                }
                else
                {
                    MessageBox.Show("删除失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    /// <summary>
    /// 校验规则选中事件参数
    /// </summary>
    public class VerifyRuleSelectedEventArgs : EventArgs
    {
        public string ProductName { get; set; }
        public int StartPosition { get; set; }
        public int EndPosition { get; set; }
        public string ExpectedValue { get; set; }
        public string Description { get; set; }
        public bool IsEnabled { get; set; }
    }
}
