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
    public partial class ReplaceForm : Form
    {
        public ReplaceForm()
        {
            InitializeComponent();
        }

        public bool isRightName = false;
        public string _subname = null;

        private void ReplaceForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }


        private void bT1_Click(object sender, EventArgs e)
        {
            string length = tb1.Text;
            string width = tb2.Text;
            string s = string.Concat(length, width);
            //当车长和车宽及总长度分别满足要求时
            if (s.Length == 8&&length.Length==4&&width.Length==4)
            {
                foreach (var item in Setting._dataBag.m_equipParams)
                {
                    if (item.m_name.Contains(s))
                    {
                        _subname = s;
                        isRightName = true;
                        break;
                    }
                }
            }
            if (_subname == null)
            {
                MessageBox.Show("当前车型未添加到图纸中");
            }
            this.Close();
        }

    }
}
