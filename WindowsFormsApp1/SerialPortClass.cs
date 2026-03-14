using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class SerialPortClass
    {
        private SerialPort serialPort;

        public SerialPortClass()
        {
            serialPort = new SerialPort();
        }

        public void OpenPort(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
        {
            try
            {
                serialPort.PortName = portName;
                serialPort.BaudRate = baudRate;
                serialPort.Parity = parity;
                serialPort.DataBits = dataBits;
                serialPort.StopBits = stopBits;
                serialPort.Open();
            }
            catch (Exception ex)
            {
                // 处理异常
                Console.WriteLine("打开串口出错: " + ex.Message);
            }
        }

        public void ClosePort()
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

    }
}
