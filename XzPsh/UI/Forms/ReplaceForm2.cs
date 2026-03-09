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
    public partial class ReplaceForm2 : Form
    {
        public ReplaceForm2(string number)
        {
            InitializeComponent();
            _number = number;
        }
        
        //判断编号格式是否正确
        public bool IsRightName = false;
        //车型编号
        public string CarName = null;
        //车型种类
        public string CarType = null;
        //序号
        private string _number = null;


        /// <summary>
        /// 窗口加载时间
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ReplaceForm2_Load(object sender, EventArgs e)
        {
            //添加11种尺寸车型 包括室内和室外
            this.lbox.Items.Add("长：4700mm  宽：1800mm");
            this.lbox.Items.Add("长：4800mm  宽：1850mm");
            this.lbox.Items.Add("长：4900mm  宽：1900mm");
            this.lbox.Items.Add("长：5000mm  宽：1850mm");
            this.lbox.Items.Add("长：5000mm  宽：1900mm");
            this.lbox.Items.Add("长：5200mm  宽：1900mm");
            this.lbox.Items.Add("长：5200mm  宽：1950mm");
            this.lbox.Items.Add("长：5200mm  宽：2000mm");
            this.lbox.Items.Add("长：5300mm  宽：1900mm");
            this.lbox.Items.Add("长：5300mm  宽：1950mm");
            this.lbox.Items.Add("长：5300mm  宽：2000mm");



        }



        private void tb1_column_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果输入的字符不是数字并且不是退格键不是小数点
            if (!(char.IsNumber(e.KeyChar)) && e.KeyChar != (char)8 && e.KeyChar != (char)46)
            {
                e.Handled = true;
            }
            else
            {
                if (e.KeyChar == (char)46)
                {
                    if (tb1_column.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb1_column.Text, out oldf);
                        b2 = float.TryParse(tb1_column.Text + e.KeyChar.ToString(), out f);
                        if (b2 == false)
                        {
                            if (b1 == true)
                                e.Handled = true;
                            else
                                e.Handled = false;
                        }
                    }
                }
            }
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            var _name1 = get_rbChecked();
            var _name2 = "0"+tb1_column.Text;
            //序号与被替换的车型相同
            var _name3 = _number;
            var selectItem = this.lbox.SelectedItem.ToString();
            var _name4 = selectItem.Substring(2,4);
            var _name5 = selectItem.Substring(12,4);
            CarName = _name1 + _name2 + _name3 + _name4 + _name5;
            IsRightName = judge_rightName(CarName);
            this.Close();

        }

        /// <summary>
        /// 获取单选框对应的值
        /// </summary>
        /// <returns></returns>
        private string get_rbChecked()
        {
            if (rb_PSH2.Checked)
            {
                CarType = EquipEnum._A2;
                return "A2";
            }
            else if (rb_PSH2D1.Checked)
            {
                CarType = EquipEnum._AA;
                return "AA";
            }
            else if (rb_PSH3.Checked)
            {
                CarType = EquipEnum._A3;
                return "A3";
            }
            else if (rb_PSH3D1.Checked)
            {
                CarType = EquipEnum._AB;
                return "AB";
            }
            else if (rb_PSH4D2.Checked)
            {
                CarType = EquipEnum._AC;
                return "AC";
            }
            else if (rb_PSH5.Checked)
            {
                CarType = EquipEnum._A5;
                return "A5";
            }
            else
            {
                CarType = EquipEnum._H2;
                return "H2";
            }
        }

        /// <summary>
        /// 判断获取的车型编号的格式是否是正确的
        /// </summary>
        /// <param name="name">车型编号</param>
        /// <returns></returns>
        private bool judge_rightName(string name)
        {
            return name.Length == 14;
        }
    }
}
