using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XzPsh
{
    class EquipEnum
    {
        //定义13种车型
        //public static string _PSH2 = "A2";
        //public static string _PSH3 = "A3";
        //public static string _PSH4 = "A4";
        //public static string _PSH5 = "A5";
        //public static string _PSH6 = "A6";
        //public static string _PSH7 = "A7";
        //public static string _PSH8 = "A8";
        //public static string _PSH2_D1 = "AA";
        //public static string _PSH3_D1 = "AB";
        //public static string _PSH4_D2 = "AC";
        //public static string _PSH6_D2 = "AE";
        //public static string _PJS2 = "H2";
        //public static string _PJS3 = "H3";


        public static string _A2 = "PSH2";
        public static string _A3 = "PSH3";
        public static string _A4 = "PSH4";
        public static string _A5 = "PSH5";
        public static string _A6 = "PSH6";
        public static string _A7 = "PSH7";
        public static string _A8 = "PSH8";
        public static string _AA = "PSH2-D1";
        public static string _AB = "PSH3-D1";
        public static string _AC = "PSH4-D2";
        public static string _AE = "PSH6-D2";
        public static string _H2 = "PJS2";
        public static string _H3 = "PJS3";

        public enum EquipType
        {
            PSH2,
            PSH3,
            PSH2_D1,
            PSH3_D1,
            PSH4_D2,
            PJS2,
            PSH6_D2
        }

    }
}
