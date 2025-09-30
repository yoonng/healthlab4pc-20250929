namespace TheHealthLab4PC.Pages
{
    partial class Screen0710
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnViewDetail = new System.Windows.Forms.PictureBox();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.btnViewDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnViewDetail
            // 
            this.btnViewDetail.Image = global::TheHealthLab4PC.Properties.Resources.btn_result_2_nor;
            this.btnViewDetail.Location = new System.Drawing.Point(734, 884);
            this.btnViewDetail.Name = "btnViewDetail";
            this.btnViewDetail.Size = new System.Drawing.Size(453, 83);
            this.btnViewDetail.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnViewDetail.TabIndex = 23;
            this.btnViewDetail.TabStop = false;
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Location = new System.Drawing.Point(25, 155);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(1875, 690);
            this.webView.TabIndex = 24;
            this.webView.ZoomFactor = 1D;
            // 
            // Screen071
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.webView);
            this.Controls.Add(this.btnViewDetail);
            this.Name = "Screen071";
            this.Controls.SetChildIndex(this.btnViewDetail, 0);
            this.Controls.SetChildIndex(this.webView, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnViewDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox btnViewDetail;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
