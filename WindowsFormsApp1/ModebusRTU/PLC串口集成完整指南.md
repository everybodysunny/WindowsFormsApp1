# PLC 串口集成完整指南

## ✅ 已完成的后端代码

所有后端代码已经完成，包括：

1. ✅ Modbus RTU 从站初始化
2. ✅ 串口参数管理
3. ✅ 数据接收和处理
4. ✅ 自动刷新 COM 口列表
5. ✅ 事件处理方法
6. ✅ 日志记录和数据库保存

---

## 📋 需要添加的界面控件

### 控件清单（根据您提供的名称）

| 控件类型 | 控件名称 | 用途 | 属性设置 |
|---------|---------|------|---------|
| **GroupBox** | `groupBoxPLC` | PLC数据区域容器 | Text: "PLC数据" |
| **TextBox** | `txtPLCData` | 显示接收的数据 | Multiline: True, ReadOnly: True |
| **Button** | `btnPLCOpenPort` | 打开/关闭串口 | Text: "打开串口", BackColor: 蓝色 |
| **ComboBox** | `PLCComportCombox` | COM口选择 | DropDownStyle: DropDownList |
| **ComboBox** | `PLCBaudratecomboBox` | 波特率选择 | DropDownStyle: DropDownList |
| **ComboBox** | `PLCCheckdigitcombox` | 校验位选择 | DropDownStyle: DropDownList |
| **ComboBox** | `plcDatabitCombox` | 数据位选择 | DropDownStyle: DropDownList |
| **ComboBox** | `PlcStopBitcomboBox` | 停止位选择 | DropDownStyle: DropDownList |
| **Label** | `lblPLCPort` | COM口标签 | Text: "COM口:" |
| **Label** | `lblPLCBaudRate` | 波特率标签 | Text: "波特率:" |
| **Label** | `lblPLCParity` | 校验位标签 | Text: "校验位:" |
| **Label** | `lblPLCDataBits` | 数据位标签 | Text: "数据位:" |
| **Label** | `lblPLCStopBits` | 停止位标签 | Text: "停止位:" |

---

## 🎨 界面布局建议

```
┌─────────────────────────────────┐
│         PLC数据                  │
├─────────────────────────────────┤
│ ┌─────────────────────────────┐ │
│ │  [txtPLCData]               │ │
│ │  显示接收到的数据            │ │
│ └─────────────────────────────┘ │
│                                 │
│ ┌─────────────────────────────┐ │
│ │   [btnPLCOpenPort]          │ │
│ │      打开串口               │ │
│ └─────────────────────────────┘ │
│                                 │
│ COM口:    [PLCComportCombox]    │
│ 波特率:   [PLCBaudratecomboBox] │
│ 校验位:   [PLCCheckdigitcombox] │
│ 数据位:   [plcDatabitCombox]    │
│ 停止位:   [PlcStopBitcomboBox]  │
└─────────────────────────────────┘
```

---

## 🔧 在 Form1.Designer.cs 中添加控件声明

在 Form1.Designer.cs 文件的控件声明区域添加：

```csharp
// PLC 数据区域控件
private System.Windows.Forms.GroupBox groupBoxPLC;
private System.Windows.Forms.TextBox txtPLCData;
private System.Windows.Forms.Button btnPLCOpenPort;
private System.Windows.Forms.ComboBox PLCComportCombox;
private System.Windows.Forms.ComboBox PLCBaudratecomboBox;
private System.Windows.Forms.ComboBox PLCCheckdigitcombox;
private System.Windows.Forms.ComboBox plcDatabitCombox;
private System.Windows.Forms.ComboBox PlcStopBitcomboBox;
private System.Windows.Forms.Label lblPLCPort;
private System.Windows.Forms.Label lblPLCBaudRate;
private System.Windows.Forms.Label lblPLCParity;
private System.Windows.Forms.Label lblPLCDataBits;
private System.Windows.Forms.Label lblPLCStopBits;
```

---

## 🎯 在 InitializeComponent() 中添加控件初始化

在 `InitializeComponent()` 方法中添加以下代码：

