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
    public partial class AutoConnect : Form
    {
        //判断用户是否选择自动串联
        public bool isAutoConnect = false;
        //判断用户是否选择默认
        public bool isDefault = false;

        /// <summary>
        /// 获取单个窗口对象（就是一个窗口）
        /// </summary>
        /// <returns></returns>
        public static AutoConnect GetSingle()
        {
            if (Setting._dataBag._acForm==null)
            {
                Setting._dataBag._acForm = new AutoConnect();
            }
            return Setting._dataBag._acForm;
        }

        public AutoConnect()
        {
            InitializeComponent();
        }


        private void cb1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (!rbt1.Checked && !rbt2.Checked)
            {
                MessageBox.Show("请选择是或否!");
            }
            //设为默认选项
            if (cb1.Checked)
            {
                isDefault = true;
            }
            if (rbt1.Checked || rbt2.Checked)
            {
                if (rbt1.Checked)
                {
                    isAutoConnect = true;
                }
                if (rbt2.Checked)
                {
                    isAutoConnect = false;
                }
                this.Close();
            }
        }

    }
}
