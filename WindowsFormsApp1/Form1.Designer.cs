namespace WindowsFormsApp1
{
    partial class Form1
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.btnOpenSerialPort = new System.Windows.Forms.Button();
            this.textBoxReceivedData = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ScanCountLabel = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.COM = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BodecomboBoxPort = new System.Windows.Forms.ComboBox();
            this.BodecomboBoxBaudRate = new System.Windows.Forms.ComboBox();
            this.BodecomboBoxParity = new System.Windows.Forms.ComboBox();
            this.BodecomboBoxDataBits = new System.Windows.Forms.ComboBox();
            this.BodecomboBoxStopBits = new System.Windows.Forms.ComboBox();
            this.SaveSettingsButton = new System.Windows.Forms.Button();
            this.richTextBoxLog = new System.Windows.Forms.RichTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.QRcodeTextbox = new System.Windows.Forms.TextBox();
            this.DataMangerButton = new System.Windows.Forms.Button();
            this.PrintSettingButton = new System.Windows.Forms.Button();
            this.ProducsNametSelectCombox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ScanVerifyInfoLable = new System.Windows.Forms.Label();
            this.VerifyInfoPreviewLable = new System.Windows.Forms.Label();
            this.productNameFindButton = new System.Windows.Forms.Button();
            this.LenthVerCheckbox = new System.Windows.Forms.CheckBox();
            this.ScanRepatVercheckBox = new System.Windows.Forms.CheckBox();
            this.ProductInfoVercheckBox = new System.Windows.Forms.CheckBox();
            this.PLCDataVerifyCheckBox = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.PLCDatatextBOX = new System.Windows.Forms.TextBox();
            this.PlcStopBitcomboBox = new System.Windows.Forms.ComboBox();
            this.plcDatabitCombox = new System.Windows.Forms.ComboBox();
            this.PLCCheckdigitcombox = new System.Windows.Forms.ComboBox();
            this.PLCBaudratecomboBox = new System.Windows.Forms.ComboBox();
            this.PLCComportCombox = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.PLCSPortOpenbutton = new System.Windows.Forms.Button();
            this.LowLimitnumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.HighLimitnumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.PrintMachineControl = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.LowLimitnumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HighLimitnumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOpenSerialPort
            // 
            this.btnOpenSerialPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenSerialPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnOpenSerialPort.FlatAppearance.BorderSize = 0;
            this.btnOpenSerialPort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenSerialPort.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenSerialPort.ForeColor = System.Drawing.Color.White;
            this.btnOpenSerialPort.Location = new System.Drawing.Point(38, 161);
            this.btnOpenSerialPort.Name = "btnOpenSerialPort";
            this.btnOpenSerialPort.Size = new System.Drawing.Size(101, 41);
            this.btnOpenSerialPort.TabIndex = 1;
            this.btnOpenSerialPort.Text = "打开串口";
            this.btnOpenSerialPort.UseVisualStyleBackColor = false;
            this.btnOpenSerialPort.Click += new System.EventHandler(this.btnOpenSerialPort_Click);
            // 
            // textBoxReceivedData
            // 
            this.textBoxReceivedData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.textBoxReceivedData.BackColor = System.Drawing.Color.White;
            this.textBoxReceivedData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxReceivedData.Enabled = false;
            this.textBoxReceivedData.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.textBoxReceivedData.HideSelection = false;
            this.textBoxReceivedData.Location = new System.Drawing.Point(18, 42);
            this.textBoxReceivedData.Multiline = true;
            this.textBoxReceivedData.Name = "textBoxReceivedData";
            this.textBoxReceivedData.ReadOnly = true;
            this.textBoxReceivedData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBoxReceivedData.Size = new System.Drawing.Size(330, 30);
            this.textBoxReceivedData.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.label1.Location = new System.Drawing.Point(35, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 19);
            this.label1.TabIndex = 6;
            this.label1.Text = "二维码数据";
            // 
            // ScanCountLabel
            // 
            this.ScanCountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.ScanCountLabel.AutoSize = true;
            this.ScanCountLabel.BackColor = System.Drawing.Color.Transparent;
            this.ScanCountLabel.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.ScanCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.ScanCountLabel.Location = new System.Drawing.Point(35, 85);
            this.ScanCountLabel.Name = "ScanCountLabel";
            this.ScanCountLabel.Size = new System.Drawing.Size(144, 26);
            this.ScanCountLabel.TabIndex = 93;
            this.ScanCountLabel.Text = "扫描计数: 0/10";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // COM
            // 
            this.COM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.COM.AutoSize = true;
            this.COM.Location = new System.Drawing.Point(175, 221);
            this.COM.Name = "COM";
            this.COM.Size = new System.Drawing.Size(47, 12);
            this.COM.TabIndex = 20;
            this.COM.Text = "COMPORT";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(175, 268);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 21;
            this.label4.Text = "波特率";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(175, 385);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 23;
            this.label6.Text = "停止位";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(175, 311);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 24;
            this.label7.Text = "校验位";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(175, 349);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 32;
            this.label3.Text = "数据位";
            // 
            // BodecomboBoxPort
            // 
            this.BodecomboBoxPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.BodecomboBoxPort.Location = new System.Drawing.Point(38, 213);
            this.BodecomboBoxPort.Name = "BodecomboBoxPort";
            this.BodecomboBoxPort.Size = new System.Drawing.Size(121, 20);
            this.BodecomboBoxPort.TabIndex = 50;
            this.BodecomboBoxPort.SelectedIndexChanged += new System.EventHandler(this.BodecomboBoxPort_SelectedIndexChanged);
            // 
            // BodecomboBoxBaudRate
            // 
            this.BodecomboBoxBaudRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.BodecomboBoxBaudRate.FormattingEnabled = true;
            this.BodecomboBoxBaudRate.Location = new System.Drawing.Point(38, 260);
            this.BodecomboBoxBaudRate.Name = "BodecomboBoxBaudRate";
            this.BodecomboBoxBaudRate.Size = new System.Drawing.Size(121, 20);
            this.BodecomboBoxBaudRate.TabIndex = 40;
            this.BodecomboBoxBaudRate.SelectedIndexChanged += new System.EventHandler(this.BodecomboBoxBaudRate_SelectedIndexChanged);
            // 
            // BodecomboBoxParity
            // 
            this.BodecomboBoxParity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.BodecomboBoxParity.FormattingEnabled = true;
            this.BodecomboBoxParity.Location = new System.Drawing.Point(38, 303);
            this.BodecomboBoxParity.Name = "BodecomboBoxParity";
            this.BodecomboBoxParity.Size = new System.Drawing.Size(121, 20);
            this.BodecomboBoxParity.TabIndex = 41;
            this.BodecomboBoxParity.SelectedIndexChanged += new System.EventHandler(this.BodecomboBoxParity_SelectedIndexChanged);
            // 
            // BodecomboBoxDataBits
            // 
            this.BodecomboBoxDataBits.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.BodecomboBoxDataBits.FormattingEnabled = true;
            this.BodecomboBoxDataBits.Location = new System.Drawing.Point(38, 346);
            this.BodecomboBoxDataBits.Name = "BodecomboBoxDataBits";
            this.BodecomboBoxDataBits.Size = new System.Drawing.Size(121, 20);
            this.BodecomboBoxDataBits.TabIndex = 42;
            this.BodecomboBoxDataBits.SelectedIndexChanged += new System.EventHandler(this.BodecomboBoxDataBits_SelectedIndexChanged);
            // 
            // BodecomboBoxStopBits
            // 
            this.BodecomboBoxStopBits.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.BodecomboBoxStopBits.FormattingEnabled = true;
            this.BodecomboBoxStopBits.Location = new System.Drawing.Point(38, 382);
            this.BodecomboBoxStopBits.Name = "BodecomboBoxStopBits";
            this.BodecomboBoxStopBits.Size = new System.Drawing.Size(121, 20);
            this.BodecomboBoxStopBits.TabIndex = 43;
            this.BodecomboBoxStopBits.SelectedIndexChanged += new System.EventHandler(this.BodecomboBoxStopBits_SelectedIndexChanged);
            // 
            // SaveSettingsButton
            // 
            this.SaveSettingsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SaveSettingsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.SaveSettingsButton.FlatAppearance.BorderSize = 0;
            this.SaveSettingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveSettingsButton.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.SaveSettingsButton.ForeColor = System.Drawing.Color.White;
            this.SaveSettingsButton.Location = new System.Drawing.Point(818, 638);
            this.SaveSettingsButton.Name = "SaveSettingsButton";
            this.SaveSettingsButton.Size = new System.Drawing.Size(100, 38);
            this.SaveSettingsButton.TabIndex = 55;
            this.SaveSettingsButton.Text = "保存配置";
            this.SaveSettingsButton.UseVisualStyleBackColor = false;
            this.SaveSettingsButton.Click += new System.EventHandler(this.SaveSettingsButton_Click);
            // 
            // richTextBoxLog
            // 
            this.richTextBoxLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBoxLog.BackColor = System.Drawing.Color.White;
            this.richTextBoxLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBoxLog.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.richTextBoxLog.Location = new System.Drawing.Point(617, 66);
            this.richTextBoxLog.Name = "richTextBoxLog";
            this.richTextBoxLog.Size = new System.Drawing.Size(633, 498);
            this.richTextBoxLog.TabIndex = 56;
            this.richTextBoxLog.Text = "";
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.Location = new System.Drawing.Point(891, 22);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(39, 16);
            this.label14.TabIndex = 57;
            this.label14.Text = "日志";
            // 
            // label15
            // 
            this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(943, 650);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(89, 12);
            this.label15.TabIndex = 58;
            this.label15.Text = "二维码位数设定";
            // 
            // QRcodeTextbox
            // 
            this.QRcodeTextbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.QRcodeTextbox.Location = new System.Drawing.Point(1038, 638);
            this.QRcodeTextbox.Multiline = true;
            this.QRcodeTextbox.Name = "QRcodeTextbox";
            this.QRcodeTextbox.Size = new System.Drawing.Size(95, 35);
            this.QRcodeTextbox.TabIndex = 59;
            // 
            // DataMangerButton
            // 
            this.DataMangerButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DataMangerButton.AutoSize = true;
            this.DataMangerButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.DataMangerButton.FlatAppearance.BorderSize = 0;
            this.DataMangerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DataMangerButton.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.DataMangerButton.ForeColor = System.Drawing.Color.White;
            this.DataMangerButton.Location = new System.Drawing.Point(18, 687);
            this.DataMangerButton.Name = "DataMangerButton";
            this.DataMangerButton.Size = new System.Drawing.Size(204, 90);
            this.DataMangerButton.TabIndex = 60;
            this.DataMangerButton.Text = "数据管理";
            this.DataMangerButton.UseVisualStyleBackColor = false;
            this.DataMangerButton.Click += new System.EventHandler(this.DataMangerButton_Click);
            // 
            // PrintSettingButton
            // 
            this.PrintSettingButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.PrintSettingButton.AutoSize = true;
            this.PrintSettingButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.PrintSettingButton.FlatAppearance.BorderSize = 0;
            this.PrintSettingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PrintSettingButton.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.PrintSettingButton.ForeColor = System.Drawing.Color.White;
            this.PrintSettingButton.Location = new System.Drawing.Point(240, 687);
            this.PrintSettingButton.Name = "PrintSettingButton";
            this.PrintSettingButton.Size = new System.Drawing.Size(204, 90);
            this.PrintSettingButton.TabIndex = 92;
            this.PrintSettingButton.Text = "打印设置";
            this.PrintSettingButton.UseVisualStyleBackColor = false;
            this.PrintSettingButton.Click += new System.EventHandler(this.PrintSettingButton_Click);
            // 
            // ProducsNametSelectCombox
            // 
            this.ProducsNametSelectCombox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.ProducsNametSelectCombox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ProducsNametSelectCombox.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ProducsNametSelectCombox.FormattingEnabled = true;
            this.ProducsNametSelectCombox.Location = new System.Drawing.Point(36, 456);
            this.ProducsNametSelectCombox.Name = "ProducsNametSelectCombox";
            this.ProducsNametSelectCombox.Size = new System.Drawing.Size(192, 24);
            this.ProducsNametSelectCombox.TabIndex = 63;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(35, 430);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(187, 27);
            this.label2.TabIndex = 64;
            this.label2.Text = "产品名称";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.UseMnemonic = false;
            // 
            // ScanVerifyInfoLable
            // 
            this.ScanVerifyInfoLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.ScanVerifyInfoLable.AutoSize = true;
            this.ScanVerifyInfoLable.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ScanVerifyInfoLable.Location = new System.Drawing.Point(35, 510);
            this.ScanVerifyInfoLable.Name = "ScanVerifyInfoLable";
            this.ScanVerifyInfoLable.Size = new System.Drawing.Size(171, 22);
            this.ScanVerifyInfoLable.TabIndex = 65;
            this.ScanVerifyInfoLable.Text = "二维码校验信息";
            this.ScanVerifyInfoLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ScanVerifyInfoLable.UseMnemonic = false;
            // 
            // VerifyInfoPreviewLable
            // 
            this.VerifyInfoPreviewLable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.VerifyInfoPreviewLable.AutoSize = true;
            this.VerifyInfoPreviewLable.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.VerifyInfoPreviewLable.ForeColor = System.Drawing.Color.Gold;
            this.VerifyInfoPreviewLable.Location = new System.Drawing.Point(48, 542);
            this.VerifyInfoPreviewLable.Name = "VerifyInfoPreviewLable";
            this.VerifyInfoPreviewLable.Size = new System.Drawing.Size(0, 22);
            this.VerifyInfoPreviewLable.TabIndex = 66;
            this.VerifyInfoPreviewLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.VerifyInfoPreviewLable.UseMnemonic = false;
            // 
            // productNameFindButton
            // 
            this.productNameFindButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.productNameFindButton.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.productNameFindButton.ForeColor = System.Drawing.Color.LimeGreen;
            this.productNameFindButton.Location = new System.Drawing.Point(460, 687);
            this.productNameFindButton.Name = "productNameFindButton";
            this.productNameFindButton.Size = new System.Drawing.Size(221, 90);
            this.productNameFindButton.TabIndex = 67;
            this.productNameFindButton.Text = "查询产品校验信息种类";
            this.productNameFindButton.UseVisualStyleBackColor = true;
            this.productNameFindButton.Click += new System.EventHandler(this.productNameFindButton_Click);
            // 
            // LenthVerCheckbox
            // 
            this.LenthVerCheckbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.LenthVerCheckbox.AutoSize = true;
            this.LenthVerCheckbox.Location = new System.Drawing.Point(777, 704);
            this.LenthVerCheckbox.Name = "LenthVerCheckbox";
            this.LenthVerCheckbox.Size = new System.Drawing.Size(108, 16);
            this.LenthVerCheckbox.TabIndex = 68;
            this.LenthVerCheckbox.Text = "二维码长度校验";
            this.LenthVerCheckbox.UseVisualStyleBackColor = true;
            // 
            // ScanRepatVercheckBox
            // 
            this.ScanRepatVercheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ScanRepatVercheckBox.AutoSize = true;
            this.ScanRepatVercheckBox.Location = new System.Drawing.Point(1024, 704);
            this.ScanRepatVercheckBox.Name = "ScanRepatVercheckBox";
            this.ScanRepatVercheckBox.Size = new System.Drawing.Size(108, 16);
            this.ScanRepatVercheckBox.TabIndex = 69;
            this.ScanRepatVercheckBox.Text = "二维码重复校验";
            this.ScanRepatVercheckBox.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ScanRepatVercheckBox.UseVisualStyleBackColor = true;
            // 
            // ProductInfoVercheckBox
            // 
            this.ProductInfoVercheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ProductInfoVercheckBox.AutoSize = true;
            this.ProductInfoVercheckBox.Location = new System.Drawing.Point(902, 704);
            this.ProductInfoVercheckBox.Name = "ProductInfoVercheckBox";
            this.ProductInfoVercheckBox.Size = new System.Drawing.Size(96, 16);
            this.ProductInfoVercheckBox.TabIndex = 70;
            this.ProductInfoVercheckBox.Text = "产品信息校验";
            this.ProductInfoVercheckBox.UseVisualStyleBackColor = true;
            // 
            // PLCDataVerifyCheckBox
            // 
            this.PLCDataVerifyCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.PLCDataVerifyCheckBox.AutoSize = true;
            this.PLCDataVerifyCheckBox.Location = new System.Drawing.Point(1155, 704);
            this.PLCDataVerifyCheckBox.Name = "PLCDataVerifyCheckBox";
            this.PLCDataVerifyCheckBox.Size = new System.Drawing.Size(90, 16);
            this.PLCDataVerifyCheckBox.TabIndex = 90;
            this.PLCDataVerifyCheckBox.Text = "PLC数据校验";
            this.PLCDataVerifyCheckBox.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.label5.Location = new System.Drawing.Point(374, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 19);
            this.label5.TabIndex = 71;
            this.label5.Text = "游隙";
            // 
            // PLCDatatextBOX
            // 
            this.PLCDatatextBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PLCDatatextBOX.BackColor = System.Drawing.Color.White;
            this.PLCDatatextBOX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PLCDatatextBOX.Enabled = false;
            this.PLCDatatextBOX.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.PLCDatatextBOX.HideSelection = false;
            this.PLCDatatextBOX.Location = new System.Drawing.Point(368, 42);
            this.PLCDatatextBOX.Multiline = true;
            this.PLCDatatextBOX.Name = "PLCDatatextBOX";
            this.PLCDatatextBOX.ReadOnly = true;
            this.PLCDatatextBOX.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.PLCDatatextBOX.Size = new System.Drawing.Size(157, 30);
            this.PLCDatatextBOX.TabIndex = 72;
            // 
            // PlcStopBitcomboBox
            // 
            this.PlcStopBitcomboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PlcStopBitcomboBox.FormattingEnabled = true;
            this.PlcStopBitcomboBox.Items.AddRange(new object[] {
            "1",
            "1.5",
            "2"});
            this.PlcStopBitcomboBox.Location = new System.Drawing.Point(368, 382);
            this.PlcStopBitcomboBox.Name = "PlcStopBitcomboBox";
            this.PlcStopBitcomboBox.Size = new System.Drawing.Size(121, 20);
            this.PlcStopBitcomboBox.TabIndex = 82;
            this.PlcStopBitcomboBox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);
            // 
            // plcDatabitCombox
            // 
            this.plcDatabitCombox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.plcDatabitCombox.FormattingEnabled = true;
            this.plcDatabitCombox.Items.AddRange(new object[] {
            "5",
            "6",
            "7",
            "8"});
            this.plcDatabitCombox.Location = new System.Drawing.Point(368, 346);
            this.plcDatabitCombox.Name = "plcDatabitCombox";
            this.plcDatabitCombox.Size = new System.Drawing.Size(121, 20);
            this.plcDatabitCombox.TabIndex = 81;
            this.plcDatabitCombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);
            // 
            // PLCCheckdigitcombox
            // 
            this.PLCCheckdigitcombox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PLCCheckdigitcombox.FormattingEnabled = true;
            this.PLCCheckdigitcombox.Items.AddRange(new object[] {
            "None",
            "Odd",
            "Even",
            "Mark",
            "Space"});
            this.PLCCheckdigitcombox.Location = new System.Drawing.Point(368, 303);
            this.PLCCheckdigitcombox.Name = "PLCCheckdigitcombox";
            this.PLCCheckdigitcombox.Size = new System.Drawing.Size(121, 20);
            this.PLCCheckdigitcombox.TabIndex = 80;
            this.PLCCheckdigitcombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);
            // 
            // PLCBaudratecomboBox
            // 
            this.PLCBaudratecomboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PLCBaudratecomboBox.FormattingEnabled = true;
            this.PLCBaudratecomboBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.PLCBaudratecomboBox.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.PLCBaudratecomboBox.Location = new System.Drawing.Point(368, 260);
            this.PLCBaudratecomboBox.Name = "PLCBaudratecomboBox";
            this.PLCBaudratecomboBox.Size = new System.Drawing.Size(121, 20);
            this.PLCBaudratecomboBox.TabIndex = 79;
            this.PLCBaudratecomboBox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);
            // 
            // PLCComportCombox
            // 
            this.PLCComportCombox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PLCComportCombox.Location = new System.Drawing.Point(368, 213);
            this.PLCComportCombox.Name = "PLCComportCombox";
            this.PLCComportCombox.Size = new System.Drawing.Size(121, 20);
            this.PLCComportCombox.TabIndex = 83;
            this.PLCComportCombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(505, 349);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 12);
            this.label8.TabIndex = 78;
            this.label8.Text = "数据位";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(505, 311);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 12);
            this.label9.TabIndex = 77;
            this.label9.Text = "校验位";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(505, 385);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 12);
            this.label10.TabIndex = 76;
            this.label10.Text = "停止位";
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(505, 268);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 75;
            this.label11.Text = "波特率";
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(505, 221);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 12);
            this.label12.TabIndex = 74;
            this.label12.Text = "COMPORT";
            // 
            // PLCSPortOpenbutton
            // 
            this.PLCSPortOpenbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.PLCSPortOpenbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.PLCSPortOpenbutton.FlatAppearance.BorderSize = 0;
            this.PLCSPortOpenbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PLCSPortOpenbutton.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.PLCSPortOpenbutton.ForeColor = System.Drawing.Color.White;
            this.PLCSPortOpenbutton.Location = new System.Drawing.Point(368, 161);
            this.PLCSPortOpenbutton.Name = "PLCSPortOpenbutton";
            this.PLCSPortOpenbutton.Size = new System.Drawing.Size(101, 41);
            this.PLCSPortOpenbutton.TabIndex = 73;
            this.PLCSPortOpenbutton.Text = "打开串口";
            this.PLCSPortOpenbutton.UseVisualStyleBackColor = false;
            this.PLCSPortOpenbutton.Click += new System.EventHandler(this.PLCSPortOpenbutton_Click);
            // 
            // LowLimitnumericUpDown
            // 
            this.LowLimitnumericUpDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.LowLimitnumericUpDown.DecimalPlaces = 3;
            this.LowLimitnumericUpDown.Location = new System.Drawing.Point(776, 758);
            this.LowLimitnumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.LowLimitnumericUpDown.Name = "LowLimitnumericUpDown";
            this.LowLimitnumericUpDown.Size = new System.Drawing.Size(120, 21);
            this.LowLimitnumericUpDown.TabIndex = 84;
            this.LowLimitnumericUpDown.ValueChanged += new System.EventHandler(this.NumericUpDown_ValueChanged);
            // 
            // HighLimitnumericUpDown
            // 
            this.HighLimitnumericUpDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.HighLimitnumericUpDown.DecimalPlaces = 3;
            this.HighLimitnumericUpDown.Location = new System.Drawing.Point(1000, 760);
            this.HighLimitnumericUpDown.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.HighLimitnumericUpDown.Name = "HighLimitnumericUpDown";
            this.HighLimitnumericUpDown.Size = new System.Drawing.Size(120, 21);
            this.HighLimitnumericUpDown.TabIndex = 85;
            this.HighLimitnumericUpDown.ValueChanged += new System.EventHandler(this.NumericUpDown_ValueChanged);
            // 
            // label13
            // 
            this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(733, 762);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(29, 12);
            this.label13.TabIndex = 86;
            this.label13.Text = "下限";
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(960, 767);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(29, 12);
            this.label16.TabIndex = 87;
            this.label16.Text = "上限";
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.Location = new System.Drawing.Point(547, 56);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(25, 16);
            this.label17.TabIndex = 91;
            this.label17.Text = "mm";
            // 
            // PrintMachineControl
            // 
            this.PrintMachineControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.PrintMachineControl.AutoSize = true;
            this.PrintMachineControl.Location = new System.Drawing.Point(777, 727);
            this.PrintMachineControl.Name = "PrintMachineControl";
            this.PrintMachineControl.Size = new System.Drawing.Size(96, 16);
            this.PrintMachineControl.TabIndex = 94;
            this.PrintMachineControl.Text = "是否执行打印";
            this.PrintMachineControl.UseVisualStyleBackColor = false;
            this.PrintMachineControl.CheckedChanged += new System.EventHandler(this.PrintMachineControl_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = false;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1262, 861);
            this.Controls.Add(this.PrintMachineControl);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.ScanCountLabel);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.HighLimitnumericUpDown);
            this.Controls.Add(this.LowLimitnumericUpDown);
            this.Controls.Add(this.PlcStopBitcomboBox);
            this.Controls.Add(this.plcDatabitCombox);
            this.Controls.Add(this.PLCCheckdigitcombox);
            this.Controls.Add(this.PLCBaudratecomboBox);
            this.Controls.Add(this.PLCComportCombox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.PLCSPortOpenbutton);
            this.Controls.Add(this.PLCDatatextBOX);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.PLCDataVerifyCheckBox);
            this.Controls.Add(this.ProductInfoVercheckBox);
            this.Controls.Add(this.ScanRepatVercheckBox);
            this.Controls.Add(this.LenthVerCheckbox);
            this.Controls.Add(this.productNameFindButton);
            this.Controls.Add(this.VerifyInfoPreviewLable);
            this.Controls.Add(this.ScanVerifyInfoLable);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ProducsNametSelectCombox);
            this.Controls.Add(this.PrintSettingButton);
            this.Controls.Add(this.DataMangerButton);
            this.Controls.Add(this.QRcodeTextbox);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.richTextBoxLog);
            this.Controls.Add(this.SaveSettingsButton);
            this.Controls.Add(this.BodecomboBoxStopBits);
            this.Controls.Add(this.BodecomboBoxDataBits);
            this.Controls.Add(this.BodecomboBoxParity);
            this.Controls.Add(this.BodecomboBoxBaudRate);
            this.Controls.Add(this.BodecomboBoxPort);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.COM);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxReceivedData);
            this.Controls.Add(this.btnOpenSerialPort);
            this.MinimumSize = new System.Drawing.Size(820, 489);
            this.Name = "Form1";
            this.Text = "产品质量检测系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.LowLimitnumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HighLimitnumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button btnOpenSerialPort;
        private System.Windows.Forms.TextBox textBoxReceivedData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label ScanCountLabel;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Label COM;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox BodecomboBoxPort;
        private System.Windows.Forms.ComboBox BodecomboBoxBaudRate;
        private System.Windows.Forms.ComboBox BodecomboBoxParity;
        private System.Windows.Forms.ComboBox BodecomboBoxDataBits;
        private System.Windows.Forms.ComboBox BodecomboBoxStopBits;
        private System.Windows.Forms.Button SaveSettingsButton;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox QRcodeTextbox;
        private System.Windows.Forms.Button DataMangerButton;
        private System.Windows.Forms.Button PrintSettingButton;
        private System.Windows.Forms.ComboBox ProducsNametSelectCombox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label ScanVerifyInfoLable;
        private System.Windows.Forms.Label VerifyInfoPreviewLable;
        private System.Windows.Forms.Button productNameFindButton;
        private System.Windows.Forms.CheckBox LenthVerCheckbox;
        private System.Windows.Forms.CheckBox ScanRepatVercheckBox;
        private System.Windows.Forms.CheckBox ProductInfoVercheckBox;
        private System.Windows.Forms.CheckBox PLCDataVerifyCheckBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox PLCDatatextBOX;
        private System.Windows.Forms.ComboBox PlcStopBitcomboBox;
        private System.Windows.Forms.ComboBox plcDatabitCombox;
        private System.Windows.Forms.ComboBox PLCCheckdigitcombox;
        private System.Windows.Forms.ComboBox PLCBaudratecomboBox;
        private System.Windows.Forms.ComboBox PLCComportCombox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button PLCSPortOpenbutton;
        private System.Windows.Forms.NumericUpDown LowLimitnumericUpDown;
        private System.Windows.Forms.NumericUpDown HighLimitnumericUpDown;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.CheckBox PrintMachineControl;
    }
}
