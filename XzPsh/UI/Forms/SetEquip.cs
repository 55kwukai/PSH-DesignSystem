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
    public partial class SetEquip : Form
    {
        //存储已勾选的按钮
        private List<RadioButton> _radios = new List<RadioButton>();
        //机型，该窗口的返回值
        public string equipType = null;
        //存储机型的名称，用于赋值给equipType
        public List<string> _texts = new List<string>();
        //判断用户是否只导入一种机型
        public bool isSingleEquip = false;

        public SetEquip()
        {
            InitializeComponent();
            List<bool> bools = GetBoolsFrom();
            List<string> equips = new List<string>();
            for (int i = 0; i < bools.Count; i++)
            {
                if (bools[i])
                {
                    Type typ = typeof(EquipEnum.EquipType);
                    string equip = typ.GetEnumName(i);
                    equips.Add(equip);
                }
            }

            if (equips.Count == 1)
            {
                //导入一个机型
                equipType = FindEquip(equips[0]);
                isSingleEquip = true;
            }

            //如果包含多个设备，则需要添加按钮给用户进行选择
            if (equips.Count > 1)
            {
                for (int i = 0; i < equips.Count; i++)
                {
                    RadioButton radioButton = new RadioButton();
                    string text = FindEquip(equips[i]);
                    _texts.Add(text);
                    Point loc;
                    if (i == 0)
                    {
                        loc = new Point(250, 150);
                    }
                    else if (i == 1)
                    {
                        loc = new Point(250, 230);
                    }
                    else if (i == 2)
                    {
                        loc = new Point(450, 150);
                    }
                    else
                    {
                        loc = new Point(450, 230);
                    }
                    AddBt(equips[i], loc, radioButton);
                    _radios.Add(radioButton);
                }
            }

            //如果用户导入了2种机型及以上，弹出窗口
            if (!isSingleEquip)
            {
                ShowDialog();
            }
        }


        private void SetEquip_Load(object sender, EventArgs e)
        {

        }

        private void bt1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < _radios.Count; i++)
            {
                if (_radios[i].Checked)
                {
                    equipType = _texts[i];
                    break;
                }
            }
            this.Close();
        }


        public void AddBt(string text, Point loc, RadioButton radioBt)
        {
            this.Controls.Add(radioBt);
            radioBt.Text = text;
            radioBt.Location = loc;
            radioBt.Size = new Size(150, 50);
        }

        public List<bool> GetBoolsFrom()
        {
            ModelSelection msForm = ModelSelection.GetSingle();
            List<bool> bools = new List<bool>();
            bools.Add(msForm.b1);
            bools.Add(msForm.b2);
            bools.Add(msForm.b3);
            bools.Add(msForm.b4);
            bools.Add(msForm.b5);
            bools.Add(msForm.b6);
            bools.Add(msForm.b7);
            return bools;
        }

        public string FindEquip(string s)
        {
            if (s == "PSH2")
            {
                return EquipEnum._A2;
            }
            else if (s == "PSH3")
            {
                return EquipEnum._A3;
            }
            else if (s == "PSH4")
            {
                return EquipEnum._A4;
            }
            else if (s == "PSH5")
            {
                return EquipEnum._A5;
            }
            else if (s == "PSH6")
            {
                return EquipEnum._A6;
            }
            else if (s == "PSH7")
            {
                return EquipEnum._A7;
            }
            else if (s == "PSH8")
            {
                return EquipEnum._A8;
            }
            else if (s == "PSH2_D1")
            {
                return EquipEnum._AA;
            }
            else if (s == "PSH3_D1")
            {
                return EquipEnum._AB;
            }
            else if (s == "PSH4_D2")
            {
                return EquipEnum._AC;
            }
            else if (s == "PSH6_D2")
            {
                return EquipEnum._AE;
            }
            else if (s == "PJS2")
            {
                return EquipEnum._H2;
            }
            else if (s == "PJS3")
            {
                return EquipEnum._H3;
            }
            else
            {
                return null;
            }


        }
    }
}
