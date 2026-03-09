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
    public partial class ModelSelection : Form
    {
        public ModelSelection()
        {
            InitializeComponent();
        }

        public bool b1 = false;
        public bool b2 = false;
        public bool b3 = false;
        public bool b4 = false;
        public bool b5 = false;
        public bool b6 = false;
        public bool b7 = false;


        /// <summary>
        /// 获取单个窗口
        /// </summary>
        /// <returns></returns>
        public static ModelSelection GetSingle()
        {
            if (Setting._dataBag._selectForm == null)
            {
                Setting._dataBag._selectForm = new ModelSelection();
            }
            return Setting._dataBag._selectForm;
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            //仅当用户点击确认按钮时：清空室内机型列表，重新按照选择进行加载
            Setting._dataBag.m_equipParams.Clear();
            Setting._dataBag.CsvFileDirs.Clear();
            if (b1)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH2\\");
            }
            if (b2)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH3\\");
            }
            if (b3)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH2-D1\\");
            }
            if (b4)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH3-D1\\");
            }
            if (b5)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH4-D2\\");
            }
            if (b6)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PJS2\\");
            }
            if (b7)
            {
                Setting._dataBag.CsvFileDirs.Add(Setting.DwgFileDir + "PSH6-D2\\");
            }
            this.Close();
            //根据上述选择，加载室内机型
            PlugInApplication.LoadIndoorEquip();
        }

        private void A2_CheckedChanged(object sender, EventArgs e)
        {
            if (A2.CheckState == CheckState.Checked)
            {
                b1 = true;
            }
            else
            {
                b1 = false;
            }
        }

        private void A3_CheckedChanged(object sender, EventArgs e)
        {
            if (A3.CheckState == CheckState.Checked)
            {
                b2 = true;
            }
            else
            {
                b2 = false;
            }
        }


        private void AA_CheckedChanged(object sender, EventArgs e)
        {
            if (AA.CheckState == CheckState.Checked)
            {
                b3 = true;
            }
            else
            {
                b3 = false;
            }
        }

        private void AB_CheckedChanged(object sender, EventArgs e)
        {
            if (AB.CheckState == CheckState.Checked)
            {
                b4 = true;
            }
            else
            {
                b4 = false;
            }
        }

        private void AC_CheckedChanged(object sender, EventArgs e)
        {
            if (AC.CheckState == CheckState.Checked)
            {
                b5 = true;
            }
            else
            {
                b5 = false;
            }
        }

        private void H2_CheckedChanged(object sender, EventArgs e)
        {
            if (H2.CheckState == CheckState.Checked)
            {
                b6 = true;
            }
            else
            {
                b6 = false;
            }
        }


        private void AE_CheckedChanged(object sender, EventArgs e)
        {
            if (AE.CheckState == CheckState.Checked)
            {
                b7 = true;
            }
            else
            {
                b7 = false;
            }
        }
    }
}
