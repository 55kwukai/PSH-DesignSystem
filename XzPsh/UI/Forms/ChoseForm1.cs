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
    public partial class ChoseForm1 : Form
    {
        public bool b = false;
        private ChoseForm1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 获取单个窗口对象（就是一个窗口）
        /// </summary>
        /// <returns></returns>
        public static ChoseForm1 GetSingle()
        {
            if (DataBag._form1==null)
            {
                DataBag._form1 = new ChoseForm1();
            }
            return DataBag._form1;
        }

        private void btnAffirm_Click(object sender, EventArgs e)
        {
            if (!radioBtn01.Checked&&!radioBtn04.Checked)
            {
                MessageBox.Show("请选择一种车型！");
            }
            if (radioBtn01.Checked||radioBtn04.Checked)
            {
                if (radioBtn04.Checked)
                {
                    DataBag.m_equipNumber1 = "04";
                }
                if (radioBtn01.Checked)
                {
                    DataBag.m_equipNumber1 = "01";
                }
                this.Close();
            }
            
        }

        private void ChoseForm1_Load(object sender, EventArgs e)
        {


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //checkBox1是“设为默认”按钮
            if (checkBox1.Checked)
            {
                b = true;
            }
            if (checkBox1.CheckState==CheckState.Unchecked)
            {
                b = false;
            }


        }
    }
}
