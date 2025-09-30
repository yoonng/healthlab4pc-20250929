namespace TheHealthLab4PC
{
    partial class SuppleItem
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.imgPhoto = new System.Windows.Forms.PictureBox();
            this.lblDrugName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblEfficacy = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // imgPhoto
            // 
            this.imgPhoto.Location = new System.Drawing.Point(22, 53);
            this.imgPhoto.Name = "imgPhoto";
            this.imgPhoto.Size = new System.Drawing.Size(132, 108);
            this.imgPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgPhoto.TabIndex = 0;
            this.imgPhoto.TabStop = false;
            // 
            // lblDrugName
            // 
            this.lblDrugName.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDrugName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(122)))), ((int)(((byte)(216)))));
            this.lblDrugName.Location = new System.Drawing.Point(5, 184);
            this.lblDrugName.Name = "lblDrugName";
            this.lblDrugName.Size = new System.Drawing.Size(171, 26);
            this.lblDrugName.TabIndex = 1;
            this.lblDrugName.Text = "DHA+EPA";
            this.lblDrugName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(122)))), ((int)(((byte)(216)))));
            this.lblCategory.Location = new System.Drawing.Point(30, 226);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(114, 12);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "GDAY DHA+EPA";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEfficacy
            // 
            this.lblEfficacy.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEfficacy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(73)))), ((int)(((byte)(87)))));
            this.lblEfficacy.Location = new System.Drawing.Point(3, 253);
            this.lblEfficacy.Name = "lblEfficacy";
            this.lblEfficacy.Size = new System.Drawing.Size(173, 46);
            this.lblEfficacy.TabIndex = 3;
            this.lblEfficacy.Text = "자주 깜박하시는 분, 요새 부쩍 살이 찐 것 같다고 느끼실 때";
            this.lblEfficacy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SuppleItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::TheHealthLab4PC.Properties.Resources.Phill_Unselect;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Controls.Add(this.lblEfficacy);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblDrugName);
            this.Controls.Add(this.imgPhoto);
            this.Name = "SuppleItem";
            this.Size = new System.Drawing.Size(179, 299);
            ((System.ComponentModel.ISupportInitialize)(this.imgPhoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox imgPhoto;
        private System.Windows.Forms.Label lblDrugName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblEfficacy;
    }
}
