using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen084 : TheHealthLab4PC.Pages.WhiteScreen
    {
        // 화면 클래스 멤버로 체크 상태 저장
        // 13개 체크박스 상태 저장
        private bool[] personalSurveyAnswers = new bool[13];

        // 13개 설문 항목 이름
        private readonly string[] personalSurveyNames = new string[]
        {
            "관절/뼈 건강",
            "심혈관건강(혈압, 당뇨, 콜레스테롤 등)",
            "소화기 건강",
            "피부/모발 건강",
            "여성 건강",
            "남성 건강",
            "뇌/인지건강",
            "스트레스/수면 개선",
            "면역력 증강",
            "간 건강",
            "눈 건강",
            "체중 관리",
            "관심항목 없음"
        };


        public Screen084()
        {
            InitializeComponent();
        }

        public Screen084(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;

            ScreenNo = 84;
            PrevScreenNo = 83;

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
            picCheck9.Click += PicCheck_Click;
            picCheck10.Click += PicCheck_Click;
            picCheck11.Click += PicCheck_Click;
            picCheck12.Click += PicCheck_Click;
            picCheck13.Click += PicCheck_Click;

        }

        private void PicCheck_Click(object sender, EventArgs e)
        {
            PictureBox item = sender as PictureBox;
            int idx = Convert.ToInt32(item.Tag);

            // 현재 상태 토글
            personalSurveyAnswers[idx - 1] = !personalSurveyAnswers[idx - 1];

            // UI 업데이트
            SelectProgram();

            //SelectProgram(idx);

            //// 먼저 모든 값 false로 초기화
            //for (int i = 0; i < personalSurveyAnswers.Length; i++)
            //{
            //    personalSurveyAnswers[i] = false;
            //}

            //// 선택된 인덱스만 true
            //personalSurveyAnswers[idx-1] = true;
        }

        private void SelectProgram()
        {
            // 배열 상태에 따라 체크박스 이미지 갱신
            picCheck1.Image = personalSurveyAnswers[0] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck2.Image = personalSurveyAnswers[1] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck3.Image = personalSurveyAnswers[2] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck4.Image = personalSurveyAnswers[3] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck5.Image = personalSurveyAnswers[4] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck6.Image = personalSurveyAnswers[5] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck7.Image = personalSurveyAnswers[6] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck8.Image = personalSurveyAnswers[7] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck9.Image = personalSurveyAnswers[8] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck10.Image = personalSurveyAnswers[9] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck11.Image = personalSurveyAnswers[10] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck12.Image = personalSurveyAnswers[11] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
            picCheck13.Image = personalSurveyAnswers[12] ? Properties.Resources.chk_Yes : Properties.Resources.chk_No;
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

            MainCaller.SaveSurveyResult("130", "관심있는 건강 분야 설문", fields);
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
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
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
                    break;

                case 9:
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;
                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    picCheck9.Image = Properties.Resources.chk_Yes;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
                    break;

                case 10:
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;
                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_Yes;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
                    break;

                case 11:
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;
                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_Yes;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_No;
                    break;

                case 12:
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;
                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_Yes;
                    picCheck13.Image = Properties.Resources.chk_No;
                    break;

                case 13:
                    picCheck1.Image = Properties.Resources.chk_No;
                    picCheck2.Image = Properties.Resources.chk_No;
                    picCheck3.Image = Properties.Resources.chk_No;
                    picCheck4.Image = Properties.Resources.chk_No;
                    picCheck5.Image = Properties.Resources.chk_No;
                    picCheck6.Image = Properties.Resources.chk_No;
                    picCheck7.Image = Properties.Resources.chk_No;
                    picCheck8.Image = Properties.Resources.chk_No;
                    picCheck9.Image = Properties.Resources.chk_No;
                    picCheck10.Image = Properties.Resources.chk_No;
                    picCheck11.Image = Properties.Resources.chk_No;
                    picCheck12.Image = Properties.Resources.chk_No;
                    picCheck13.Image = Properties.Resources.chk_Yes;
                    break;
            }

        }

        private void btnViewDetail_Click(object sender, EventArgs e)
        {
            //설문 저장
            SavePersonalSurvey();

            MainCaller.InvokeChangeScreen(ScreenNo, 51);

            //_ = MainCaller.quantum.Call_Measure(); // 결과저장 테스트
        }
    }
}
