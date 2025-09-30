using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen072 : TheHealthLab4PC.Pages.WhiteScreen
    {
        System.Timers.Timer delayTimer = null;
        public Screen072()
        {
            InitializeComponent();
        }

        public Screen072(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 72;
            PrevScreenNo = 71;

            delayTimer = new System.Timers.Timer(3000);
            delayTimer.Elapsed += DelayTimer_Elapsed;
            delayTimer.Enabled = true;
        }

        private void DelayTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            delayTimer.Enabled = false;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => MainCaller.ChangeScreen(ScreenNo, 73)));                
            }
            else
            {
                MainCaller.ChangeScreen(ScreenNo, 73);
            }            
        }
    }
}
