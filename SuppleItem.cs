using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheHealthLab4PC
{
    public partial class SuppleItem : UserControl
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

                if (_selected)
                {
                    this.BackgroundImage = Properties.Resources.Phill_Select;
                    //picPill_Normal.Visible = false;
                    //picPill_Select.Visible = true;

                    //lblPeriod1.ForeColor = Color.White;
                }
                else
                {
                    this.BackgroundImage = Properties.Resources.Phill_Unselect;
                    //picPill_Normal.Visible = true;
                    //picPill_Select.Visible = false;

                    //lblPeriod1.ForeColor = Color.FromArgb(0x45, 0x49, 0x57);
                }

                //label2.ForeColor = lblPeriod1.ForeColor;
            }
        }

        public string SuppleName
        {
            get 
            {
                return lblDrugName.Text; 
            }
            set 
            {
                lblDrugName.Text = value; 
            }
        }

        public string CategoryName
        {
            get
            {
                return lblCategory.Text;
            }
            set
            {
                lblCategory.Text = value;
            }
        }

        public string EfficacyText
        {
            get
            {
                return lblEfficacy.Text;
            }
            set
            {
                lblEfficacy.Text = value;
            }
        }

        public Image SupplementImage
        {
            get
            {
                return imgPhoto.Image;
            }
            set
            {
                imgPhoto.Image = value;
            }
        }

        public SuppleItem()
        {
            InitializeComponent();
        }
    }
}
