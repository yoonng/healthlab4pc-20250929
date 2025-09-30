using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen042 : TheHealthLab4PC.Pages.DarkScreen
    {
        public Screen042()
        {
            InitializeComponent();
        }

        public Screen042(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            ScreenNo = 42;
            PrevScreenNo = 41;

            btnNext.Click += BtnNext_Click;
            btnMale.Click += BtnMale_Click;
            btnFemale.Click += BtnFemale_Click;
        }

        private void BtnFemale_Click(object sender, EventArgs e)
        {
            MainCaller.userData.Sex = "2"; //여자
            MainCaller.InvokeChangeScreen(ScreenNo, 43);
        }

        private void BtnMale_Click(object sender, EventArgs e)
        {
            MainCaller.userData.Sex = "1"; //남자
            MainCaller.InvokeChangeScreen(ScreenNo, 43);
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, 43);
        }

    }
}
