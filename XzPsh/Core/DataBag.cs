using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using System.Data;

// 把所有的全局数据都放在这个类里，以静态数据的方式存储，在 DLL 的初始化函数里初始
// Created on 20220220 By LZW

namespace XzPsh
{
    class DataBag
    {
        //室内机型设备参数集合
        public List<EquipParam> m_equipParams = new List<EquipParam>();
        public Dictionary<string, ObjectId> m_blockDic = new Dictionary<string, ObjectId>();
        //已绘制出车位的所有Cell
        public List<Cell> m_cells = new List<Cell>();
        //串联方式选择窗口
        public ConnectMode _cmForm = null;
        //为了输入到Excel表中的设备块
        public List<string> _assembleEquip;
        //每种车型及对应提供的车位个数
        public Dictionary<string, int> _carTypeCount = new Dictionary<string, int>();
        //存储"已添加机型"对应的所有csv表地址
        public List<string> CsvFileDirs = new List<string>();
        //存储机型添加窗口
        public ModelSelection _selectForm = null;
        //是否选择自动串联窗口
        public AutoConnect _acForm = null;
        //添加不同尺寸车型窗口
        public AddEquip _addEq = null;
        //共柱与否选择窗口
        public ChoseForm2 _form2 = null;
        //声明find对象
        public FindAdsRegion fr = null;
        //Excel区位对照表中可供用户修改的参数


        //参数修改界面
        public ParamCorrect _paramForm = null;


        /// <summary>
        /// Excel里的默认车高
        /// </summary>
        public static double CarHeight = 1550;

        /// <summary>
        /// Excel里的默认载重
        /// </summary>
        public static double CarWeight = 2;

        /// <summary>
        /// Excel里的默认边梁宽度
        /// </summary>
        public static double BeamWidth = 180;

        /// <summary>
        /// Excel里的默认车板内径
        /// </summary>
        public static double Radius = 2010;




        //设定机型摆放靠墙间距
        public static double m_equipToWall = 250;
        //设定机型之间摆放间距
        public static double m_equipToEquip = 350;

        /// <summary>
        /// 设定串联块文字距离车位中心点的距离
        /// </summary>
        public static double Connect2CarDis = 4500;

        //定义两个窗口及默认序号
        public static string m_equipNumber1 = "01";
        public static ChoseForm1 _form1 = null;
        public static string m_equipNumber2 = "03";
        public static ChoseForm3 _form3 = null;

        //箭头长度
        public static double arrowLen = 3000.0;

        //Equip找对应Cell的最大距离
        public static double Equip2Cell = 5000;

        /// <summary>
        /// 室外默认车长
        /// </summary>
        public static double OutdoorCarL=0;
        /// <summary>
        /// 室外默认车宽
        /// </summary>
        public static double OutdoorCarW=0;

        /// <summary>
        /// 室内默认车长
        /// </summary>
        public static double IndoorCarL;
        /// <summary>
        /// 室内默认车宽
        /// </summary>
        public static double IndoorCarW;



    }
}