```csharp
private void InitializeComponent()
{
    // ... 现有代码 ...

    // 初始化 PLC 控件
    this.groupBoxPLC = new System.Windows.Forms.GroupBox();
    this.txtPLCData = new System.Windows.Forms.TextBox();
    this.btnPLCOpenPort = new System.Windows.Forms.Button();
    this.PLCComportCombox = new System.Windows.Forms.ComboBox();
    this.PLCBaudratecomboBox = new System.Windows.Forms.ComboBox();
    this.PLCCheckdigitcombox = new System.Windows.Forms.ComboBox();
    this.plcDatabitCombox = new System.Windows.Forms.ComboBox();
    this.PlcStopBitcomboBox = new System.Windows.Forms.ComboBox();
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
    this.groupBoxPLC.Controls.Add(this.PLCComportCombox);
    this.groupBoxPLC.Controls.Add(this.PLCBaudratecomboBox);
    this.groupBoxPLC.Controls.Add(this.PLCCheckdigitcombox);
    this.groupBoxPLC.Controls.Add(this.plcDatabitCombox);
    this.groupBoxPLC.Controls.Add(this.PlcStopBitcomboBox);
    this.groupBoxPLC.Controls.Add(this.lblPLCPort);
    this.groupBoxPLC.Controls.Add(this.lblPLCBaudRate);
    this.groupBoxPLC.Controls.Add(this.lblPLCParity);
    this.groupBoxPLC.Controls.Add(this.lblPLCDataBits);
    this.groupBoxPLC.Controls.Add(this.lblPLCStopBits);
    this.groupBoxPLC.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.groupBoxPLC.Location = new System.Drawing.Point(20, 400);  // 根据您的界面调整位置
    this.groupBoxPLC.Name = "groupBoxPLC";
    this.groupBoxPLC.Size = new System.Drawing.Size(250, 380);
    this.groupBoxPLC.TabIndex = 0;
    this.groupBoxPLC.TabStop = false;
    this.groupBoxPLC.Text = "PLC数据";

    // 
    // txtPLCData
    // 
    this.txtPLCData.Font = new System.Drawing.Font("微软雅黑", 10F);
    this.txtPLCData.Location = new System.Drawing.Point(20, 30);
    this.txtPLCData.Multiline = true;
    this.txtPLCData.Name = "txtPLCData";
    this.txtPLCData.ReadOnly = true;
    this.txtPLCData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
    this.txtPLCData.Size = new System.Drawing.Size(210, 70);
    this.txtPLCData.TabIndex = 0;
    this.txtPLCData.Text = "等待PLC数据...";

    // 
    // btnPLCOpenPort
    // 
    this.btnPLCOpenPort.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
    this.btnPLCOpenPort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
    this.btnPLCOpenPort.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
    this.btnPLCOpenPort.ForeColor = System.Drawing.Color.White;
    this.btnPLCOpenPort.Location = new System.Drawing.Point(20, 110);
    this.btnPLCOpenPort.Name = "btnPLCOpenPort";
    this.btnPLCOpenPort.Size = new System.Drawing.Size(210, 40);
    this.btnPLCOpenPort.TabIndex = 1;
    this.btnPLCOpenPort.Text = "打开串口";
    this.btnPLCOpenPort.UseVisualStyleBackColor = false;
    this.btnPLCOpenPort.Click += new System.EventHandler(this.btnPLCOpenPort_Click);

    // 
    // PLCComportCombox
    // 
    this.PLCComportCombox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCComportCombox.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.PLCComportCombox.FormattingEnabled = true;
    this.PLCComportCombox.Location = new System.Drawing.Point(90, 165);
    this.PLCComportCombox.Name = "PLCComportCombox";
    this.PLCComportCombox.Size = new System.Drawing.Size(140, 25);
    this.PLCComportCombox.TabIndex = 2;
    this.PLCComportCombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCBaudratecomboBox
    // 
    this.PLCBaudratecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCBaudratecomboBox.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.PLCBaudratecomboBox.FormattingEnabled = true;
    this.PLCBaudratecomboBox.Location = new System.Drawing.Point(90, 205);
    this.PLCBaudratecomboBox.Name = "PLCBaudratecomboBox";
    this.PLCBaudratecomboBox.Size = new System.Drawing.Size(140, 25);
    this.PLCBaudratecomboBox.TabIndex = 3;
    this.PLCBaudratecomboBox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PLCCheckdigitcombox
    // 
    this.PLCCheckdigitcombox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PLCCheckdigitcombox.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.PLCCheckdigitcombox.FormattingEnabled = true;
    this.PLCCheckdigitcombox.Location = new System.Drawing.Point(90, 245);
    this.PLCCheckdigitcombox.Name = "PLCCheckdigitcombox";
    this.PLCCheckdigitcombox.Size = new System.Drawing.Size(140, 25);
    this.PLCCheckdigitcombox.TabIndex = 4;
    this.PLCCheckdigitcombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // plcDatabitCombox
    // 
    this.plcDatabitCombox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.plcDatabitCombox.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.plcDatabitCombox.FormattingEnabled = true;
    this.plcDatabitCombox.Location = new System.Drawing.Point(90, 285);
    this.plcDatabitCombox.Name = "plcDatabitCombox";
    this.plcDatabitCombox.Size = new System.Drawing.Size(140, 25);
    this.plcDatabitCombox.TabIndex = 5;
    this.plcDatabitCombox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // PlcStopBitcomboBox
    // 
    this.PlcStopBitcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
    this.PlcStopBitcomboBox.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.PlcStopBitcomboBox.FormattingEnabled = true;
    this.PlcStopBitcomboBox.Location = new System.Drawing.Point(90, 325);
    this.PlcStopBitcomboBox.Name = "PlcStopBitcomboBox";
    this.PlcStopBitcomboBox.Size = new System.Drawing.Size(140, 25);
    this.PlcStopBitcomboBox.TabIndex = 6;
    this.PlcStopBitcomboBox.SelectedIndexChanged += new System.EventHandler(this.PLCComboBox_SelectedIndexChanged);

    // 
    // lblPLCPort
    // 
    this.lblPLCPort.AutoSize = true;
    this.lblPLCPort.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.lblPLCPort.Location = new System.Drawing.Point(20, 168);
    this.lblPLCPort.Name = "lblPLCPort";
    this.lblPLCPort.Size = new System.Drawing.Size(60, 20);
    this.lblPLCPort.TabIndex = 7;
    this.lblPLCPort.Text = "COM口:";

    // 
    // lblPLCBaudRate
    // 
    this.lblPLCBaudRate.AutoSize = true;
    this.lblPLCBaudRate.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.lblPLCBaudRate.Location = new System.Drawing.Point(20, 208);
    this.lblPLCBaudRate.Name = "lblPLCBaudRate";
    this.lblPLCBaudRate.Size = new System.Drawing.Size(60, 20);
    this.lblPLCBaudRate.TabIndex = 8;
    this.lblPLCBaudRate.Text = "波特率:";

    // 
    // lblPLCParity
    // 
    this.lblPLCParity.AutoSize = true;
    this.lblPLCParity.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.lblPLCParity.Location = new System.Drawing.Point(20, 248);
    this.lblPLCParity.Name = "lblPLCParity";
    this.lblPLCParity.Size = new System.Drawing.Size(60, 20);
    this.lblPLCParity.TabIndex = 9;
    this.lblPLCParity.Text = "校验位:";

    // 
    // lblPLCDataBits
    // 
    this.lblPLCDataBits.AutoSize = true;
    this.lblPLCDataBits.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.lblPLCDataBits.Location = new System.Drawing.Point(20, 288);
    this.lblPLCDataBits.Name = "lblPLCDataBits";
    this.lblPLCDataBits.Size = new System.Drawing.Size(60, 20);
    this.lblPLCDataBits.TabIndex = 10;
    this.lblPLCDataBits.Text = "数据位:";

    // 
    // lblPLCStopBits
    // 
    this.lblPLCStopBits.AutoSize = true;
    this.lblPLCStopBits.Font = new System.Drawing.Font("微软雅黑", 9F);
    this.lblPLCStopBits.Location = new System.Drawing.Point(20, 328);
    this.lblPLCStopBits.Name = "lblPLCStopBits";
    this.lblPLCStopBits.Size = new System.Drawing.Size(60, 20);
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

## ✅ 后端代码已完成的功能

以下代码已经在 Form1.cs 中完成，**无需再添加**：

### 1. 事件处理方法 ✅

```csharp
// PLC 打开串口按钮点击事件
private void btnPLCOpenPort_Click(object sender, EventArgs e)
{
    // 已完成：打开/关闭串口的逻辑
}

