using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TheHealthLab4PC
{
    public partial class RoundedTextBox : UserControl
    {
        private readonly System.Windows.Forms.TextBox _textBox = new System.Windows.Forms.TextBox();
        private readonly Label _placeHolder = new Label();

        private Color _borderColor = Color.DodgerBlue;
        private Color _borderFocusColor = Color.DeepSkyBlue;
        private int _borderThickness = 2;
        private int _cornerRadius = 8;
        private bool _showPlaceholder;
        private string _placeholderText = "";

        public RoundedTextBox()
        {
            InitializeComponent();

            BackColor = Color.White;
            Padding = new Padding(10); // 텍스트와 테두리 간격
            MinimumSize = new Size(60, 0);

            _textBox.BorderStyle = BorderStyle.None;
            _textBox.Location = new Point(Padding.Left, Padding.Top);
            _textBox.Font = Font;
            _textBox.BackColor = Color.White;
            _textBox.TextChanged += (_, __) => { OnTextChanged(EventArgs.Empty); Invalidate(); };
            _textBox.Enter += (_, __) => Invalidate();
            _textBox.Leave += (_, __) => Invalidate();
            _textBox.KeyDown += (_, __) => Invalidate();
            _textBox.MouseDown += (_, __) => Invalidate();
            _textBox.TextAlign = HorizontalAlignment.Center;

            _placeHolder.Font = Font;
            _placeHolder.Size = _textBox.Size;
            _placeHolder.ForeColor = Color.FromArgb(0xd1, 0xd1, 0xd1);
            _placeHolder.TextAlign = ContentAlignment.MiddleCenter;
            _placeHolder.Location = _textBox.Location;
            _placeHolder.Visible = false;

            Controls.Add(_textBox);
            Controls.Add(_placeHolder);

            Size = new Size(200, _textBox.PreferredHeight + Padding.Vertical + _borderThickness * 2);            
        }

        #region Public API (디자이너 노출용 속성)

        [Category("RoundedTextBox")]
        public override string Text
        {
            get => _textBox.Text;
            set
            {
                _textBox.Text = value;
                Invalidate();
            }
        }

        [Category("RoundedTextBox")]
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                _textBox.Font = value;
                _placeHolder.Font = value;
                UpdateLayout();
            }
        }

        [Category("RoundedTextBox")]
        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                _textBox.BackColor = value;
                Invalidate();
            }
        }        

        [Category("RoundedTextBox")]
        public Color ForeColor
        {
            get => base.ForeColor;
            set
            {
                base.ForeColor = value;
                _textBox.ForeColor = value;
                Invalidate();
            }
        }

        [Category("RoundedTextBox")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("RoundedTextBox")]
        public Color BorderFocusColor
        {
            get => _borderFocusColor;
            set { _borderFocusColor = value; Invalidate(); }
        }

        [Category("RoundedTextBox")]
        [DefaultValue(2)]
        public int BorderThickness
        {
            get => _borderThickness;
            set
            {
                _borderThickness = Math.Max(1, value);
                UpdateLayout();
                Invalidate();
            }
        }

        [Category("RoundedTextBox")]
        [DefaultValue(8)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = Math.Max(0, value);
                UpdateRegion();
                Invalidate();
            }
        }

        [Category("RoundedTextBox")]
        [DefaultValue(false)]
        public bool Multiline
        {
            get => _textBox.Multiline;
            set
            {
                _textBox.Multiline = value;
                _textBox.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                UpdateLayout();
                Invalidate();
            }
        }

        [Category("RoundedTextBox")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => _textBox.ReadOnly;
            set => _textBox.ReadOnly = value;
        }

        [Category("RoundedTextBox")]
        [DefaultValue('\0')]
        public char PasswordChar
        {
            get => _textBox.PasswordChar;
            set => _textBox.PasswordChar = value;
        }

        [Category("RoundedTextBox")]
        [DefaultValue("")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set 
            {
                _placeholderText = value ?? "";
                _placeHolder.Text = _placeholderText;
                Invalidate(); 
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.TextBox InnerTextBox => _textBox;

        #endregion

        #region Layout & Paint

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            UpdateLayout();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            var content = GetContentRectangle();
            if (!_textBox.Multiline)
            {
                int h = _textBox.PreferredHeight;
                int y = content.Y + (content.Height - h) / 2;
                _textBox.SetBounds(content.X, y, content.Width, h);
            }
            else
            {
                _textBox.SetBounds(content.X, content.Y, content.Width, content.Height);
            }

            _placeHolder.Bounds = _textBox.Bounds;
        }

        private Rectangle GetContentRectangle()
        {
            // 테두리 두께와 Padding을 뺀 내부 영역
            int inset = Math.Max(1, _borderThickness);
            var rect = ClientRectangle;
            rect.Inflate(-inset, -inset);
            rect = Rectangle.FromLTRB(
                rect.Left + Padding.Left,
                rect.Top + Padding.Top,
                rect.Right - Padding.Right,
                rect.Bottom - Padding.Bottom
            );
            return rect;
        }

        private void UpdateRegion()
        {
            var path = CreateRoundRectPath(ClientRectangle, _cornerRadius);
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 배경 (부모 배경을 먼저 깔아 깔끔한 모서리)
            using (var brush = new SolidBrush(Parent?.BackColor ?? SystemColors.Control))
                g.FillRectangle(brush, ClientRectangle);

            // 라운드 영역 정의
            var rectBorder = ClientRectangle;
            rectBorder.Width -= 1;
            rectBorder.Height -= 1;

            // 테두리 영역(두께 보정)
            var half = _borderThickness / 2f;
            var rect = RectangleF.Inflate(rectBorder, -half, -half);

            var path = CreateRoundRectPath(rect, _cornerRadius);

            // 채우기
            using (var fill = new SolidBrush(BackColor))
                g.FillPath(fill, path);

            // 테두리
            var color = _textBox.Focused ? _borderFocusColor : _borderColor;
            using (var pen = new Pen(color, _borderThickness))
                g.DrawPath(pen, path);

            // Placeholder
            _showPlaceholder = string.IsNullOrEmpty(_textBox.Text) && !string.IsNullOrEmpty(_placeholderText) && _textBox.PasswordChar == '\0';
            if (_showPlaceholder)
            {
                _placeHolder.Visible = true;
                _placeHolder.BringToFront();
                /*
                var content = GetContentRectangle();
                var format = new StringFormat { LineAlignment = _textBox.Multiline ? StringAlignment.Near : StringAlignment.Center };
                var placeholderBrush = new SolidBrush(Color.FromArgb(0xd1, 0xd1, 0xd1));
                var placeholderRect = new Rectangle(content.X + 1, content.Y, content.Width - 2, content.Height);
                g.DrawString(_placeholderText, Font, placeholderBrush, placeholderRect, format);
                */
            }
            else
            {
                _placeHolder.Visible = false;
            }
        }

        private static GraphicsPath CreateRoundRectPath(Rectangle rect, int radius)
            => CreateRoundRectPath((RectangleF)rect, radius);

        private static GraphicsPath CreateRoundRectPath(RectangleF rect, int radius)
        {
            var path = new GraphicsPath();
            float r = Math.Max(0, radius);
            if (r < 0.5f)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            float d = r * 2f;
            var arc = new RectangleF(rect.X, rect.Y, d, d);

            // TL
            path.AddArc(arc, 180, 90);
            // TR
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            // BR
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            // BL
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        #endregion

        #region Forward events/props

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _textBox.Focus();
        }

        // 디자이너에서 텍스트 변경 이벤트 사용
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            Invalidate();
        }

        #endregion
    }
}
