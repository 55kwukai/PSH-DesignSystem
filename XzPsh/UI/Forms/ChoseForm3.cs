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
    public partial class ChoseForm3 : Form
    {
        public ChoseForm3()
        {
            InitializeComponent();
        }

        public bool b = false;
        //是否勾选默认
        public bool isDefault=false;

        /// <summary>
        /// 获取一个窗口
        /// </summary>
        /// <returns></returns>
        public static ChoseForm3 GetSingle()
        {
            if (DataBag._form3==null)
            {
                DataBag._form3 = new ChoseForm3();
            }
            return DataBag._form3;
        }

        private void btnAffirm_Click(object sender, EventArgs e)
        {
            if (rB1.Checked)
            {
                b = true;
            }
            if (rB2.Checked)
            {
                b = false;
            }
            if (cB1.Checked)
            {
                isDefault = true;
            }
            this.Close();
        }

    }
}