// PLC ComboBox 选择变化事件
private void PLCComboBox_SelectedIndexChanged(object sender, EventArgs e)
{
    // 已完成：保存选择的参数
}

// 刷新 PLC COM 端口列表
private void RefreshPLCComPorts()
{
    // 已完成：自动刷新串口列表
}
```

### 2. Modbus 从站功能 ✅

```csharp
// 初始化 Modbus RTU 从站
private void InitializeModbusSlave()
{
    // 已完成：初始化从站
}

// 启动 Modbus RTU 从站
private void StartModbusSlave()
{
    // 已完成：启动从站监听
}

// 停止 Modbus RTU 从站
private void StopModbusSlave()
{
    // 已完成：停止从站
}

// 从站接收到数据事件
private void ModbusSlave_OnDataReceived(object sender, ModbusDataReceivedEventArgs e)
{
    // 已完成：接收数据并更新界面
}

// 处理接收到的 PLC 数据
private void ProcessPLCData(ushort startAddress, ushort[] data)
{
    // 已完成：处理数据并保存到数据库
}
```

### 3. 串口参数加载 ✅

```csharp
// 填充 PLC 串口参数到 ComboBox
private void LoadPLCComboBoxSelections()
{
    // 已完成：自动填充所有串口参数
    // 使用您提供的控件名称：
    // - PLCComportCombox
    // - PLCBaudratecomboBox
    // - PLCCheckdigitcombox
    // - plcDatabitCombox
    // - PlcStopBitcomboBox
}
```

### 4. 自动刷新 COM 口 ✅

```csharp
// 刷新COM端口列表
private void RefreshComPorts()
{
    // 已完成：同时刷新二维码扫描枪和PLC的COM口列表
    // 当插拔USB串口时自动更新
}
```

---

## 🚀 使用流程

### 步骤 1：添加界面控件

1. 打开 **Form1.cs**（设计视图）
2. 按照上面的代码在 `Form1.Designer.cs` 中添加控件声明和初始化
3. 或者直接从工具箱拖拽控件到窗体上，并设置对应的名称和属性

### 步骤 2：运行程序

1. 编译并运行程序
2. 程序会自动加载可用的 COM 口到 `PLCComportCombox`
3. 自动填充波特率、校验位、数据位、停止位的选项

### 步骤 3：配置串口参数

1. **COM口**：从 `PLCComportCombox` 选择连接 PLC 的串口
2. **波特率**：从 `PLCBaudratecomboBox` 选择（默认 9600）
3. **校验位**：从 `PLCCheckdigitcombox` 选择（默认 None）
4. **数据位**：从 `plcDatabitCombox` 选择（默认 8）
5. **停止位**：从 `PlcStopBitcomboBox` 选择（默认 1）

### 步骤 4：打开串口

1. 点击 **"打开串口"** 按钮
2. 按钮变为红色，文字变为 **"关闭串口"**
3. 日志显示：`✓ Modbus RTU 从站已启动`

### 步骤 5：等待 PLC 数据

1. PLC 通过 Modbus RTU 协议写入数据
2. 程序自动接收并显示在 `txtPLCData` 文本框
3. 日志记录详细信息
4. 数据自动保存到数据库

---

## 📊 PLC 端配置示例（三菱 PLC）

```plc
' 写入3个寄存器到从站地址1，起始地址500
MRGW K1 K500 K3 D1 K2

