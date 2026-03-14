# Form1 中集成 Modbus RTU 从站功能说明

## 📋 功能概述

已在 Form1.cs 中添加了完整的 Modbus RTU 从站功能，用于接收 PLC 通过 Modbus RTU 协议发送的数据。

---

## 🎨 界面控件添加指南

### 需要在 Form1.Designer.cs 中添加以下控件：

#### 1️⃣ **GroupBox - PLC数据区域**
```csharp
private System.Windows.Forms.GroupBox groupBoxPLC;
```

#### 2️⃣ **TextBox - 显示接收的PLC数据**
```csharp
private System.Windows.Forms.TextBox txtPLCData;
```

#### 3️⃣ **Button - 打开/关闭串口**
```csharp
private System.Windows.Forms.Button btnPLCOpenPort;
```

#### 4️⃣ **5个 ComboBox - 串口参数**
```csharp
private System.Windows.Forms.ComboBox PLCComboBoxPort;      // COM口
private System.Windows.Forms.ComboBox PLCComboBoxBaudRate;  // 波特率
private System.Windows.Forms.ComboBox PLCComboBoxParity;    // 校验位
private System.Windows.Forms.ComboBox PLCComboBoxDataBits;  // 数据位
private System.Windows.Forms.ComboBox PLCComboBoxStopBits;  // 停止位
```

#### 5️⃣ **5个 Label - 标签**
```csharp
private System.Windows.Forms.Label lblPLCPort;      // "COM口"
private System.Windows.Forms.Label lblPLCBaudRate;  // "波特率"
private System.Windows.Forms.Label lblPLCParity;    // "校验位"
private System.Windows.Forms.Label lblPLCDataBits;  // "数据位"
private System.Windows.Forms.Label lblPLCStopBits;  // "停止位"
```

---

## 🔧 在 Form1.Designer.cs 中添加控件初始化代码

在 `InitializeComponent()` 方法中添加：

