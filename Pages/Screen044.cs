using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen044 : TheHealthLab4PC.Pages.DarkScreen
    {
        public Screen044()
        {
            InitializeComponent();
        }

        public Screen044(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            ScreenNo = 44;
            PrevScreenNo = 43;

            btnNext.Click += BtnNext_Click;

            if (MainCaller.userData.Height != null)
            {
                txtHeight.Text = MainCaller.userData.Height.ToString();
            }
            if (MainCaller.userData.Weight != null)
            {
                txtWeight.Text = MainCaller.userData.Weight.ToString();
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            try { 
            MainCaller.restAPI.RegUser(MainCaller.userData.Id, MainCaller.userData.Birthday,
                MainCaller.userData.Height, MainCaller.userData.Weight, MainCaller.userData.Sex);
            }
            catch(Exception ex)
            {
                //MessageBox.Show("사용자 등록에 실패했습니다.\r\n관리자에게 문의하세요.\r\n" + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //return;
            }
            MainCaller.InvokeChangeScreen(ScreenNo, 8); // 설문으로 이동
        }
    }
}
