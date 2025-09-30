using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen07151 : TheHealthLab4PC.Pages.WhiteScreen
    {
        public Screen07151()
        {
            InitializeComponent();
        }

        public Screen07151(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            webView.NavigationCompleted += WebView_NavigationCompleted;
            //webView.Source = new Uri(String.Format("{0}//kiosk/kiosk_result_detail.php?page=1&kiosk_mode=1&id={1}", MainCaller.restAPI.hostURL, MainCaller.userData.Id));
            webView.Source = new Uri(String.Format("{0}//kiosk/kiosk_wresult_detail.php?page=1&kiosk_mode=1&id={1}", MainCaller.restAPI.hostURL, MainCaller.userData.Id));
            
            ScreenNo = 7151;
            PrevScreenNo = 710;

            btnRecommand.Click += BtnRecommand_Click;
        }

        private void BtnRecommand_Click(object sender, EventArgs e)
        {
            MainCaller.ChangeScreen(ScreenNo, 722);
        }

        private async void WebView_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            //스크롤바 없애기
            await webView.ExecuteScriptAsync("document.body.style.overflow='hidden';");
        }
    }
}
