using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen082 : TheHealthLab4PC.Pages.WhiteScreen
    {
        // 화면 클래스 멤버로 체크 상태 저장
        // 8개 체크박스 상태 저장
        private bool[] personalSurveyAnswers = new bool[8];

        // 8개 설문 항목 이름 (JSON 순서에 맞춤)
        private readonly string[] personalSurveyNames = new string[]
        {
            "혈액응고억제제",
            "고지혈증 약",
            "고혈압약",
            "당뇨약",
            "항정신성의약품",
            "소염진통제",
            "면역억제제",
            "복용중인 의약품 없음"
        };


        public Screen082()
        {
            InitializeComponent();
        }

        public Screen082(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 82;
            PrevScreenNo = 81;

            // 1번 항목으로 선택
            personalSurveyAnswers[0] = true;
            SelectProgram(0);

            picCheck1.Click += PicCheck_Click;
            picCheck2.Click += PicCheck_Click;
            picCheck3.Click += PicCheck_Click;
            picCheck4.Click += PicCheck_Click;

            picCheck5.Click += PicCheck_Click;
            picCheck6.Click += PicCheck_Click;
            picCheck7.Click += PicCheck_Click;
            picCheck8.Click += PicCheck_Click;
        }

        private void PicCheck_Click(object sender, EventArgs e)
        {
            PictureBox item = sender as PictureBox;
            int idx = Convert.ToInt32(item.Tag);

            SelectProgram(idx);

            // 먼저 모든 값 false로 초기화
            for (int i = 0; i < personalSurveyAnswers.Length; i++)
            {
                personalSurveyAnswers[i] = false;
            }

            // 선택된 인덱스만 true
            personalSurveyAnswers[idx-1] = true;
        }
                

        // 설문 데이터 저장
        private void SavePersonalSurvey()
        {
            var fields = new List<DocField>();
            for (int i = 0; i < personalSurveyAnswers.Length; i++)
            {
                fields.Add(new DocField(
                    personalSurveyNames[i],
                    "2",                           // type = 2 (선택형)
                    personalSurveyAnswers[i] ? 1 : 0, // 선택되면 1, 아니면 0
                    null,
                    null
                ));
            }

            MainCaller.SaveSurveyResult("110", "복용중인 처방 의약품 설문", fields);
        }




        private void SelectProgram(int idx)
        {
            switch (idx)
            {
                case 1:
                    
                    picCheck1.Image = Properties.Resources.chk_Yes;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;
                case 2:
                    
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_Yes;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;
                case 3:
                    
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_Yes;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;
                case 4:
                    
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_Yes;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;

                case 5:

                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_Yes;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;

                case 6:

                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_Yes;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;

                case 7:

                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_Yes;
                    picCheck8.Image = Properties.Resources.chk_No;
                    break;
                case 8:

                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;

                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_Yes;
                    break;
            }
        }

        private void btnViewDetail_Click(object sender, EventArgs e)
        {
            //설문 저장
            SavePersonalSurvey();

            MainCaller.InvokeChangeScreen(ScreenNo, 83);

            //_ = MainCaller.quantum.Call_Measure(); // 결과저장 테스트
        }
    }
}
