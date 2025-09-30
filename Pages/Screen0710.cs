using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen0710 : TheHealthLab4PC.Pages.WhiteScreen
    {
        public Screen0710()
        {
            InitializeComponent();
        }

        public Screen0710(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            webView.NavigationCompleted += WebView_NavigationCompleted;
            //webView.Source = new Uri(String.Format("{0}/kiosk/kiosk_result.php?kiosk_mode=1&id={1}", MainCaller.restAPI.hostURL, MainCaller.userData.Id));
            webView.Source = new Uri(String.Format("{0}/kiosk/kiosk_wresult.php?kiosk_mode=1&id={1}", MainCaller.restAPI.hostURL, MainCaller.userData.Id));

            

            ScreenNo = 710;
            PrevScreenNo = -1;

            btnViewDetail.Click += BtnViewDetail_Click;
        }

        private void BtnViewDetail_Click(object sender, EventArgs e)
        {
            MainCaller.InvokeChangeScreen(ScreenNo, 7151);
        }

        private async void WebView_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            //스크롤바 없애기
            await webView.ExecuteScriptAsync("document.body.style.overflow='hidden';");
        }
    }
}
