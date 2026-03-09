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
    public partial class Outdoor2 : Form
    {

        public Outdoor2()
        {
            InitializeComponent();
            ManualClose = false;
            DisableRadiobox();
            this.FormClosing += Outdoor2_FormClosing;
        }


        /// <summary>
        /// 用于存储每个区的列数   TODO：注意表中元素顺序
        /// </summary>
        public static List<int> AreaColumns = new List<int>();

        public bool ManualClose;

        private bool isProgrammaticClose;

        /// <summary>
        /// 根据outdoor1禁用第9列单选框
        /// </summary>
        private void DisableRadiobox()
        {
            if (OutDoor1.EquipType == EquipEnum._A7 || OutDoor1.EquipType == EquipEnum._A8)
            {
                rb8.Enabled = false;
            }


        }

        private void bt3_Click(object sender, EventArgs e)
        {
            var radioButtons = new List<RadioButton>()
            {
                rb1, rb2, rb3, rb4, rb5, rb6, rb7, rb8
            };
            //如果有单选框被选中
            if (radioButtons.FindAll(x => x.Checked is false).Count != 8)
            {
                //找到该单选框并将该列加到列表中
                var rb = radioButtons.Find(x => x.Checked is true);
                int column;
                int.TryParse(rb.Text.Substring(0, 1), out column);
                AreaColumns.Add(column);
            }
            CloseProgrammatically();

            var outForm4 = new Outdoor4();
            outForm4.ShowDialog();
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            //AreaColumns.RemoveAt(AreaColumns.Count-1);
            //改变标题
            int num;
            var result = System.Text.RegularExpressions.Regex.Replace(lb1.Text, @"[^0-9]+", "");
            int.TryParse(result, out num);
            if (num == 1)
            {
                return;
            }
            num--;
            //
            var radioButtons = new List<RadioButton>()
            {
                rb1, rb2, rb3, rb4, rb5, rb6, rb7, rb8
            };
            //找出表格中最后一个元素
            var rb = radioButtons.Find(x => x.Text == AreaColumns[AreaColumns.Count - 1] + "列");
            rb.Checked = true;
            AreaColumns.RemoveAt(AreaColumns.Count - 1);
            lb1.Text = "区" + num + ":";
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            //检测出被选中的单选框
            var radioButtons = new List<RadioButton>()
            {
                rb1, rb2, rb3, rb4, rb5, rb6, rb7, rb8
            };
            //如果一个单选框都没被选中
            if (radioButtons.FindAll(x => x.Checked is false).Count == 8)
            {
                MessageBox.Show("请为当前区选择一个列数，再跳转到下一区！");
                return;
            }
            var rb = radioButtons.Find(x => x.Checked is true);
            //将对应的列加入到链表中
            int column;
            int.TryParse(rb.Text.Substring(0, 1), out column);
            AreaColumns.Add(column);
            //初始化选中的单选框
            rb.Checked = false;
            //改变标题
            int num;
            var result = System.Text.RegularExpressions.Regex.Replace(lb1.Text, @"[^0-9]+", "");
            int.TryParse(result, out num);
            num++;
            lb1.Text = "区" + num + ":";

        }

        private void Outdoor2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !isProgrammaticClose)
            {
                ManualClose = true;
            }
            else if (isProgrammaticClose)
            {
                ManualClose = false;
            }
        }


        public void CloseProgrammatically()
        {
            isProgrammaticClose = true;
            this.Close();
        }
    }
}
