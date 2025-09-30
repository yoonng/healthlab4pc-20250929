using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen041 : TheHealthLab4PC.Pages.DarkScreen
    {
        public Screen041()
        {
            InitializeComponent();
        }

        public Screen041(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 41;
            PrevScreenNo = -1;
                    
            btnNext.Click += BtnNext_Click;
            txtPhoneNo.TextChanged += TxtPhoneNo_TextChanged;

            if (MainCaller.restAPI.TestMode)
            {
                txtPhoneNo.Text = "01020146779";
                btnNext.Enabled = true;
            }
            else
            {
                btnNext.Enabled = false;
            }
        }

        private void TxtPhoneNo_TextChanged(object sender, EventArgs e)
        {
            bool bValid = true;
            if (string.IsNullOrEmpty(this.txtPhoneNo.Text))
                bValid = false;
            if (this.txtPhoneNo.Text.Length != 11)
                bValid = false;
            if (this.txtPhoneNo.Text.Length > 3)
            {
                if (this.txtPhoneNo.Text.Substring(0, 3) != "010")
                    bValid = false;
            }

            btnNext.Enabled = bValid;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            string phoneNo = txtPhoneNo.Text.Trim().Replace("-", "");
            MainCaller.userData.Id = phoneNo;
            CheckDataDetail result = MainCaller.restAPI.GetKIOSKResult(phoneNo);
            if (result != null)
            {
                //여기서 수신한 개인정보를 세팅한 후 몸무게/키 페이지로 간다.
                if (!string.IsNullOrEmpty(result.sex))
                {
                    //성별데이터가 null이 아니면
                    MainCaller.userData.Sex = result.sex;
                    MainCaller.userData.Birthday = result.birthday;
                    MainCaller.userData.Height = Convert.ToInt32(result.height);
                    MainCaller.userData.Weight = Convert.ToInt32(result.weight);
                    //키 몸무게 화면으로 이동
                    MainCaller.InvokeChangeScreen(ScreenNo, 44);
                }
                else
                {
                    //다음화면
                    MainCaller.InvokeChangeScreen(ScreenNo, 42);
                }
            }
            else
            {
                //다음화면
                MainCaller.InvokeChangeScreen(ScreenNo, 42);
            }            
        }
    }
}