```csharp
private void InitializeComponent()
{
    // ... 现有代码 ...

    // PLC 数据区域
    this.groupBoxPLC = new System.Windows.Forms.GroupBox();
    this.txtPLCData = new System.Windows.Forms.TextBox();
    this.btnPLCOpenPort = new System.Windows.Forms.Button();
    this.PLCComboBoxPort = new System.Windows.Forms.ComboBox();
    this.PLCComboBoxBaudRate = new System.Windows.Forms.ComboBox();
    this.PLCComboBoxParity = new System.Windows.Forms.ComboBox();
    this.PLCComboBoxDataBits = new System.Windows.Forms.ComboBox();
    this.PLCComboBoxStopBits = new System.Windows.Forms.ComboBox();
    this.lblPLCPort = new System.Windows.Forms.Label();
    this.lblPLCBaudRate = new System.Windows.Forms.Label();
    this.lblPLCParity = new System.Windows.Forms.Label();
    this.lblPLCDataBits = new System.Windows.Forms.Label();
    this.lblPLCStopBits = new System.Windows.Forms.Label();

    this.groupBoxPLC.SuspendLayout();
    this.SuspendLayout();

    // 
    // groupBoxPLC
    // 
    this.groupBoxPLC.Controls.Add(this.txtPLCData);
    this.groupBoxPLC.Controls.Add(this.btnPLCOpenPort);
    this.groupBoxPLC.Controls.Add(this.PLCComboBoxPort);
    this.groupBoxPLC.Controls.Add(this.PLCComboBoxBaudRate);
    this.groupBoxPLC.Controls.Add(this.PLCComboBoxParity);
    this.groupBoxPLC.Controls.Add(this.PLCComboBoxDataBits);
    this.groupBoxPLC.Controls.Add(this.PLCComboBoxStopBits);
    this.groupBoxPLC.Controls.Add(this.lblPLCPort);
    this.groupBoxPLC.Controls.Add(this.lblPLCBaudRate);
    this.groupBoxPLC.Controls.Add(this.lblPLCParity);
    this.groupBoxPLC.Controls.Add(this.lblPLCDataBits);
    this.groupBoxPLC.Controls.Add(this.lblPLCStopBits);
    this.groupBoxPLC.Location = new System.Drawing.Point(20, 400);  // 根据实际调整位置
    this.groupBoxPLC.Name = "groupBoxPLC";
    this.groupBoxPLC.Size = new System.Drawing.Size(250, 350);
    this.groupBoxPLC.TabIndex = 0;
    this.groupBoxPLC.TabStop = false;
    this.groupBoxPLC.Text = "PLC数据";

    // 
    // txtPLCData
    // 
    this.txtPLCData.Location = new System.Drawing.Point(20, 30);
    this.txtPLCData.Multiline = true;
    this.txtPLCData.Name = "txtPLCData";
    this.txtPLCData.ReadOnly = true;
    this.txtPLCData.Size = new System.Drawing.Size(210, 60);
    this.txtPLCData.TabIndex = 0;

    // 
    // btnPLCOpenPort
    // 
    this.btnPLCOpenPort.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
    this.btnPLCOpenPort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
    this.btnPLCOpenPort.ForeColor = System.Drawing.Color.White;
    this.btnPLCOpenPort.Location = new System.Drawing.Point(20, 100);
    this.btnPLCOpenPort.Name = "btnPLCOpenPort";
    this.btnPLCOpenPort.Size = new System.Drawing.Size(210, 35);
    this.btnPLCOpenPort.TabIndex = 1;
    this.btnPLCOpenPort.Text = "打开串口";
    this.btnPLCOpenPort.UseVisualStyleBackColor = false;
    this.btnPLCOpenPort.Click += new System.EventHandler(this.btnPLCOpenPort_Click);

    // 
    // PLCComboBoxPort
    // 
    this.PLCComboBoxPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComboBoxPort.FormattingEnabled = true;
    this.PLCComboBoxPort.Location = new System.Drawing.Point(90, 145);
    this.PLCComboBoxPort.Name = "PLCComboBoxPort";
    this.PLCComboBoxPort.Size = new System.Drawing.Size(140, 23);
    this.PLCComboBoxPort.TabIndex = 2;
    this.PLCComboBoxPort.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCComboBoxBaudRate
    // 
    this.PLCComboBoxBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComboBoxBaudRate.FormattingEnabled = true;
    this.PLCComboBoxBaudRate.Location = new System.Drawing.Point(90, 180);
    this.PLCComboBoxBaudRate.Name = "PLCComboBoxBaudRate";
    this.PLCComboBoxBaudRate.Size = new System.Drawing.Size(140, 23);
    this.PLCComboBoxBaudRate.TabIndex = 3;
    this.PLCComboBoxBaudRate.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCComboBoxParity
    // 
    this.PLCComboBoxParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComboBoxParity.FormattingEnabled = true;
    this.PLCComboBoxParity.Location = new System.Drawing.Point(90, 215);
    this.PLCComboBoxParity.Name = "PLCComboBoxParity";
    this.PLCComboBoxParity.Size = new System.Drawing.Size(140, 23);
    this.PLCComboBoxParity.TabIndex = 4;
    this.PLCComboBoxParity.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCComboBoxDataBits
    // 
    this.PLCComboBoxDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComboBoxDataBits.FormattingEnabled = true;
    this.PLCComboBoxDataBits.Location = new System.Drawing.Point(90, 250);
    this.PLCComboBoxDataBits.Name = "PLCComboBoxDataBits";
    this.PLCComboBoxDataBits.Size = new System.Drawing.Size(140, 23);
    this.PLCComboBoxDataBits.TabIndex = 5;
    this.PLCComboBoxDataBits.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCComboBoxStopBits
    // 
    this.PLCComboBoxStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComboBoxStopBits.FormattingEnabled = true;
    this.PLCComboBoxStopBits.Location = new System.Drawing.Point(90, 285);
    this.PLCComboBoxStopBits.Name = "PLCComboBoxStopBits";
    this.PLCComboBoxStopBits.Size = new System.Drawing.Size(140, 23);
    this.PLCComboBoxStopBits.TabIndex = 6;
    this.PLCComboBoxStopBits.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 标签
    this.lblPLCPort.AutoSize = true;
    this.lblPLCPort.Location = new System.Drawing.Point(20, 148);
    this.lblPLCPort.Name = "lblPLCPort";
    this.lblPLCPort.Size = new System.Drawing.Size(60, 15);
    this.lblPLCPort.TabIndex = 7;
    this.lblPLCPort.Text = "COM口:";

    this.lblPLCBaudRate.AutoSize = true;
    this.lblPLCBaudRate.Location = new System.Drawing.Point(20, 183);
    this.lblPLCBaudRate.Name = "lblPLCBaudRate";
    this.lblPLCBaudRate.Size = new System.Drawing.Size(60, 15);
    this.lblPLCBaudRate.TabIndex = 8;
    this.lblPLCBaudRate.Text = "波特率:";

    this.lblPLCParity.AutoSize = true;
    this.lblPLCParity.Location = new System.Drawing.Point(20, 218);
    this.lblPLCParity.Name = "lblPLCParity";
    this.lblPLCParity.Size = new System.Drawing.Size(60, 15);
    this.lblPLCParity.TabIndex = 9;
    this.lblPLCParity.Text = "校验位:";

    this.lblPLCDataBits.AutoSize = true;
    this.lblPLCDataBits.Location = new System.Drawing.Point(20, 253);
    this.lblPLCDataBits.Name = "lblPLCDataBits";
    this.lblPLCDataBits.Size = new System.Drawing.Size(60, 15);
    this.lblPLCDataBits.TabIndex = 10;
    this.lblPLCDataBits.Text = "数据位:";

    this.lblPLCStopBits.AutoSize = true;
    this.lblPLCStopBits.Location = new System.Drawing.Point(20, 288);
    this.lblPLCStopBits.Name = "lblPLCStopBits";
    this.lblPLCStopBits.Size = new System.Drawing.Size(60, 15);
    this.lblPLCStopBits.TabIndex = 11;
    this.lblPLCStopBits.Text = "停止位:";

    // 添加到窗体
    this.Controls.Add(this.groupBoxPLC);

    this.groupBoxPLC.ResumeLayout(false);
    this.groupBoxPLC.PerformLayout();
    this.ResumeLayout(false);
}
```

