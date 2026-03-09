using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    public partial class Outdoor3 : Form
    {

        public Outdoor3()
        {
            InitializeComponent();
            ManualClose = false;
            this.FormClosing += Outdoor3_FormClosing;
        }

        /// <summary>
        /// 出口方向的方向向量
        /// </summary>
        public static Vector3d dir;

        private bool isProgrammaticClose;

        public bool ManualClose;

        private void bt1_Click(object sender, EventArgs e)
        {
            if (rb1.Checked)
            {
                dir = new Vector3d(0, 1, 0);
            }
            else if (rb2.Checked)
            {
                dir = new Vector3d(0, -1, 0);
            }
            else if (rb3.Checked)
            {
                dir = new Vector3d(-1, 0, 0);
            }
            else if (rb4.Checked)
            {
                dir = new Vector3d(1, 0, 0);
            }
            else
            {
                this.Hide();
                dir = EntityOp.GetLineDirection();
            }
            CloseProgrammatically();
        }

        private void Outdoor3_FormClosing(object sender, FormClosingEventArgs e)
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
