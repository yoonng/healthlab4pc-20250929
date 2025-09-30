using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen043 : TheHealthLab4PC.Pages.DarkScreen
    {
        public Screen043()
        {
            InitializeComponent();
        }

        public Screen043(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            ScreenNo = 43;
            PrevScreenNo = 42;

            btnNext.Click += BtnNext_Click;

            if (string.IsNullOrEmpty(MainCaller.userData.Birthday))
            {
                this.txtYear.Text = null;
                this.txtMonth.Text = null;
                this.txtDay.Text = null;
            }
            else
            {
                var birthdayParts = MainCaller.userData.Birthday.Split('-');
                if (birthdayParts.Length == 3)
                {
                    this.txtYear.Text = birthdayParts[0];
                    this.txtMonth.Text = birthdayParts[1];
                    this.txtDay.Text = birthdayParts[2];
                }
                else
                {
                    MainCaller.userData.Birthday = "";
                    this.txtYear.Text = null;
                    this.txtMonth.Text = null;
                    this.txtDay.Text = null;
                }
            }

        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, 44);
        }
    }
}
