using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XzPsh
{
    public partial class Outdoor5 : Form
    {

        public double CarLength;
        public double CarWidth;


        private bool isProgrammaticClose;

        public bool ManualClose;


        public Outdoor5()
        {
            InitializeComponent();
            ManualClose = false;
            this.FormClosing += Outdoor5_FormClosing;
        }


        private void Outdoor5_Load(object sender, EventArgs e)
        {
            //添加7种尺寸车型 包括室内和室外
            this.lbox.Items.Add("长：4700mm  宽：1800mm");
            this.lbox.Items.Add("长：5000mm  宽：1850mm");
            this.lbox.Items.Add("长：5000mm  宽：1900mm");
            this.lbox.Items.Add("长：5200mm  宽：1900mm");
            this.lbox.Items.Add("长：5200mm  宽：2000mm");
            this.lbox.Items.Add("长：5300mm  宽：1900mm");
            this.lbox.Items.Add("长：5300mm  宽：2000mm");
        }

        private void bt_Click(object sender, EventArgs e)
        {
            if (this.lbox.SelectedIndex==-1)
            {
                MessageBox.Show("请选择一个默认车型");
                return;
            }
            var selectItem = this.lbox.SelectedItem.ToString();
            var carL = selectItem.Substring(2, 4);
            var carW = selectItem.Substring(12, 4);
            double.TryParse(carL, out CarLength);
            double.TryParse(carW, out CarWidth);
            CloseProgrammatically();
        }

        public void CloseProgrammatically()
        {
            isProgrammaticClose = true;
            this.Close();
        }

        private void Outdoor5_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}