---

## 📝 在 Form1.cs 中添加事件处理方法

在 Form1.cs 中添加以下方法（在现有代码的适当位置）：

```csharp
/// <summary>
/// PLC 打开串口按钮点击事件
/// </summary>
private void btnPLCOpenPort_Click(object sender, EventArgs e)
{
    if (modbusRtuSlave == null || !modbusRtuSlave.IsRunning)
    {
        // 从界面获取参数
        if (PLCComboBoxPort.SelectedItem == null)
        {
            LogWarning("请选择PLC串口");
            return;
        }

        plcComPort = PLCComboBoxPort.SelectedItem.ToString();
        plcBaudRate = PLCComboBoxBaudRate.SelectedItem?.ToString() ?? "9600";
        plcParity = PLCComboBoxParity.SelectedItem?.ToString() ?? "None";
        plcDataBits = PLCComboBoxDataBits.SelectedItem?.ToString() ?? "8";
        plcStopBits = PLCComboBoxStopBits.SelectedItem?.ToString() ?? "1";

        // 保存配置
        SavePLCSettings();

        // 启动从站
        StartModbusSlave();

        if (modbusRtuSlave != null && modbusRtuSlave.IsRunning)
        {
            btnPLCOpenPort.Text = "关闭串口";
            btnPLCOpenPort.BackColor = Color.Red;
        }
    }
    else
    {
        // 停止从站
        StopModbusSlave();
        btnPLCOpenPort.Text = "打开串口";
        btnPLCOpenPort.BackColor = Color.FromArgb(52, 152, 219);
    }
}

/// <summary>
/// PLC ComboBox 选择变化事件
/// </summary>
private void PLCComboBox_SelectedIndexChanged(object sender, EventArgs e)
{
    if (PLCComboBoxPort.SelectedItem != null)
        plcComPort = PLCComboBoxPort.SelectedItem.ToString();
    if (PLCComboBoxBaudRate.SelectedItem != null)
        plcBaudRate = PLCComboBoxBaudRate.SelectedItem.ToString();
    if (PLCComboBoxParity.SelectedItem != null)
        plcParity = PLCComboBoxParity.SelectedItem.ToString();
    if (PLCComboBoxDataBits.SelectedItem != null)
        plcDataBits = PLCComboBoxDataBits.SelectedItem.ToString();
    if (PLCComboBoxStopBits.SelectedItem != null)
        plcStopBits = PLCComboBoxStopBits.SelectedItem.ToString();
}
```

---

## 🔧 修改现有的方法

### 1. 修改 `Form1_Load` 方法

```csharp
private void Form1_Load(object sender, EventArgs e)
{
    // 现有代码...
    RefreshComPorts();
    LoadSettings();

    // 添加：填充 PLC 串口参数
    FillPLCComboBoxes();
    LoadPLCComboBoxSelections();

    // 现有代码...
    portCheckTimer = new System.Windows.Forms.Timer();
    portCheckTimer.Interval = 2000;
    portCheckTimer.Tick += PortCheckTimer_Tick;
    portCheckTimer.Start();
}
```

### 2. 添加加载 PLC ComboBox 选择的方法