参数说明：
- K1: 从站地址（PC端默认为1）
- K500: 起始寄存器地址
- K3: 写入3个寄存器
- D1: PLC数据源（D1, D2, D3）
- K2: 重试次数
```

---

## 🎯 数据流程

```
PLC (主站)
   │
   │ MRGW K1 K500 K3 D1 K2
   │ (写入寄存器500-502)
   ↓
PC (从站 - 您的程序)
   │
   ├─> ModbusRtuSlave 接收数据
   │
   ├─> OnDataReceived 事件触发
   │
   ├─> 显示在 txtPLCData
   │   "地址500: 1000, 2000, 3000"
   │
   ├─> 记录到日志
   │   "✓ 收到PLC数据: 功能码=16, 地址=500, 数量=3"
   │
   └─> 保存到数据库
       二维码: PLC_20260124153045
       产品名称: PLC控制数据
       备注: PLC数据-频率:1000,命令:2000,加速:3000
```

---

## 🔍 功能特性

### 1. 自动刷新 COM 口 ✅

- 当插入或拔出 USB 串口时，`PLCComportCombox` 会自动更新
- 保持当前选择（如果串口仍然存在）

### 2. 参数自动填充 ✅

- 波特率：1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200
- 校验位：None, Odd, Even, Mark, Space
- 数据位：5, 6, 7, 8
- 停止位：1, 1.5, 2

### 3. 实时数据显示 ✅

- 接收到的数据实时显示在 `txtPLCData`
- 格式：`地址500: 1000, 2000, 3000`

### 4. 日志记录 ✅

- 所有操作记录到 `richTextBoxLog`
- 保存到 CSV 日志文件

### 5. 数据库存储 ✅

- 自动保存到 SQLite 数据库
- 可在"数据管理"页面查看

---

## ⚙️ 高级配置（可选）

### 修改从站地址

在 `StartModbusSlave()` 方法中修改：

```csharp
modbusRtuSlave = new ModbusRtuSlave()
{
    // ... 其他参数 ...
    SlaveId = 1  // 修改为您需要的从站地址（1-247）
};
```

### 自定义数据处理

在 `ProcessPLCData()` 方法中添加您的业务逻辑：

```csharp
private void ProcessPLCData(ushort startAddress, ushort[] data)
{
    // 根据起始地址处理不同的数据
    if (startAddress == 500 && data.Length >= 3)
    {
        // 处理寄存器 500-502
        ushort frequency = data[0];
        ushort command = data[1];
        ushort accelTime = data[2];
        
        // 您的业务逻辑...
    }
    else if (startAddress == 600 && data.Length >= 2)
    {
        // 处理寄存器 600-601
        // 您的业务逻辑...
    }
}
```

---

## 🎉 完成！

现在您只需要：

1. ✅ 在 `Form1.Designer.cs` 中添加控件初始化代码（复制粘贴即可）
2. ✅ 运行程序
3. ✅ 选择串口参数
4. ✅ 点击"打开串口"
5. ✅ 等待 PLC 发送数据

所有后端逻辑已经完成，祝您使用愉快！🎊

