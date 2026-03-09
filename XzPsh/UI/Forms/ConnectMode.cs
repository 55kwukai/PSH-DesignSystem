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
    public partial class ConnectMode : Form
    {
        //3、2、1组是否串联
        public bool isThree = false;
        public bool isTwo = false;
        public bool isOne = false;
        //重列是否串联
        public bool repeatedColCon = false;
        //是否为默认
        public bool isDefault = false;

        public ConnectMode()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 获取单个窗口
        /// </summary>
        /// <returns></returns>
        public static ConnectMode GetSingle()
        {
            if (Setting._dataBag._cmForm==null)
            {
                Setting._dataBag._cmForm = new ConnectMode();
            }
            return Setting._dataBag._cmForm;
        
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            switch (rb1.Checked)
            {
                case false:
                    isOne = false;
                    break;
                case true:
                    isOne = true;
                    break;
            }

            switch (rb2.Checked)
            {
                case false:
                    isTwo = false;
                    break;
                case true:
                    isTwo = true;
                    break;
            }

            switch (rb5.Checked)
            {
                case false:
                    isThree = false;
                    break;
                case true:
                    isThree = true;
                    break;
            }

            switch (rb3.Checked)
            {
                case false:
                    repeatedColCon = true;
                    break;
                case true:
                    repeatedColCon = false;
                    break;
            }

            switch (rb4.Checked)
            {
                case false:
                    repeatedColCon = false;
                    break;
                case true:
                    repeatedColCon = true;
                    break;
            }

            this.Close();
        }

        private void cb1_CheckedChanged(object sender, EventArgs e)
        {
            //默认值为2组串联、重列不串联
            if (cb1.Checked)
            {
                rb2.Checked = true;
                rb3.Checked = true;
            }
            if (cb1.CheckState==CheckState.Unchecked)
            {
                rb2.Checked = false;
                rb3.Checked = false;
            }
        }

        private void cb2_CheckedChanged(object sender, EventArgs e)
        {
            if (cb2.CheckState==CheckState.Checked)
            {
                isDefault = true;
            }
            if (cb2.CheckState==CheckState.Unchecked)
            {
                isDefault = false;
            }
        }

    }
}
