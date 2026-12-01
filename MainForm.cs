using System.IO.Ports;


namespace TestProject
{

    public partial class MainForm : Form
    {
        static SerialPort sPort = new SerialPort();
        public MainForm()
        {
            InitializeComponent();
        }

        private void btn_serPort_GetPorts_Click(object sender, EventArgs e)
        {
            comboBox_serPort_ports.Items.Clear();

            string[] allPorts = SerialPort.GetPortNames();
            foreach (string port in allPorts)
            {
                comboBox_serPort_ports.Items.Add(port);
            }

            if (comboBox_serPort_ports.Items.Count > 0)
            {
                comboBox_serPort_ports.SelectedIndex = 0;
            }
        }

        private void btn_serPort_Open_Click(object sender, EventArgs e)
        {
            if (sPort.IsOpen)
            {
                sPort.Close();
                sPort.DataReceived -= Port_DataReceived;
                AppendMessageToTextbox("Serial port closed.");

            }
            // get the com port name 
            if (comboBox_serPort_ports.SelectedItem is not string portname || string.IsNullOrWhiteSpace(portname))
            {
                AppendMessageToTextbox("Select a COM port first.");
                return;
            }

            ConfigureSerialPort(portname);

            // open the serial port 
            try
            {
                sPort.Open();
                sPort.DataReceived += Port_DataReceived;
                AppendMessageToTextbox("COM Port opened ");
            }
            catch (Exception ex)
            {
                AppendMessageToTextbox("Error opening serial port: " + ex.Message);
            }
        }

        private void btn_serPort_Close_Click(object sender, EventArgs e)
        {
            CloseComPort();
        }
        void CloseComPort()
        {
            if (sPort.IsOpen)
            {
                sPort.Close();
                sPort.DataReceived -= Port_DataReceived;
                AppendMessageToTextbox("Serial port closed.");
            }
            else
            {
                AppendMessageToTextbox("Serial port is not open.");
            }
        }
        public void AppendMessageToTextbox(string message)
        {
            if (textBox_messages.InvokeRequired)
            {
                textBox_messages.Invoke(new Action<string>(AppendMessageToTextbox), message);
            }
            else
            {
                if (textBox_messages.Text.Length > 0)
                    textBox_messages.AppendText(Environment.NewLine + message);
                else
                    textBox_messages.AppendText(message);
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            textBox_messages.Clear();
        }

        private void btn_term_send_Click(object sender, EventArgs e)
        {
            if (sPort.IsOpen)
            {
                sPort.WriteLine(textBox_send.Text);
            }
            else
            {
                AppendMessageToTextbox("Serial port is not open.");
            }
        }
        void ConfigureSerialPort(string port_name)
        {

            sPort.PortName = port_name;
            // Set the baud rate (e.g., 9600, 115200, etc.)
            sPort.BaudRate = 115200;
            // Set parity (None, Odd, Even, Mark, Space)
            sPort.Parity = Parity.None;
            // Set the number of data bits (commonly 8)
            sPort.DataBits = 8;
            // Set the number of stop bits (One, Two)
            sPort.StopBits = StopBits.One;
            // (Optional) Set handshake (None, RequestToSend, XOnXOff)
            sPort.Handshake = Handshake.None;

            // (Optional) Set read/write timeouts
            sPort.ReadTimeout = 5000;
            sPort.WriteTimeout = 500;

            // Try these USB CDC specific settings
            sPort.DtrEnable = true;
            sPort.RtsEnable = true;
            sPort.NewLine = "\n";

        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            AppendMessageToTextbox(sPort.ReadExisting());

        }
    }
}
