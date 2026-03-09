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
    public partial class ParamCorrect : Form
    {
        public ParamCorrect()
        {
            InitializeComponent();
            tb1_SetDefaultText();
            tb2_SetDefaultText();
            tb3_SetDefaultText();
            tb4_SetDefaultText();
            tb5_SetDefaultText();
        }
        /// <summary>
        /// 获取单个参数修改窗口
        /// </summary>
        /// <returns></returns>
        public static ParamCorrect GetSingle()
        {
            if (Setting._dataBag._paramForm==null)
            {
                Setting._dataBag._paramForm = new ParamCorrect();
            }
            return Setting._dataBag._paramForm;
        }

        private void tb1_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb1.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb1.Text, out oldf);
                        b2 = float.TryParse(tb1.Text + e.KeyChar.ToString(), out f);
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

        private void tb2_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb2.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb2.Text, out oldf);
                        b2 = float.TryParse(tb2.Text + e.KeyChar.ToString(), out f);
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

        private void tb3_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb3.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb3.Text, out oldf);
                        b2 = float.TryParse(tb3.Text + e.KeyChar.ToString(), out f);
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

        private void tb4_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb4.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb4.Text, out oldf);
                        b2 = float.TryParse(tb4.Text + e.KeyChar.ToString(), out f);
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

        private void tb5_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb5.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb5.Text, out oldf);
                        b2 = float.TryParse(tb5.Text + e.KeyChar.ToString(), out f);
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

        private void tb1_SetDefaultText()
        {
            //tb1.Text = Setting._dataBag.upHeight.ToString();
            tb1.ForeColor = Color.Gray;
        }
        private void tb2_SetDefaultText()
        {
            //tb2.Text = Setting._dataBag.upWeight.ToString();
            tb2.ForeColor = Color.Gray;
        }
        private void tb3_SetDefaultText()
        {
            //tb3.Text = Setting._dataBag.downHeight.ToString();
            tb3.ForeColor = Color.Gray;
        }
        private void tb4_SetDefaultText()
        {
            //tb4.Text = Setting._dataBag.downWeight.ToString();
            tb4.ForeColor = Color.Gray;
        }
        private void tb5_SetDefaultText()
        {
            //tb5.Text = Setting._dataBag.boundaryBeam.ToString();
            tb5.ForeColor = Color.Gray;
        }



        private void tb5_Enter(object sender, EventArgs e)
        {
            //if (tb5.Text == Setting._dataBag.boundaryBeam.ToString())
            //{
            //    tb5.Clear();
            //    tb5.ForeColor = Color.Black;
            //}
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            //bool b1= double.TryParse(tb1.Text, out Setting._dataBag.upHeight);
            //bool b2 = double.TryParse(tb2.Text, out Setting._dataBag.upWeight);
            //bool b3 = double.TryParse(tb3.Text, out Setting._dataBag.downHeight);
            //bool b4 = double.TryParse(tb4.Text, out Setting._dataBag.downWeight);
            //bool b5 = double.TryParse(tb5.Text, out Setting._dataBag.boundaryBeam);
            //if (b1 && b2 && b3 && b4 && b5)
            //{
            //    this.Close();
            //}
            //else
            //{
            //    MessageBox.Show("参数输入有误！请重新输入！");
            //}
        }

    }
}
