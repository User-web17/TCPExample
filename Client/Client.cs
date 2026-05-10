using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class Client : Form
    {
        private TcpClient client;
        public Client()
        {
            InitializeComponent();
            client = new TcpClient();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                await client.ConnectAsync(new IPEndPoint(IPAddress.Loopback, 9999));
                MessageBox.Show("Connection Initialized.");
                btnConnect.Enabled = false;
                btnRequest.Enabled = true;
                btnDisconnect.Enabled = true;
                txtAnswer.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRequest_Click(object sender, EventArgs e)
        {
            try
            {
                string message = "Request a quote";
                byte[] data = Encoding.UTF8.GetBytes(message);
                await client.GetStream().WriteAsync(data, 0, data.Length);
                byte[] buf = new byte[4096];
                int received = await client.GetStream().ReadAsync(buf, 0, buf.Length);
                string answer = Encoding.UTF8.GetString(buf, 0, received);
                txtAnswer.Text = answer;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            Disconnect();
            btnConnect.Enabled = true;
            btnRequest.Enabled = false;
            btnDisconnect.Enabled = false;
            txtAnswer.Enabled = false;
            txtAnswer.Clear();
        }

        private void Client_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
        }

        private void Disconnect()
        {
            if (client != null)
            {
                client.Close();
                client = new TcpClient();
            }
        }
    }
}
