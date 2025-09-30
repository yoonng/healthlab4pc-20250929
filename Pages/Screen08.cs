using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen08 : TheHealthLab4PC.Pages.DarkScreen
    {
        private MediaElement mediaElement;
        private ElementHost elementHost;
        private int currentVideoIndex = 0;
        private string[] videoFiles = {            
            "/THH_kiosk_2_Landscape.mp4"
        };

        public Screen08()
        {
            InitializeComponent();
        }

        public Screen08(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 8;
            PrevScreenNo = 44;

            btnViewResult.Click += BtnViewResult_Click;
        }

        private void BtnViewResult_Click(object sender, EventArgs e)
        {
            // 화면 이동            
            MainCaller.InvokeChangeScreen(ScreenNo, 81);
        }
                        

        private void Screen06_Load(object sender, EventArgs e)
        {
            
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
