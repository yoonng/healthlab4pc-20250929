using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen071 : TheHealthLab4PC.Pages.WhiteScreen
    {
        public Screen071()
        {
            InitializeComponent();
        }

        public Screen071(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            
            ScreenNo = 71;
            PrevScreenNo = 722;

            btnPay.Click += BtnPay_Click;
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            MainCaller.ChangeScreen(ScreenNo, 72);
        }
    }
}