```csharp
/// <summary>
/// 加载 PLC ComboBox 的选择
/// </summary>
private void LoadPLCComboBoxSelections()
{
    // 填充 COM 口
    string[] ports = SerialPort.GetPortNames();
    Array.Sort(ports);
    PLCComboBoxPort.Items.Clear();
    PLCComboBoxPort.Items.AddRange(ports);

    // 填充其他参数
    SerialPortComboBoxFill fillHelper = new SerialPortComboBoxFill();
    fillHelper.FillBaudRateComboBox(PLCComboBoxBaudRate);
    fillHelper.FillParityComboBox(PLCComboBoxParity);
    fillHelper.FillDataBitsComboBox(PLCComboBoxDataBits);
    fillHelper.FillStopBitsComboBox(PLCComboBoxStopBits);

    // 选中保存的值
    if (!string.IsNullOrEmpty(plcComPort) && PLCComboBoxPort.Items.Contains(plcComPort))
        PLCComboBoxPort.SelectedItem = plcComPort;
    
    if (PLCComboBoxBaudRate.Items.Contains(plcBaudRate))
        PLCComboBoxBaudRate.SelectedItem = plcBaudRate;
    
    if (PLCComboBoxParity.Items.Contains(plcParity))
        PLCComboBoxParity.SelectedItem = plcParity;
    
    if (PLCComboBoxDataBits.Items.Contains(plcDataBits))
        PLCComboBoxDataBits.SelectedItem = plcDataBits;
    
    if (PLCComboBoxStopBits.Items.Contains(plcStopBits))
        PLCComboBoxStopBits.SelectedItem = plcStopBits;
}
```

### 3. 修改 `ProcessPLCData` 方法以更新界面

```csharp
private void ProcessPLCData(ushort startAddress, ushort[] data)
{
    try
    {
        // 更新界面显示
        txtPLCData.Text = $"地址{startAddress}: {string.Join(", ", data)}";

        // 根据起始地址和数据内容进行不同的处理
        if (startAddress == 500 && data.Length >= 3)
        {
            ushort frequency = data[0];
            ushort command = data[1];
            ushort accelTime = data[2];

            LogInfo($"PLC控制参数 - 频率: {frequency / 100.0:F2}Hz, 命令: {command}, 加速时间: {accelTime / 10.0:F1}秒");

            // 保存到数据库
            string remarks = $"PLC数据-频率:{frequency},命令:{command},加速:{accelTime}";
            dataManager.InsertData(
                qrCode: $"PLC_{DateTime.Now:yyyyMMddHHmmss}",
                productName: "PLC控制数据",
                remarks: remarks
            );
        }
    }
    catch (Exception ex)
    {
        LogError($"处理PLC数据失败: {ex.Message}");
    }
}
```

---

## ⚙️ 在 Settings 中添加配置项

打开 `Properties/Settings.settings`，添加以下配置项：

| 名称 | 类型 | 作用域 | 值 |
|------|------|--------|-----|
| PLCComPort | String | User | (空) |
| PLCBaudRate | String | User | 9600 |
| PLCParity | String | User | None |
| PLCDataBits | String | User | 8 |
| PLCStopBits | String | User | 1 |

---

## 🎯 使用流程

1. **启动程序**
   - 程序自动加载上次保存的 PLC 串口配置

2. **配置串口参数**
   - 选择 COM 口
   - 选择波特率（默认 9600）
   - 选择校验位（默认 None）
   - 选择数据位（默认 8）
   - 选择停止位（默认 1）

3. **打开串口**
   - 点击"打开串口"按钮
   - 从站开始监听 PLC 数据

4. **接收数据**
   - PLC 通过 Modbus RTU 协议写入数据
   - 从站自动接收并显示在界面上
   - 数据同时保存到数据库和日志

5. **关闭串口**
   - 点击"关闭串口"按钮
   - 从站停止监听

---

## 📊 数据流程图

```
PLC (主站)                          PC (从站)
    │                                  │
    │  MRGW K1 K500 K3 D1 K2          │
    │  (写入寄存器500-502)             │
    ├──────────────────────────────>  │
    │                                  │
    │                                  ├─> OnDataReceived 事件触发
    │                                  │
    │                                  ├─> 显示在 txtPLCData
    │                                  │
    │                                  ├─> 记录到日志
    │                                  │
    │                                  └─> 保存到数据库
```

---

## ✅ 功能特点

1. **自动保存配置** - 串口参数自动保存，下次打开时恢复
2. **实时显示** - 接收到的数据实时显示在界面上
3. **日志记录** - 所有操作记录到日志文件
4. **数据库存储** - PLC 数据自动保存到数据库
5. **错误处理** - 完善的错误处理和提示
6. **线程安全** - 使用 Invoke 确保 UI 更新安全

---

## 🎉 完成！

现在您的程序已经具备完整的 Modbus RTU 从站功能，可以接收 PLC 发送的数据了！

