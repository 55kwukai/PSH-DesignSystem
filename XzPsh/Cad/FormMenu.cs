using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using ZwSoft.ZwCAD.Windows;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;

namespace XzPsh
{
    class FormMenu
    {
        /// <summary>
        /// 获取单个右键菜单
        /// </summary>
        /// <returns></returns>
        public static FormMenu GetSingle()
        {
            if (Setting.ContextMenu != null)
                return Setting.ContextMenu;
            Setting.ContextMenu = new FormMenu();
            Setting.ContextMenu.AddContextMenu();
            return Setting.ContextMenu;
        }

        /// <summary>
        /// 添加右键菜单命令
        /// </summary>
        public void AddContextMenu()
        {
            ContextMenuExtension ce = new ContextMenuExtension();
            ce.Title = "PSH窗口";
            //
            MenuItem mi1 = new MenuItem("自动串联选择窗口");
            mi1.Click += new EventHandler(mi1_Click);

            //
            MenuItem mi2 = new MenuItem("室内机型尺寸选择窗口");
            mi2.Click += new EventHandler(mi2_Click);
            //
            MenuItem mi3 = new MenuItem("共柱与不共柱选择窗口");
            mi3.Click += new EventHandler(mi3_Click);
            //
            MenuItem mi4 = new MenuItem("机型添加窗口");
            mi4.Click += new EventHandler(mi4_Click);
            //
            MenuItem mi5 = new MenuItem("串联方式选择窗口");
            mi5.Click += new EventHandler(mi5_Click);
            ce.MenuItems.Add(mi1);
            ce.MenuItems.Add(mi2);
            ce.MenuItems.Add(mi3);
            ce.MenuItems.Add(mi4);
            ce.MenuItems.Add(mi5);
            ZwSoft.ZwCAD.ApplicationServices.Application.AddDefaultContextMenuExtension(ce);
        }
        void mi1_Click(object sender, EventArgs e)
        {
            AutoConnect acForm = AutoConnect.GetSingle();
            acForm.ShowDialog();
        }
        void mi2_Click(object sender, EventArgs e)
        {
            var indoorForm = new IndoorChooseEp();
            indoorForm.ShowDialog();
        }
        void mi3_Click(object sender, EventArgs e)
        {
            ChoseForm2 form2 = ChoseForm2.GetSingle();
            form2.ShowDialog();
        }
        void mi4_Click(object sender, EventArgs e)
        {
            ModelSelection selection = ModelSelection.GetSingle();
            selection.ShowDialog();
        }
        void mi5_Click(object sender, EventArgs e)
        {
            ConnectMode cmForm = ConnectMode.GetSingle();
            cmForm.ShowDialog();
        }

    }
}
