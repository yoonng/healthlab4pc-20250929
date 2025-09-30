using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheHealthLab4PC.Pages
{
    public partial class MessagePopup : Form
    {
        // Windows API (DropShadow 효과를 주기 위해)
        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        private static extern int DwmIsCompositionEnabled(ref int pfEnabled);

        private bool m_aeroEnabled;  // Aero 여부 체크용

        private struct MARGINS
        {
            public int leftWidth;
            public int rightWidth;
            public int topHeight;
            public int bottomHeight;
        }
        public MessagePopup()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None; // 테두리 제거
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Padding = new Padding(2);
            this.Size = new Size(400, 300);

            btnOK.Left = (this.Width - btnOK.Width) / 2;

            btnOK.Click += BtnOK_Click;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;

            this.Close();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            var bounds = new Rectangle(0, 0, this.Width, this.Height);
            using (GraphicsPath path = GetRoundedPath(bounds, 20)) // radius=20
            {
                this.Region = new Region(path);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        // 그림자 효과
        protected override CreateParams CreateParams
        {
            get
            {
                m_aeroEnabled = CheckAeroEnabled();
                CreateParams cp = base.CreateParams;
                if (!m_aeroEnabled)
                {
                    cp.ClassStyle |= 0x20000; // CS_DROPSHADOW (Aero 꺼졌을 때만 적용됨)
                }
                return cp;
            }
        }

        private bool CheckAeroEnabled()
        {
            return false;
            if (Environment.OSVersion.Version.Major >= 6) // Vista 이상
            {
                int enabled = 0;
                DwmIsCompositionEnabled(ref enabled);
                return enabled == 1;
            }
            return false;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (true)
            {
                int val = 2;
                DwmSetWindowAttribute(this.Handle, 2, ref val, sizeof(int));

                // 그림자를 확실히 보이게 하려면 여백을 넉넉하게 줘야 함
                MARGINS margins = new MARGINS()
                {
                    leftWidth = 15,
                    rightWidth = 15,
                    topHeight = 15,
                    bottomHeight = 30 // ✅ 그림자가 눈에 띄게 보임
                };
                DwmExtendFrameIntoClientArea(this.Handle, ref margins);
            }
        }
    }
}
