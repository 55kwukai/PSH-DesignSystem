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
    public partial class AddEquip : Form
    {
        //存储csv文件的所有车型编号
        List<string> listOnit = new List<string>();
        //存储单个机型的数据表
        System.Data.DataTable dt = new DataTable();
        //准备加入图纸中的车型编号
        List<string> defaultEquip = new List<string>();
        //窗口加载次数
        public int loadNum = 1;
        public AddEquip()
        {
            InitializeComponent();
            tb1_SetDefaultText();
            tb2_SetDefaultText();

        }

        public static AddEquip GetSingle()
        {
            if (Setting._dataBag._addEq == null)
            {
                Setting._dataBag._addEq = new AddEquip();
            }
            return Setting._dataBag._addEq;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_Paint(object sender, PaintEventArgs e)
        {
            paintline(e, "列长", "列宽");
        }

        private void paintline(PaintEventArgs e, string name1, string name2)

        {
            Graphics gp = e.Graphics;
            Rectangle rec = this.dataGridView1.GetCellDisplayRectangle(0, -1, false);
            Brush gridBrush = new SolidBrush(Color.Black);
            Pen gridLinePen = new Pen(gridBrush);
            gp.DrawLine(gridLinePen, new Point(rec.X, rec.Y), new Point(rec.X + rec.Width, rec.Y + rec.Height));
            gp.DrawString(name1, new Font("宋体", 12F), Brushes.Black, new Point(rec.X + rec.Width / 6 - 25, rec.Y + rec.Height * 4 / 5 - 13));
            gp.DrawString(name2, new Font("宋体", 12F), Brushes.Black, new Point(rec.X + rec.Width * 5 / 6 - 10, rec.Y + rec.Height / 5));

        }

        private void AddEquip_Load(object sender, EventArgs e)
        {
            if (loadNum==1)
            {
                int length = 4700;
                //新增数行
                for (int i = 0; i < 13; i++)
                {
                    int index = dataGridView1.Rows.Add();
                    dataGridView1.Rows[index].Cells[0].Value = length + "mm";
                    length += 50;
                }
            }
            //检测默认数组内是否有值
            if (listOnit.Count > 0)
            {
                //清空默认数组
                listOnit.Clear();
            }
            //向数组内添加数据
            CsvStreamReader csr = new CsvStreamReader();
            //遍历整个csv文件路径集合
            foreach (var csvDir in Setting._dataBag.CsvFileDirs)
            {
                //获取当前机型对应的数据表
                dt.Merge(csr.OpenCSV(csvDir + "CarList.csv"));
            }
            //遍历数据表的每一行，将第一列（车型编号）添加到list中
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (!listOnit.Contains(dt.Rows[i][0].ToString()))
                {
                    listOnit.Add(dt.Rows[i][0].ToString());
                }
            }
            loadNum++;
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            for (int i = 0; i < 6; i++)
            {
                dataGridView1.Rows[i].Cells[4].ReadOnly = true;
                dataGridView1.Rows[i].Cells[5].ReadOnly = true;
                dataGridView1.Rows[i].Cells[6].ReadOnly = true;
            }
            dataGridView1.Rows[11].Cells[1].ReadOnly = true;
            dataGridView1.Rows[11].Cells[1].ReadOnly = true;
            dataGridView1.Rows[12].Cells[2].ReadOnly = true;
            dataGridView1.Rows[12].Cells[2].ReadOnly = true;
        }

        private void dataGridView1_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            //将参数赋值给全局变量
            double a1, a2;
            bool b1 = double.TryParse(tb1.Text, out a1);
            bool b2 = double.TryParse(tb2.Text, out a2);
            if (b1 && b2)
            {
                DataBag.m_equipToWall = a1;
                DataBag.m_equipToEquip = a2;
            }
            else
            {
                MessageBox.Show("输入值有误！请重新输入");
            }

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int j = 1; j < 7; j++)
                {
                    if (dataGridView1.Rows[i].Cells[j].Value != null)
                    {
                        if (Convert.ToBoolean(dataGridView1.Rows[i].Cells[j].Value))
                        {
                            int a = 1800 + (j - 1) * 50;
                            int b = 4700 + i * 50;
                            string s = b.ToString() + a.ToString();
                            //将选中的值传入链表中
                            foreach (var item in listOnit.Where(x => x.Contains(s)))
                            {
                                if (!defaultEquip.Contains(item))
                                {
                                    defaultEquip.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            Setting._dataBag.m_equipParams.Clear();
            foreach (var item in defaultEquip)
            {
                string name = item.ToString();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string s0 = dt.Rows[i][0].ToString();
                    string s1 = dt.Rows[i][1].ToString();
                    string s2 = dt.Rows[i][2].ToString();
                    string s3 = dt.Rows[i][3].ToString();
                    string s4 = dt.Rows[i][4].ToString();
                    string s5 = dt.Rows[i][5].ToString();
                    string s6 = dt.Rows[i][6].ToString();
                    string s7 = dt.Rows[i][7].ToString();
                    string s8 = dt.Rows[i][8].ToString();
                    string s9 = dt.Rows[i][9].ToString();
                    double d1, d2, d3, d4, d6, d7;
                    double.TryParse(s1, out d1);
                    double.TryParse(s2, out d2);
                    double.TryParse(s3, out d3);
                    double.TryParse(s4, out d4);
                    double.TryParse(s6, out d6);
                    double.TryParse(s7, out d7);
                    bool isIndoor;
                    if (s9 == "0")
                    {
                        isIndoor = true;
                    }
                    else
                    {
                        isIndoor = false;
                    }
                    if (s0 == name)
                    {
                        EquipParam ep = new EquipParam()
                        {
                            m_width = d1,
                            m_deep = d2,
                            m_columnCount = (int)d3,
                            m_tierCount = (int)d4,
                            m_name = s0,
                            m_number = s5,
                            m_carLength = d6,
                            m_carWidth = d7,
                            m_type = s8,
                            m_isIndoor = isIndoor
                        };
                        Setting._dataBag.m_equipParams.Add(ep);
                        break;
                    }
                }
            }
            this.Close();
        }

        private void checkB1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkB1.Checked)
            {
                dataGridView1.Rows[0].Cells[1].Value = true;
                dataGridView1.Rows[6].Cells[2].Value = true;
                dataGridView1.Rows[6].Cells[3].Value = true;
                dataGridView1.Rows[10].Cells[3].Value = true;
                dataGridView1.Rows[10].Cells[5].Value = true;
                dataGridView1.Rows[12].Cells[3].Value = true;
                dataGridView1.Rows[12].Cells[5].Value = true;
            }
            if (!checkB1.Checked)
            {
                dataGridView1.Rows[0].Cells[1].Value = false;
                dataGridView1.Rows[6].Cells[2].Value = false;
                dataGridView1.Rows[6].Cells[3].Value = false;
                dataGridView1.Rows[10].Cells[3].Value = false;
                dataGridView1.Rows[10].Cells[5].Value = false;
                dataGridView1.Rows[12].Cells[3].Value = false;
                dataGridView1.Rows[12].Cells[5].Value = false;
            }
        }

        private void tb_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsNumber(e.KeyChar)) && e.KeyChar != (char)8 && e.KeyChar != (char)46)
            {
                e.Handled = true;
            }
            else
            {
                if (e.KeyChar == (char)46)
                {
                    if (tb2.Text.Length <= 0)
                    {
                        e.Handled = true;
                    }
                    else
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

        private void tb1_Enter(object sender, EventArgs e)
        {
            if (tb1.Text == DataBag.m_equipToWall.ToString())
            {
                tb1.Clear();
                tb1.ForeColor = Color.Black;
            }
        }

        private void tb1_SetDefaultText()
        {
            tb1.Text = DataBag.m_equipToWall.ToString();
            tb1.ForeColor = Color.Gray;
        }
        private void tb2_SetDefaultText()
        {
            tb2.Text = DataBag.m_equipToEquip.ToString();
            tb2.ForeColor = Color.Gray;
        }

        private void tb2_Enter(object sender, EventArgs e)
        {
            if (tb2.Text == DataBag.m_equipToEquip.ToString())
            {
                tb2.Clear();
                tb2.ForeColor = Color.Black;
            }
        }

    }
}
