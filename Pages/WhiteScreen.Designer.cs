namespace TheHealthLab4PC.Pages
{
    partial class WhiteScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label3 = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.PictureBox();
            this.btnHome = new System.Windows.Forms.PictureBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrev)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(175)))), ((int)(((byte)(208)))));
            this.label3.Location = new System.Drawing.Point(21, 1025);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1879, 34);
            this.label3.TabIndex = 10;
            this.label3.Text = "Copyright 2025.The Health Lab. All Rights Reserved.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrev
            // 
            this.btnPrev.Image = global::TheHealthLab4PC.Properties.Resources.btn_back_2_nor;
            this.btnPrev.Location = new System.Drawing.Point(320, 47);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(42, 42);
            this.btnPrev.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnPrev.TabIndex = 16;
            this.btnPrev.TabStop = false;
            this.btnPrev.Visible = false;
            // 
            // btnHome
            // 
            this.btnHome.Image = global::TheHealthLab4PC.Properties.Resources.btn_home_2_nor;
            this.btnHome.Location = new System.Drawing.Point(1558, 47);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(43, 42);
            this.btnHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.btnHome.TabIndex = 9;
            this.btnHome.TabStop = false;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::TheHealthLab4PC.Properties.Resources.logo_2;
            this.picLogo.Location = new System.Drawing.Point(828, 47);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(264, 43);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picLogo.TabIndex = 17;
            this.picLogo.TabStop = false;
            // 
            // WhiteScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnHome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "WhiteScreen";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "AbsScreen01";
            ((System.ComponentModel.ISupportInitialize)(this.btnPrev)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox btnHome;
        private System.Windows.Forms.PictureBox btnPrev;
        private System.Windows.Forms.PictureBox picLogo;
    }
}