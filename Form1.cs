using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IWshRuntimeLibrary;

namespace UpTime
{
    public partial class Form1 : Form
    {
        private DateTime startTime; // زمان شروع برنامه
        private Timer timer;
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;
        private string logFilePath = Path.Combine(Application.StartupPath, "app_log.txt");
        private string sessionId = Guid.NewGuid().ToString(); // شناسه یکتا برای هر اجرا
        public Form1()
        {
            try { 
            InitializeComponent();
            startTime = DateTime.Now; // ذخیره زمان شروع

            // تنظیم Timer
            timer = new Timer();
            timer.Interval = 1000; // 1000 میلی‌ثانیه = 1 ثانیه
            timer.Tick += Timer_Tick;
            timer.Start();


            // فرم بدون TitleBar
            this.FormBorderStyle = FormBorderStyle.None;

            DetectUncleanExit();
            // ذخیره زمان اجرا در فایل لاگ
            LogAppStart();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void LogAppStart()
        {
            try
            {
                string startupType = "Manual";
                string exePath = Application.ExecutablePath;
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);

                if (exePath.StartsWith(startupFolder, StringComparison.OrdinalIgnoreCase))
                    startupType = "startup";

                string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {sessionId} | Started ({startupType})";
                System.IO.File.AppendAllText(logFilePath, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
            try { 
            TimeSpan elapsed = DateTime.Now - startTime;
            label1.Text = string.Format("Uptime: {0}d_{1}:{2}:{3}",elapsed.Days, elapsed.Hours, elapsed.Minutes, elapsed.Seconds);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try { 
            EnsureStartupShortcut();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try { 
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try { 
            this.WindowState=FormWindowState.Normal;
            this.ShowInTaskbar = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            try { 
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            try { 
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_MouseUp(object sender, MouseEventArgs e)
        {
            try { 
            dragging = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DetectUncleanExit()
        {
            try { 
            if (!System.IO.File.Exists(logFilePath)) return;

            string lastLine = System.IO.File.ReadLines(logFilePath).LastOrDefault();
            if (lastLine != null && lastLine.Contains("Started") && !lastLine.Contains("Closed"))
            {
                string warn = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | WARNING | Previous session ended unexpectedly!";
                System.IO.File.AppendAllText(logFilePath, warn + Environment.NewLine);
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try { 
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // لغو بسته شدن فرم
                //MessageBox.Show("با Alt+F4 نمی‌توانید این برنامه را ببندید!");
            }
            string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {sessionId} | Closed Normally";
            System.IO.File.AppendAllText(logFilePath, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void opToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmShowLog().ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public static void EnsureStartupShortcut()
        {
            try
            {
                string startupPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string exePath = Application.ExecutablePath;
                string shortcutPath = Path.Combine(startupPath, "UpTime.lnk"); // نام شورتکات

                if (!System.IO.File.Exists(shortcutPath))
                {
                    CreateShortcut(shortcutPath, exePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در ایجاد شورتکات استارت‌آپ: " + ex.Message);
            }
        }

        private static void CreateShortcut(string shortcutPath, string targetPath)
        {
            try {
                WshShell shell = new WshShell();
                IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);
                shortcut.TargetPath = targetPath;
                shortcut.Arguments = "/startup"; // 👈 این خط باعث می‌شود برنامه بداند از Startup اجرا شده
                shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
                shortcut.Description = "Auto start for MyApp";
                shortcut.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
