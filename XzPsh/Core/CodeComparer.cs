using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    class CodeComparer : IComparer<Point3d>
    {
        /// <summary>
        /// 设置比较函数（继承于IComparer），将点坐标从左到右、从上到下排序
        /// </summary>
        /// <param name="a">点a</param>
        /// <param name="b">点b</param>
        /// <returns>int</returns>
        public int Compare(Point3d a, Point3d b)
        {
            //先比较Y轴，Y越大越在前面
            if ((Math.Floor(a.Y)).CompareTo(Math.Floor(b.Y)) != 0)
            {
                return -(Math.Floor(a.Y)).CompareTo(Math.Floor(b.Y));
            }
            //再比较X轴，X越小越在前面
            else if ((Math.Floor(a.X)).CompareTo(Math.Floor(b.X)) != 0)
            {
                return (Math.Floor(a.X)).CompareTo(Math.Floor(b.X));
            }
            //重合为0
            else
            {
                return 0;
            }
        }




}
}
