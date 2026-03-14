using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class SerialPortComboBoxFill
    {
        // 填充 COM 口
        public void FillCOMPortComboBox(ComboBox comboBoxPort )
        {
            string[] ports = SerialPort.GetPortNames();
            comboBoxPort.Items.Clear();
            comboBoxPort.Items.AddRange(ports);
           
        }

        // 填充波特率
        public void FillBaudRateComboBox(ComboBox comboBoxBaudRate)
        {
            int[] baudRates = { 9600, 19200, 38400, 57600, 115200 };
            comboBoxBaudRate.Items.Clear();
            comboBoxBaudRate.Items.AddRange(baudRates.Select(i => i.ToString()).ToArray());
        }

        // 填充校验位
        public void FillParityComboBox(ComboBox comboBoxParity)
        {
            comboBoxParity.Items.Clear();
            comboBoxParity.Items.Add("None");
            comboBoxParity.Items.Add("Odd");
            comboBoxParity.Items.Add("Even");
            comboBoxParity.Items.Add("Mark");
            comboBoxParity.Items.Add("Space");
        }

        // 填充数据位
        public void FillDataBitsComboBox(ComboBox comboBoxDataBits)
        {
            int[] dataBitsOptions = { 5, 6, 7, 8 };
            comboBoxDataBits.Items.Clear();
            comboBoxDataBits.Items.AddRange(dataBitsOptions.Select(i => i.ToString()).ToArray());
        }

        // 填充停止位
        public void FillStopBitsComboBox(ComboBox comboBoxStopBits)
        {
            comboBoxStopBits.Items.Clear();
            comboBoxStopBits.Items.Add("1");
            comboBoxStopBits.Items.Add("1.5");
            comboBoxStopBits.Items.Add("2");
        }

    }
}
