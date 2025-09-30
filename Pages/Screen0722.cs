using AngleSharp.Dom;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen0722 : TheHealthLab4PC.Pages.WhiteScreen
    {
        Matching_Data matchingList = null;
        int OrderPrice = 0;
        public Screen0722()
        {
            InitializeComponent();
        }

        public Screen0722(MainForm caller) : base(caller)
        {
            InitializeComponent();

            this.Load += Screen0722_Load;
            MainCaller = caller;

            ScreenNo = 722;
            PrevScreenNo = 7151;

            btnNext.Click += BtnNext_Click;

            btn4.Click += Btn4_Click;
            btn5.Click += Btn5_Click;
        }

        private void Btn5_Click(object sender, EventArgs e)
        {
            if(matchingList.pills.Count == 4)
            {
                matchingList.pills.Add(matchingList.pills[0]);
            }
            RefreshSupplements();
        }

        private void Btn4_Click(object sender, EventArgs e)
        {
            if (matchingList.pills.Count > 4)
            {
                matchingList.pills.RemoveAt(4);
            }
            RefreshSupplements();
        }

        private void Screen0722_Load(object sender, EventArgs e)
        {
            
            matchingList = MainCaller.restAPI.GetMatchingList(MainCaller.userData.Id, MainCaller.KIOSKID);

            RefreshSupplements();
        }

        private void RefreshSupplements()
        {
            int chkCnt = 0;
            if (matchingList != null)
            {
                MainCaller.userData.Recomm_ids = matchingList.GetRecommendedPills();
                MainCaller.userData.Pi_ids = MainCaller.userData.Recomm_ids;

                if (matchingList.pills.Count == 4)
                {
                    // 4종 매칭
                    chkCnt = 4;

                    OrderPrice = 74700;

                    suppleItem1.Visible = true;
                    suppleItem2.Visible = true;
                    suppleItem3.Visible = false;

                    suppleItem1.Left = suppleItem4.Left;
                    suppleItem2.Left = suppleItem5.Left;

                    suppleItem4.Visible = true;
                    suppleItem5.Visible = true;

                    suppleItem1.SuppleName = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_name;
                    suppleItem2.SuppleName = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_name;
                    suppleItem4.SuppleName = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_name;
                    suppleItem5.SuppleName = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_name;

                    suppleItem1.EfficacyText = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_efficacy;
                    suppleItem2.EfficacyText = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_efficacy;
                    suppleItem4.EfficacyText = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_efficacy;
                    suppleItem5.EfficacyText = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_efficacy;


                    string fileName1 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[0] - 1].pi_img);
                    string fileName2 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[1] - 1].pi_img);
                    string fileName3 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[2] - 1].pi_img);
                    string fileName4 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[3] - 1].pi_img);

                    suppleItem1.SupplementImage = Image.FromFile(fileName1);
                    suppleItem2.SupplementImage = Image.FromFile(fileName2);
                    suppleItem4.SupplementImage = Image.FromFile(fileName3);
                    suppleItem5.SupplementImage = Image.FromFile(fileName4);

                    suppleItem1.CategoryName = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_category;
                    suppleItem2.CategoryName = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_category;
                    suppleItem4.CategoryName = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_category;
                    suppleItem5.CategoryName = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_category;

                }
                else if (matchingList.pills.Count == 5)
                {
                    // 5종 매칭
                    chkCnt = 5;

                    OrderPrice = 84700;

                    suppleItem1.Visible = true;
                    suppleItem2.Visible = true;
                    suppleItem3.Visible = true;

                    suppleItem1.Left = 623;
                    suppleItem2.Left = 874;

                    suppleItem4.Visible = true;
                    suppleItem5.Visible = true;

                    suppleItem1.SuppleName = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_name;
                    suppleItem2.SuppleName = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_name;
                    suppleItem3.SuppleName = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_name;
                    suppleItem4.SuppleName = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_name;
                    suppleItem5.SuppleName = MainCaller.SupplementList[matchingList.pills[4] - 1].pi_name;

                    suppleItem1.EfficacyText = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_efficacy;
                    suppleItem2.EfficacyText = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_efficacy;
                    suppleItem3.EfficacyText = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_efficacy;
                    suppleItem4.EfficacyText = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_efficacy;
                    suppleItem5.EfficacyText = MainCaller.SupplementList[matchingList.pills[4] - 1].pi_efficacy;


                    string fileName1 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[0] - 1].pi_img);
                    string fileName2 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[1] - 1].pi_img);
                    string fileName3 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[2] - 1].pi_img);
                    string fileName4 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[3] - 1].pi_img);
                    string fileName5 = Path.Combine(MainCaller.startupPath, "Supplement", MainCaller.SupplementList[matchingList.pills[4] - 1].pi_img);

                    suppleItem1.SupplementImage = Image.FromFile(fileName1);
                    suppleItem2.SupplementImage = Image.FromFile(fileName2);
                    suppleItem3.SupplementImage = Image.FromFile(fileName3);
                    suppleItem4.SupplementImage = Image.FromFile(fileName3);
                    suppleItem5.SupplementImage = Image.FromFile(fileName4);

                    suppleItem1.CategoryName = MainCaller.SupplementList[matchingList.pills[0] - 1].pi_category;
                    suppleItem2.CategoryName = MainCaller.SupplementList[matchingList.pills[1] - 1].pi_category;
                    suppleItem3.CategoryName = MainCaller.SupplementList[matchingList.pills[2] - 1].pi_category;
                    suppleItem4.CategoryName = MainCaller.SupplementList[matchingList.pills[3] - 1].pi_category;
                    suppleItem5.CategoryName = MainCaller.SupplementList[matchingList.pills[4] - 1].pi_category;


                }
                //txtComments.Text = string.Format("위케어747에서 아래 {0}개의 영양제를 매칭했습니다.", matchingList.pills.Count);

                /*
                foreach (int idx in matchingList.pills)
                {
                    if (itemList[(idx % 12) - 1].IsChecked != true)
                    {
                        itemList[(idx % 12) - 1].IsChecked = true;
                        chkCnt++;
                        MainPage.UserData.Recomm_ids += string.Format("{0},", idx);
                    }
                }
                */
            }
            else
            {
                chkCnt = 4;
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            //MainCaller.ChangeScreen(ScreenNo, 71);

            MessagePopup popup = new MessagePopup();
            DialogResult dr = popup.ShowDialog(this);

            if (dr == DialogResult.OK)
            {
                MainCaller.restAPI.SendPreOrder(MainCaller.userData.Id, MainCaller.KIOSKID, MainCaller.userData.Pi_ids, OrderPrice);
                MainCaller.InvokeChangeScreen(ScreenNo, 3);
            }
        }
    }
}
