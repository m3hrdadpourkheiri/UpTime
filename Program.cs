using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UpTime
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "MyUniqueAppMutexName", out createdNew))
            {
                if (!createdNew)
                {
                    // اگر برنامه در حال اجرا باشد، پیام می‌دهد و اجرا نمی‌شود
                    //MessageBox.Show("نرم‌افزار در حال اجرا است.", "اطلاع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());

            }
        }
    }
}
