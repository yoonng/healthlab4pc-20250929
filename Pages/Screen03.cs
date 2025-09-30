using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen03 : DarkScreen
    {
        System.Timers.Timer autoCloseTimer = null;
        public Screen03()
        {
            InitializeComponent();

        }

        public Screen03(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            this.FormClosed += Screen03_FormClosed;

            ScreenNo = 3;
            PrevScreenNo = -1;

            btnStart.Click += BtnStart_Click;

            btnTestPopup.Click += BtnTestPopup_Click;

            autoCloseTimer = new System.Timers.Timer();
            autoCloseTimer.Interval = 15 * 1000; // 15초
            autoCloseTimer.Elapsed += AutoCloseTimer_Elapsed;
            autoCloseTimer.Enabled = true;

            MainCaller.userData.Clear();

        }

        private void Screen03_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(autoCloseTimer != null)
                autoCloseTimer.Enabled = false;
        }

        private void AutoCloseTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, 1);
        }

        private void BtnTestPopup_Click(object sender, EventArgs e)
        {
            MessagePopup popup = new MessagePopup();
            popup.ShowDialog(this);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            autoCloseTimer.Enabled = false;
            MainCaller.InvokeChangeScreen(ScreenNo, 41);
        }

        
    }
}
