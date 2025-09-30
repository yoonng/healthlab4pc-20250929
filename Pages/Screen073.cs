using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen073 : TheHealthLab4PC.Pages.WhiteScreen
    {
        System.Timers.Timer delayTimer = null;
        public Screen073()
        {
            InitializeComponent();
        }

        public Screen073(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 73;
            PrevScreenNo = -1;

            delayTimer = new System.Timers.Timer(3000);
            delayTimer.Elapsed += DelayTimer_Elapsed;
            delayTimer.Enabled = true;
        }

        private void DelayTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            delayTimer.Enabled = false;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => this.Close()));                
            }
            else
            {
                this.Close();
            }
        }
    }
}
