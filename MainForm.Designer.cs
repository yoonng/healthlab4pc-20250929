namespace TheHealthLab4PC
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.label1 = new System.Windows.Forms.Label();
            this.btnTestQuantum = new System.Windows.Forms.Button();
            this.btnTestParser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ver 1.0.0.0";
            // 
            // btnTestQuantum
            // 
            this.btnTestQuantum.Location = new System.Drawing.Point(44, 180);
            this.btnTestQuantum.Name = "btnTestQuantum";
            this.btnTestQuantum.Size = new System.Drawing.Size(207, 73);
            this.btnTestQuantum.TabIndex = 2;
            this.btnTestQuantum.Text = "Quantum테스트";
            this.btnTestQuantum.UseVisualStyleBackColor = true;
            // 
            // btnTestParser
            // 
            this.btnTestParser.Location = new System.Drawing.Point(44, 285);
            this.btnTestParser.Name = "btnTestParser";
            this.btnTestParser.Size = new System.Drawing.Size(207, 73);
            this.btnTestParser.TabIndex = 3;
            this.btnTestParser.Text = "Parser 테스트";
            this.btnTestParser.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::TheHealthLab4PC.Properties.Resources.bg_1;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.btnTestParser);
            this.Controls.Add(this.btnTestQuantum);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTestQuantum;
        private System.Windows.Forms.Button btnTestParser;
    }
}

