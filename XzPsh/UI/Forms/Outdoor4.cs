using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XzPsh
{
    public partial class Outdoor4 : Form
    {
        public Outdoor4()
        {
            InitializeComponent();
            AddLbControls();
        }
        /// <summary>
        /// 根据outdoor2窗口的选择添加控件
        /// </summary>
        public void AddLbControls()
        {
            if (Outdoor2.AreaColumns.Count<1)
            {
                return;
            }
            else if(Outdoor2.AreaColumns.Count<5)
            {
                var coordY = 113;
                for (var i = 0; i < Outdoor2.AreaColumns.Count; i++)
                {
                    var lb = new Label();
                    var text="区"+(i+1)+": "+Outdoor2.AreaColumns[i]+"列";
                    var loc = new Point(207,coordY);
                    lb.AutoSize = true;
                    AddLabel(text,loc,lb);
                    coordY += 62;
                }
            }
            else if (Outdoor2.AreaColumns.Count<9)
            {
                var coordY = 109;
                for (var i = 0; i < Outdoor2.AreaColumns.Count; i++)
                {
                    //偶数
                    if (i%2==0)
                    {
                        var lb = new Label();
                        var text = "区" + (i + 1) + ": " + Outdoor2.AreaColumns[i] + "列";
                        var loc = new Point(107, coordY);
                        lb.AutoSize = true;
                        AddLabel(text, loc, lb);
                    }
                    //奇数
                    else
                    {
                        var lb = new Label();
                        var text = "区" + (i + 1) + ": " + Outdoor2.AreaColumns[i] + "列";
                        var loc = new Point(331, coordY);
                        lb.AutoSize = true;
                        AddLabel(text, loc, lb);
                        coordY += 66;
                    }
                }
            }
            //
            else
            {
                MessageBox.Show("当前选择区数过多！请重试！","Error!",MessageBoxButtons.YesNo);
            }
        }


        /// <summary>
        /// 向窗口中添加标签控件
        /// </summary>
        /// <param name="text">标签文字内容</param>
        /// <param name="loc">标签位置</param>
        /// <param name="lb">标签</param>
        private void AddLabel(string text, Point loc,Label lb)
        {
            this.Controls.Add(lb);
            lb.Size = new Size(80, 16);
            lb.Text = text;
            lb.Location = loc;
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            //清空数组
            Outdoor2.AreaColumns.Clear();
            this.Close();
            var outdoor2Form = new Outdoor2();
            outdoor2Form.ShowDialog();
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
