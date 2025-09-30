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

namespace TheHealthLab4PC
{
    public partial class VitaminItem : UserControl
    {
        private bool _selected = false;
        public bool Selected 
        {
            get
            {
                return _selected;
            }
            set
            {
                _selected = value;

                if(_selected)
                {
                    this.BackgroundImage = Properties.Resources.program_select;
                    picPill_Normal.Visible = false;
                    picPill_Select.Visible = true;

                    lblPeriod1.ForeColor = Color.White;
                }
                else
                {
                    this.BackgroundImage = Properties.Resources.program_normal;
                    picPill_Normal.Visible = true;
                    picPill_Select.Visible = false;

                    lblPeriod1.ForeColor = Color.FromArgb(0x45, 0x49, 0x57);
                }

                label2.ForeColor = lblPeriod1.ForeColor;
            } 
        }

        private int _programType = 1;
        public int ProgramType
        {
            get
            {
                return _programType;
            }
            set
            {
                _programType = value;
                switch (_programType)
                {
                    case 1:
                        lblPeriod1.Text = "1개월";
                        lblPeriod2.Text = "1개월 멤버십";
                        lblOrgPrice.Text = "150,000 →";
                        lblDiscountPrice.Text = "75,000원";
                        break;
                    case 2:
                        lblPeriod1.Text = "3개월";
                        lblPeriod2.Text = "3개월 멤버십";
                        lblOrgPrice.Text = "400,000 →";
                        lblDiscountPrice.Text = "200,000원";
                        break;
                    case 3:
                        lblPeriod1.Text = "6개월";
                        lblPeriod2.Text = "6개월 멤버십";
                        lblOrgPrice.Text = "750,000 →";
                        lblDiscountPrice.Text = "375,000원";
                        break;
                    case 4:
                        lblPeriod1.Text = "12개월";
                        lblPeriod2.Text = "12개월 멤버십";
                        lblOrgPrice.Text = "1,400,000 →";
                        lblDiscountPrice.Text = "700,000원";
                        break;                    
                    default:
                        _programType = 1;
                        lblPeriod1.Text = "1개월";
                        lblPeriod2.Text = "1개월 멤버십";
                        lblOrgPrice.Text = "150,000 →";
                        lblDiscountPrice.Text = "75,000원";
                        break;
                }
            }
        }
        public VitaminItem()
        {
            InitializeComponent();
        }

    }
}
