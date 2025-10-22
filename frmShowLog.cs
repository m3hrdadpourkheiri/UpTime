using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UpTime
{
    public partial class frmShowLog : Form
    {
        private string logFilePath = Path.Combine(Application.StartupPath, "app_log.txt");
        public frmShowLog()
        {
            InitializeComponent();
        }

        private void frmShowLog_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(logFilePath))
                {
                    richTextBox1.Text = File.ReadAllText(logFilePath);
                }
                else
                {
                    richTextBox1.Text = "فایل لاگ پیدا نشد!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در خواندن لاگ: " + ex.Message);
            }
        }
    }
}
