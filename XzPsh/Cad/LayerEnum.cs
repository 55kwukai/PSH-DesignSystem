using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XzPsh
{
    class LayerEnum
    {
        static public string ParkRegionMark = "_ParkRegionMark";   // 标记层，人为在图纸上圈出的停车区域，封闭矩形和直线，直线表示车库出口方向
        static public string ParkRegionMark_up = "_ParkRegionMark_up";
        static public string ParkRegionMark_down = "_ParkRegionMark_down";
        static public string ParkRegionMark_left = "_ParkRegionMark_left";
        static public string ParkRegionMark_right = "_ParkRegionMark_right";
        static public string ParkRegionMark_upDown = "_ParkRegionMark_upDown";
        static public string ParkRegionMark_leftRight = "_ParkRegionMark_leftRight";
        static public string ParkRegionArrow = "_ParkRegionArrow";
        static public string ParkRegionMark_slantDown = "_ParkRegionMark_slantDown";
        static public string ParkRegionMark_slantUp = "_ParkRegionMark_slantUp";
        //将单独串联与两两串联的串联关系分别放在以下两个图层中
        static public string ParkArea1 = "_ParkArea1";
        //不增加车位的串联关系
        static public string ParkArea2 = "_ParkArea2";
        //两个设备串联后增加车位的串联关系
        static public string ParkArea2Add = "_ParkArea2Add";
        //不增加车位的串联关系
        static public string ParkArea3 = "_ParkArea3";
        //三个设备串联后增加车位的串联关系
        static public string ParkArea3Add = "_ParkArea3Add";
        //存放电源引入点的图层
        static public string Power = "_Power";
        //存放统计表
        static public string StaTable = "_statable";
        //存放通道距离尺寸标注与不合适的车型
        static public string SymbolAndDim = "_SymbolAndDim";

        static public string ParkRegion = "_ParkRegion";
        static public string CarPathMark = "_CarPathMark";
        static public string Column = "COLUMN";
        static public string Wall = "WALL";
        static public string Dote = "DOTE";




        //室外PSH所用图层
        public static string OutdoorLeft = "_LeftExit";
        public static string OutdoorRight = "_RightExit";
        public static string OutdoorUp = "_UpExit";
        public static string OutdoorDown = "_DownExit";
        public static string OutdoorSlantDown = "_SlantDownExit";
        public static string OutdoorSlantUp = "_SlantUpExit";

        /// <summary>
        /// 室外停车区域
        /// </summary>
        public static string OutdoorCar = "OutdoorCarRegion";
        /// <summary>
        /// 室外：串联关系存储图层
        /// </summary>
        public static string OutdoorConnect = "OutdoorConnect";



    }
}
