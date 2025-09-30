using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheHealthLab4PC.Pages;

namespace TheHealthLab4PC
{    
    public partial class Screen02 : Form
    {
        MainForm MainCaller = null;
        System.Timers.Timer loadTimer = null;
        public Screen02()
        {            
            InitializeComponent();
        }

        public Screen02(MainForm caller)
        {
            InitializeComponent();

            this.FormClosed += IntroForm_FormClosed;

            MainCaller = caller;

            this.Left = MainCaller.Left;
            this.Top = MainCaller.Top;
            this.Width = MainCaller.Width;
            this.Height = MainCaller.Height;

            loadTimer = new System.Timers.Timer(3000);
            loadTimer.Elapsed += LoadTimer_Elapsed;
            loadTimer.Enabled = true;
        }

        private void IntroForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            loadTimer.Enabled = false;
        }

        private void LoadTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            loadTimer.Enabled = false;

            MainCaller.InvokeChangeScreen(2, 3);
        }
    }
}
