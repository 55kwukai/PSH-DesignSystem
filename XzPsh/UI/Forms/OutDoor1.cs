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
    public partial class OutDoor1 : Form
    {

        public OutDoor1()
        {
            InitializeComponent();
            ManualClose = false;
            this.FormClosing += OutDoor1_FormClosing;
        }


        /// <summary>
        /// 定义机型种类
        /// </summary>
        public static string EquipType = null;

        public bool ManualClose { get; set; }

        private bool isProgrammaticClose;


        private void button1_Click(object sender, EventArgs e)
        {
            if (rb1.Checked)
            {
                EquipType = rb1.Text;
            }
            else if (rb2.Checked)
            {
                EquipType = rb2.Text;
            }
            else if (rb3.Checked)
            {
                EquipType = rb3.Text;
            }
            else if (rb4.Checked)
            {
                EquipType = rb4.Text;
            }
            else if (rb5.Checked)
            {
                EquipType = rb5.Text;
            }
            else if (rb6.Checked)
            {
                EquipType = rb6.Text;
            }
            else
            {
                MessageBox.Show("请选择一种机型！");
                return;
            }
            CloseProgrammatically();
        }

        private void OutDoor1_FormClosing(object sender, FormClosingEventArgs e)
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
