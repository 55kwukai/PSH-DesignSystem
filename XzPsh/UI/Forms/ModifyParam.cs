using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace XzPsh
{
    public partial class ModifyParam : Form
    {
        public ModifyParam(int areaCount)
        {
            InitializeComponent();
            StartLoad(areaCount);
        }

        /// <summary>
        /// 栈：用于存放区号
        /// </summary>
        public static Stack<int> AreaNumsStack = new Stack<int>();
        /// <summary>
        /// 栈：用于存放车高
        /// </summary>
        public static Stack<double> HeightStack = new Stack<double>();
        /// <summary>
        /// 栈：用于存放载重
        /// </summary>
        public static Stack<double> WeightStack = new Stack<double>();
        /// <summary>
        /// 栈：用于存放边梁宽度
        /// </summary>
        public static Stack<double> WidthStack = new Stack<double>();
        /// <summary>
        /// 栈：用于存放车板内径
        /// </summary>
        public static Stack<double> RadiusStack = new Stack<double>();

        /// <summary>
        /// 窗口关闭方式是否为手动关闭
        /// </summary>
        public bool IsManualClose { get; set; }



        //定义五个字段接收TextBox的Text属性
        private int _area1;
        private int _area2;
        private double _height;
        private double _weight;
        private double _width;
        private double _radius;


        private int _areaCount;

        /// <summary>
        /// 第一次加载本窗口
        /// </summary>
        private void StartLoad(int count)
        {
            //设定初始值
            tb_area1.Text = "1";
            tb_area1.ForeColor = Color.Black;
            _areaCount = count;
            SetDefaultValue();
            IsManualClose = true;

            //清空栈内所有元素
            AreaNumsStack.Clear();
            HeightStack.Clear();
            WeightStack.Clear();
            WidthStack.Clear();
            RadiusStack.Clear();
        }

        /// <summary>
        /// TextBox的Text转为double或int
        /// </summary>
        private void Text2Num()
        {
            int.TryParse(tb_area1.Text, out _area1);
            int.TryParse(tb_area2.Text, out _area2);
            double.TryParse(tb_height.Text, out _height);
            double.TryParse(tb_weight.Text, out _weight);
            double.TryParse(tb_width.Text, out _width);
            double.TryParse(tb_radius.Text, out _radius);
        }

        /// <summary>
        /// 为每一页的参数设定初始值
        /// </summary>
        private void SetDefaultValue()
        {
            //设置前景色
            tb_height.ForeColor = Color.Gray;
            tb_weight.ForeColor = Color.Gray;
            tb_width.ForeColor = Color.Gray;
            tb_radius.ForeColor = Color.Gray;
            tb_area2.ForeColor = Color.Gray;

            //设置初始值
            tb_height.Text = "1550";
            tb_weight.Text = "2";
            tb_width.Text = "180";
            tb_radius.Text = "2010";
            tb_area2.Text = _areaCount.ToString();
        }


        private void nextPage()
        {
            //文本转数字
            Text2Num();

            //区号存在交叉  
            if (AreaNumsStack.Count != 0)
            {
                if (AreaNumsStack.Peek() > _area1)
                {
                    MessageBox.Show("输入区号与上一页有冲突！请重新输入！");
                    return;
                }
            }
            if (_area1 > _area2)
            {
                MessageBox.Show("输入区号有误！请重新输入！");
                return;
            }

            //输入的两个区号均小于等于最大区数量时

            if (_area1 <= _areaCount && _area2 <= _areaCount)
            {
                //入栈

                AreaNumsStack.Push(_area1);
                AreaNumsStack.Push(_area2);
                HeightStack.Push(_height);
                WeightStack.Push(_weight);
                WidthStack.Push(_width);
                RadiusStack.Push(_radius);
            }

            //TextBox全部清空

            tb_area1.Clear();
            tb_area2.Clear();
            tb_height.Clear();
            tb_weight.Clear();
            tb_width.Clear();
            tb_radius.Clear();

            SetDefaultValue();

            //保证bt1可见
            bt1.Visible = true;
        }


        private void previousPage()
        {
            //出栈
            tb_area2.Text = AreaNumsStack.Pop().ToString();
            tb_area1.Text = AreaNumsStack.Pop().ToString();
            tb_height.Text = HeightStack.Pop().ToString();
            tb_weight.Text = WeightStack.Pop().ToString();
            tb_width.Text = WidthStack.Pop().ToString();
            tb_radius.Text = RadiusStack.Pop().ToString();
        }


        private void bt1_Click(object sender, EventArgs e)
        {
            previousPage();
            //若为第一页，则此按钮设置为不可见
            if (tb_area1.Text == "1")
            {
                bt1.Visible = false;
            }
        }


        private void bt2_Click(object sender, EventArgs e)
        {
            nextPage();

            //栈顶元素为最大区号
            if (AreaNumsStack.Peek() == _areaCount)
            {
                if (MessageBox.Show("请确认是否提交？", "信息确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    IsManualClose = false;
                    this.Close();
                }
                //取消提交
                else
                {
                    previousPage();
                    return;
                }
            }
            //栈顶元素大于最大区号
            if (AreaNumsStack.Peek() > _areaCount)
            {
                MessageBox.Show("当前输入的区号超过最大区数！请重试!");
                return;
            }

        }


        #region TextBox限制输入

        private void tb_area1_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_area1.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_area1.Text, out oldf);
                        b2 = float.TryParse(tb_area1.Text + e.KeyChar.ToString(), out f);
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

        private void tb_area2_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_area2.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_area2.Text, out oldf);
                        b2 = float.TryParse(tb_area2.Text + e.KeyChar.ToString(), out f);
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

        private void tb_height_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_height.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_height.Text, out oldf);
                        b2 = float.TryParse(tb_height.Text + e.KeyChar.ToString(), out f);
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

        private void tb_weight_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_weight.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_weight.Text, out oldf);
                        b2 = float.TryParse(tb_weight.Text + e.KeyChar.ToString(), out f);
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

        private void tb_width_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_width.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_width.Text, out oldf);
                        b2 = float.TryParse(tb_width.Text + e.KeyChar.ToString(), out f);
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

        private void tb_radius_KeyPress(object sender, KeyPressEventArgs e)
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
                    if (tb_radius.Text.Length <= 0)                //禁止小数点开头
                    {
                        e.Handled = true;
                    }
                    else                                 //禁止出现多个小数点
                    {
                        float f;
                        float oldf;
                        bool b1 = false, b2 = false;
                        b1 = float.TryParse(tb_radius.Text, out oldf);
                        b2 = float.TryParse(tb_radius.Text + e.KeyChar.ToString(), out f);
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

        #endregion

        #region Mouse_Down事件
        private void tb_height_MouseDown(object sender, MouseEventArgs e)
        {
            tb_height.Clear();
            tb_height.ForeColor = Color.Black;
        }

        private void tb_weight_MouseDown(object sender, MouseEventArgs e)
        {
            tb_weight.Clear();
            tb_weight.ForeColor = Color.Black;
        }

        private void tb_width_MouseDown(object sender, MouseEventArgs e)
        {
            tb_width.Clear();
            tb_width.ForeColor = Color.Black;
        }

        private void tb_radius_MouseDown(object sender, MouseEventArgs e)
        {
            tb_radius.Clear();
            tb_radius.ForeColor = Color.Black;
        }


        #endregion

    }
}
