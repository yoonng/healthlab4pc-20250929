namespace TheHealthLab4PC
{
    partial class VitaminItem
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
            this.picPill_Normal = new System.Windows.Forms.PictureBox();
            this.picPill_Select = new System.Windows.Forms.PictureBox();
            this.lblPeriod1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPeriod2 = new System.Windows.Forms.Label();
            this.lblOrgPrice = new System.Windows.Forms.Label();
            this.lblDiscountPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPill_Normal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPill_Select)).BeginInit();
            this.SuspendLayout();
            // 
            // picPill_Normal
            // 
            this.picPill_Normal.BackColor = System.Drawing.Color.Transparent;
            this.picPill_Normal.Image = global::TheHealthLab4PC.Properties.Resources.img_vitamin_1;
            this.picPill_Normal.Location = new System.Drawing.Point(27, 29);
            this.picPill_Normal.Name = "picPill_Normal";
            this.picPill_Normal.Size = new System.Drawing.Size(41, 41);
            this.picPill_Normal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picPill_Normal.TabIndex = 0;
            this.picPill_Normal.TabStop = false;
            // 
            // picPill_Select
            // 
            this.picPill_Select.BackColor = System.Drawing.Color.Transparent;
            this.picPill_Select.Image = global::TheHealthLab4PC.Properties.Resources.img_vitamin_2;
            this.picPill_Select.Location = new System.Drawing.Point(27, 29);
            this.picPill_Select.Name = "picPill_Select";
            this.picPill_Select.Size = new System.Drawing.Size(41, 41);
            this.picPill_Select.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picPill_Select.TabIndex = 1;
            this.picPill_Select.TabStop = false;
            this.picPill_Select.Visible = false;
            // 
            // lblPeriod1
            // 
            this.lblPeriod1.AutoSize = true;
            this.lblPeriod1.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriod1.Font = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(129)));
            this.lblPeriod1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(73)))), ((int)(((byte)(87)))));
            this.lblPeriod1.Location = new System.Drawing.Point(13, 73);
            this.lblPeriod1.Name = "lblPeriod1";
            this.lblPeriod1.Size = new System.Drawing.Size(103, 45);
            this.lblPeriod1.TabIndex = 2;
            this.lblPeriod1.Text = "1개월";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(73)))), ((int)(((byte)(87)))));
            this.label2.Location = new System.Drawing.Point(16, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "이용구매";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(135, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "더헬스랩 맞춤영양제";
            // 
            // lblPeriod2
            // 
            this.lblPeriod2.AutoSize = true;
            this.lblPeriod2.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriod2.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPeriod2.ForeColor = System.Drawing.Color.Black;
            this.lblPeriod2.Location = new System.Drawing.Point(135, 54);
            this.lblPeriod2.Name = "lblPeriod2";
            this.lblPeriod2.Size = new System.Drawing.Size(118, 25);
            this.lblPeriod2.TabIndex = 5;
            this.lblPeriod2.Text = "1개월 멤버십";
            // 
            // lblOrgPrice
            // 
            this.lblOrgPrice.AutoSize = true;
            this.lblOrgPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblOrgPrice.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblOrgPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(147)))), ((int)(((byte)(177)))));
            this.lblOrgPrice.Location = new System.Drawing.Point(135, 121);
            this.lblOrgPrice.Name = "lblOrgPrice";
            this.lblOrgPrice.Size = new System.Drawing.Size(127, 30);
            this.lblOrgPrice.TabIndex = 6;
            this.lblOrgPrice.Text = "150,000 →";
            // 
            // lblDiscountPrice
            // 
            this.lblDiscountPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblDiscountPrice.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDiscountPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(28)))), ((int)(((byte)(75)))));
            this.lblDiscountPrice.Location = new System.Drawing.Point(277, 109);
            this.lblDiscountPrice.Name = "lblDiscountPrice";
            this.lblDiscountPrice.Size = new System.Drawing.Size(202, 44);
            this.lblDiscountPrice.TabIndex = 7;
            this.lblDiscountPrice.Text = "75,000원";
            this.lblDiscountPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VitaminItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::TheHealthLab4PC.Properties.Resources.program_normal;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Controls.Add(this.lblDiscountPrice);
            this.Controls.Add(this.lblOrgPrice);
            this.Controls.Add(this.lblPeriod2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblPeriod1);
            this.Controls.Add(this.picPill_Select);
            this.Controls.Add(this.picPill_Normal);
            this.DoubleBuffered = true;
            this.Name = "VitaminItem";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(502, 178);
            ((System.ComponentModel.ISupportInitialize)(this.picPill_Normal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPill_Select)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picPill_Normal;
        private System.Windows.Forms.PictureBox picPill_Select;
        private System.Windows.Forms.Label lblPeriod1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPeriod2;
        private System.Windows.Forms.Label lblOrgPrice;
        private System.Windows.Forms.Label lblDiscountPrice;
    }
}
