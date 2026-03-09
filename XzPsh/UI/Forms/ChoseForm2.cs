using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XzPsh
{
    public partial class ChoseForm2 : Form
    {
        //构造函数私有化
        private ChoseForm2()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 创建单个对象
        /// </summary>
        /// <returns></returns>
        public static ChoseForm2 GetSingle()
        {
            if (Setting._dataBag._form2==null)
            {
                Setting._dataBag._form2 = new ChoseForm2();
            }
            return Setting._dataBag._form2;
        }

        public bool b = false;

        private void btnAffirm_Click(object sender, EventArgs e)
        {
            if (!radioBtn02.Checked && !radioBtn03.Checked)
            {
                MessageBox.Show("请选择一种车型！");
            }
            if (radioBtn02.Checked || radioBtn03.Checked)
            {
                if (radioBtn03.Checked)
                {
                    DataBag.m_equipNumber2 = "03";
                }
                if (radioBtn02.Checked)
                {
                    DataBag.m_equipNumber2 = "02";
                }
                this.Close();
            }

        }

        private void ChoseForm1_Load(object sender, EventArgs e)
        {


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                b = true;
            }


        }
    }
}
