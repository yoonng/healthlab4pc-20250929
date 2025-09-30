using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen051 : TheHealthLab4PC.Pages.DarkScreen
    {
        public Screen051()
        {
            InitializeComponent();
        }

        public Screen051(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            ScreenNo = 51;
            PrevScreenNo = 84;

            btnStart.Click += BtnStart_Click;

            if (MainCaller.restAPI.TestMode)
            {
                txtUserData.Text = MainCaller.userData.GetSummary();
                txtUserData.Visible = true;
            }
            else
            {
                txtUserData.Visible = false;
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, 52);
        }
    }
}
