using System;
using System.Windows.Forms;

namespace AutoPopup
{
    public partial class Form1 : Form
    {
        string[] args;
        string intime;
        int second = 15;
        int tick = 0;
        public Form1(string[] args)
        {
            InitializeComponent();
            this.args = args;
            intime = DateTime.Now.ToString("HH:mm:ss");
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
            lblMsg.Text = $"Test Program(Ver {Application.ProductVersion})";
            // args[0] = "10,Hello World!";
            if (args.Length > 0)
            {
                string[] strings = args[0].Split(','); 
                string arg = "";
                second = string.IsNullOrEmpty(strings[0]) ? 15 : Convert.ToInt32(strings[0]);
                if (strings.Length > 1)
                    arg = lblMsg.Text = strings[1];
                if (args.Length > 1)
                {                    
                    for (int i = 1; i < args.Length; i++) { arg += $"{args[i]}"; }
                    lblMsg.Text = arg;
                }
            }
            Text = $"{Application.ProductName}(Ver {Application.ProductVersion})";
            tick = 0;
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            tick++;
            if (tick > second * 2)
            {
                timer.Stop();
                this.Close();
            }
            else
            {
                Text = $"알림 시간 : {intime}, 남은시간 : {second - (tick / 2)}초";
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            timer.Stop();
            this.Close();
        }
    }
}
