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
    public partial class WhiteScreen : Form
    {
        protected MainForm MainCaller = null;

        protected int ScreenNo = -1;

        protected int _prevScreenNo = -1;

        public int PrevScreenNo
        {
            get
            {
                return _prevScreenNo;
            }
            set
            {
                _prevScreenNo = value;

                if (_prevScreenNo > 0)
                {
                    btnPrev.Visible = true;
                }
                else
                {
                    btnPrev.Visible = false;
                }
            }
        }

        public bool LogoVisible
        {
            get
            {
                return picLogo.Visible;
            }
            set
            {
                picLogo.Visible = value;
            }
        }

        public WhiteScreen()
        {
            InitializeComponent();
        }

        public WhiteScreen(MainForm caller)
        {
            InitializeComponent();

            MainCaller = caller;

            this.FormClosed += Screen00_FormClosed;

            btnHome.Click += BtnHome_Click;
            btnPrev.Click += BtnPrev_Click;

            this.Left = MainCaller.Left;
            this.Top = MainCaller.Top;
            this.Width = MainCaller.Width;
            this.Height = MainCaller.Height;
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, _prevScreenNo);
        }

        private void Screen00_FormClosed(object sender, FormClosedEventArgs e)
        {
            MainCaller.OnClosedScreen(ScreenNo);
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
