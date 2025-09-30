using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen0723 : TheHealthLab4PC.Pages.WhiteScreen
    {
        public Screen0723()
        {
            InitializeComponent();
        }

        public Screen0723(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 723;
            PrevScreenNo = 722;

            vitaminItem1.Click += VitaminItem_Click;
            vitaminItem2.Click += VitaminItem_Click;
            vitaminItem3.Click += VitaminItem_Click;
            vitaminItem4.Click += VitaminItem_Click;

            picCheck1.Click += PicCheck_Click;
            picCheck2.Click += PicCheck_Click;
            picCheck3.Click += PicCheck_Click;
            picCheck4.Click += PicCheck_Click;
        }

        private void PicCheck_Click(object sender, EventArgs e)
        {
            PictureBox item = sender as PictureBox;
            int idx = Convert.ToInt32(item.Tag);

            SelectProgram(idx);
        }

        private void VitaminItem_Click(object sender, EventArgs e)
        {
            VitaminItem item = sender as VitaminItem;
            int idx = Convert.ToInt32(item.Tag);

            SelectProgram(idx);
        }

        private void SelectProgram(int idx)
        {
            switch (idx)
            {
                case 1:
                    vitaminItem1.Selected = true;
                    vitaminItem2.Selected = false;
                    vitaminItem3.Selected = false;
                    vitaminItem4.Selected = false;

                    picCheck1.Image = Properties.Resources.check_2;
                    picCheck2.Image = Properties.Resources.check_1;
                    picCheck3.Image = Properties.Resources.check_1;
                    picCheck4.Image = Properties.Resources.check_1;
                    break;
                case 2:
                    vitaminItem1.Selected = false;
                    vitaminItem2.Selected = true;
                    vitaminItem3.Selected = false;
                    vitaminItem4.Selected = false;

                    picCheck1.Image = Properties.Resources.check_1;
                    picCheck2.Image = Properties.Resources.check_2;
                    picCheck3.Image = Properties.Resources.check_1;
                    picCheck4.Image = Properties.Resources.check_1;
                    break;
                case 3:
                    vitaminItem1.Selected = false;
                    vitaminItem2.Selected = false;
                    vitaminItem3.Selected = true;
                    vitaminItem4.Selected = false;

                    picCheck1.Image = Properties.Resources.check_1;
                    picCheck2.Image = Properties.Resources.check_1;
                    picCheck3.Image = Properties.Resources.check_2;
                    picCheck4.Image = Properties.Resources.check_1;
                    break;
                case 4:
                    vitaminItem1.Selected = false;
                    vitaminItem2.Selected = false;
                    vitaminItem3.Selected = false;
                    vitaminItem4.Selected = true;

                    picCheck1.Image = Properties.Resources.check_1;
                    picCheck2.Image = Properties.Resources.check_1;
                    picCheck3.Image = Properties.Resources.check_1;
                    picCheck4.Image = Properties.Resources.check_2;
                    break;
            }
        }
    }
}
