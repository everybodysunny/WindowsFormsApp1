namespace WindowsFormsApp1.ProductFindUserControl.SanVerDataManger
{
    partial class AddVerifyUserControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ExpectedValuetextBox = new System.Windows.Forms.TextBox();
            this.DescriptiontextBox = new System.Windows.Forms.TextBox();
            this.ConfirmButton = new System.Windows.Forms.Button();
            this.Cancelbutton = new System.Windows.Forms.Button();
            this.StartPositionnumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.EndPositionnumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ProductNametextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.StartPositionnumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EndPositionnumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(29, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "请输入产品名称";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(29, 267);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "产品描述";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(29, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "校验字符";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(29, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "校验字符结束位";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(29, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "校验开始字符位置";
            // 
            // ProductNametextBox
            // 
            this.ProductNametextBox.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ProductNametextBox.Location = new System.Drawing.Point(246, 17);
            this.ProductNametextBox.Name = "ProductNametextBox";
            this.ProductNametextBox.Size = new System.Drawing.Size(259, 26);
            this.ProductNametextBox.TabIndex = 5;
            // 
            // ExpectedValuetextBox
            // 
            this.ExpectedValuetextBox.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ExpectedValuetextBox.Location = new System.Drawing.Point(246, 188);
            this.ExpectedValuetextBox.Name = "ExpectedValuetextBox";
            this.ExpectedValuetextBox.Size = new System.Drawing.Size(438, 26);
            this.ExpectedValuetextBox.TabIndex = 8;
            // 
            // DescriptiontextBox
            // 
            this.DescriptiontextBox.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.DescriptiontextBox.Location = new System.Drawing.Point(246, 236);
            this.DescriptiontextBox.Multiline = true;
            this.DescriptiontextBox.Name = "DescriptiontextBox";
            this.DescriptiontextBox.Size = new System.Drawing.Size(438, 81);
            this.DescriptiontextBox.TabIndex = 9;
            // 
            // ConfirmButton
            // 
            this.ConfirmButton.Location = new System.Drawing.Point(88, 323);
            this.ConfirmButton.Name = "ConfirmButton";
            this.ConfirmButton.Size = new System.Drawing.Size(107, 32);
            this.ConfirmButton.TabIndex = 10;
            this.ConfirmButton.Text = "确认";
            this.ConfirmButton.UseVisualStyleBackColor = true;
            // 
            // Cancelbutton
            // 
            this.Cancelbutton.Location = new System.Drawing.Point(374, 323);
            this.Cancelbutton.Name = "Cancelbutton";
            this.Cancelbutton.Size = new System.Drawing.Size(124, 32);
            this.Cancelbutton.TabIndex = 11;
            this.Cancelbutton.Text = "取消";
            this.Cancelbutton.UseVisualStyleBackColor = true;
            // 
            // StartPositionnumericUpDown
            // 
            this.StartPositionnumericUpDown.Location = new System.Drawing.Point(246, 74);
            this.StartPositionnumericUpDown.Name = "StartPositionnumericUpDown";
            this.StartPositionnumericUpDown.Size = new System.Drawing.Size(120, 21);
            this.StartPositionnumericUpDown.TabIndex = 12;
            // 
            // EndPositionnumericUpDown
            // 
            this.EndPositionnumericUpDown.Location = new System.Drawing.Point(246, 134);
            this.EndPositionnumericUpDown.Name = "EndPositionnumericUpDown";
            this.EndPositionnumericUpDown.Size = new System.Drawing.Size(114, 21);
            this.EndPositionnumericUpDown.TabIndex = 13;
            // 
            // AddVerifyUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.EndPositionnumericUpDown);
            this.Controls.Add(this.StartPositionnumericUpDown);
            this.Controls.Add(this.Cancelbutton);
            this.Controls.Add(this.ConfirmButton);
            this.Controls.Add(this.DescriptiontextBox);
            this.Controls.Add(this.ExpectedValuetextBox);
            this.Controls.Add(this.ProductNametextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AddVerifyUserControl";
            this.Size = new System.Drawing.Size(708, 369);
            ((System.ComponentModel.ISupportInitialize)(this.StartPositionnumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EndPositionnumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox ExpectedValuetextBox;
        private System.Windows.Forms.TextBox DescriptiontextBox;
        private System.Windows.Forms.Button ConfirmButton;
        private System.Windows.Forms.Button Cancelbutton;
        private System.Windows.Forms.NumericUpDown StartPositionnumericUpDown;
        private System.Windows.Forms.NumericUpDown EndPositionnumericUpDown;
        private System.Windows.Forms.TextBox ProductNametextBox;
    }
}
