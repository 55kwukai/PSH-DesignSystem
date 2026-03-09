using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XzPsh
{
    public partial class IndoorChooseEp : Form
    {
        /// <summary>
        /// 用户指定的宽度
        /// </summary>
        public static double SpecificWidth = 2500;


        public IndoorChooseEp()
        {
            InitializeComponent();
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            string width = string.Empty;
            if (rb1.Checked)
            {
                width = rb1.Text.Substring(3, 4);
            }
            else if (rb2.Checked)
            {
                width = rb2.Text.Substring(3, 4);
            }
            else if (rb3.Checked)
            {
                width = rb3.Text.Substring(3, 4);
            }
            else if (rb4.Checked)
            {
                width = rb4.Text.Substring(3, 4);
            }
            else if (rb5.Checked)
            {
                width = rb5.Text.Substring(3, 4);
            }

            //0个被选中
            else
            {
                MessageBox.Show("请选择本项目所用机型的最大宽度！");
                return;
            }
            double.TryParse(width, out SpecificWidth);
            this.Close();
        }
    }
}
