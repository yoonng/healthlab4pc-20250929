namespace TheHealthLab4PC.Pages
{
    partial class Screen042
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
            this.btnNext = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnMale = new System.Windows.Forms.PictureBox();
            this.btnFemale = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFemale)).BeginInit();
            this.SuspendLayout();
            // 
            // btnNext
            // 
            this.btnNext.Image = global::TheHealthLab4PC.Properties.Resources.btn_next_nor;
            this.btnNext.Location = new System.Drawing.Point(788, 840);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(345, 83);
            this.btnNext.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnNext.TabIndex = 13;
            this.btnNext.TabStop = false;
            this.btnNext.Visible = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::TheHealthLab4PC.Properties.Resources.img_4;
            this.pictureBox3.Location = new System.Drawing.Point(859, 301);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(203, 203);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 66F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(21, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1879, 88);
            this.label1.TabIndex = 11;
            this.label1.Text = "성별을 선택해주세요";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMale
            // 
            this.btnMale.Image = global::TheHealthLab4PC.Properties.Resources.btn_male_nor;
            this.btnMale.Location = new System.Drawing.Point(727, 547);
            this.btnMale.Name = "btnMale";
            this.btnMale.Size = new System.Drawing.Size(233, 256);
            this.btnMale.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnMale.TabIndex = 15;
            this.btnMale.TabStop = false;
            // 
            // btnFemale
            // 
            this.btnFemale.Image = global::TheHealthLab4PC.Properties.Resources.btn_female_nor;
            this.btnFemale.Location = new System.Drawing.Point(997, 547);
            this.btnFemale.Name = "btnFemale";
            this.btnFemale.Size = new System.Drawing.Size(233, 256);
            this.btnFemale.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnFemale.TabIndex = 16;
            this.btnFemale.TabStop = false;
            // 
            // Screen042
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.btnFemale);
            this.Controls.Add(this.btnMale);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label1);
            this.Name = "Screen042";
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.pictureBox3, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnMale, 0);
            this.Controls.SetChildIndex(this.btnFemale, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFemale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox btnNext;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox btnMale;
        private System.Windows.Forms.PictureBox btnFemale;
    }
}
