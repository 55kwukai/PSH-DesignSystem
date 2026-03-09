using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    class GeomAlgo
    {
        public static Point3d GetCenter(Point3d p1, Point3d p2)
        {
            return new Point3d((p1.X + p2.X) / 2.0, (p1.Y + p2.Y) / 2.0, (p1.Z + p2.Z) / 2.0);
        }

        /// <summary>
        /// 计算两条直线（Line类型）的交点（二维点），返回交点数组，可能为 0 个或 1 个交点
        /// </summary>
        /// <param name="line1"></param>
        /// <param name="line2"></param>
        /// <returns></returns>
        public static Point2d[] IntersectLineLine(Line line1, Line line2)
        {
            LineSegment2d seg1 = Converter.Line_to_LineSegment2d(line1);
            LineSegment2d seg2 = Converter.Line_to_LineSegment2d(line2);
            return seg1.IntersectWith(seg2);
        }

        /// <summary>
        /// 判交，直线 和 直线列表是否相交
        /// </summary>
        /// <param name="line"></param>
        /// <param name="lines"></param>
        /// <returns></returns>
        public static bool IsLineLinesIntersect(Line line, List<Line> lines)
        {
            foreach (var ln in lines)
            {
                Point2d[] pts = IntersectLineLine(ln, line);
                if (pts.Length > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 计算 直线 和 直线列表的所有交点
        /// </summary>
        /// <param name="line"></param>
        /// <param name="lines"></param>
        /// <returns></returns>
        public static List<Point2d> IntersectLineLines(Line line, List<Line> lines)
        {
            List<Point2d> pts = new List<Point2d>();
            foreach (var ln in lines)
            {
                Point2d[] ps = IntersectLineLine(line, ln);
                foreach (var p in ps)
                {
                    pts.Add(p);
                }
            }
            return pts;
        }

        public static double GetDistanceOfParallelLines(Line line1, Line line2)
        {
            LineSegment2d seg1 = Converter.Line_to_LineSegment2d(line1);
            LineSegment2d seg2 = Converter.Line_to_LineSegment2d(line2);
            return seg1.GetDistanceTo(seg2);
        }
        /// <summary>
        /// 判断点p是否在四边形内
        /// </summary>
        /// <param name="p">点p</param>
        /// <param name="quadrangle">四边形多段线</param>
        /// <returns>bool</returns>
        public static bool IsInQuadrangle(Point3d p, Polyline quadrangle)
        {
            bool b = false;
            GeomBase gb = new GeomBase();
            Point3dCollection pointCol = gb.Vertices3d(quadrangle);
            if (pointCol.Count!=5&&pointCol.Count!=4)
            {
                return b;
            }
            double dTriangle = TriangleArea(p, pointCol[0], pointCol[1])
                + TriangleArea(p, pointCol[1], pointCol[2])
                + TriangleArea(p, pointCol[2], pointCol[3])
                + TriangleArea(p, pointCol[3], pointCol[4]);
            double dQuadrangle = TriangleArea(pointCol[0], pointCol[1], pointCol[3])
                + TriangleArea(pointCol[1], pointCol[2], pointCol[3]);
            if (Math.Abs(dTriangle-dQuadrangle) < 1e-3)
            {
                b = true;
            }
            return b;
        }
        /// <summary>
        /// 根据三个点求三角形面积
        /// </summary>
        /// <param name="a">点a</param>
        /// <param name="b">点b</param>
        /// <param name="c">点c</param>
        /// <returns></returns>
        public static double TriangleArea(Point3d a, Point3d b, Point3d c)
        {
            double result = Math.Abs((a.X * b.Y + b.X * c.Y + c.X * a.Y - b.X * a.Y - c.X * b.Y - a.X * c.Y) / 2.0D);
            return result;
        }
        /// <summary>
        /// 获取点集中距离点P最近的点
        /// </summary>
        /// <param name="p2ds">点集</param>
        /// <param name="p">点P</param>
        /// <returns>点集中最近的点</returns>
        public static Point2d GetNearPoint(List<Point2d> p2ds,Point3d p)
        {
            double dMax = double.MaxValue;
            Point2d nearPt = new Point2d();
            for (int i = 0; i < p2ds.Count; i++)
            {
                double d1 = p2ds[i].GetDistanceTo(Converter.Point3d_to_Point2d(p));
                if (d1 < dMax)
                {
                    dMax = d1;
                    nearPt = p2ds[i];
                }
            }
            return nearPt;
        }

        /// <summary>
        /// 求矩形多段线的中心点
        /// </summary>
        /// <param name="rec">矩形多段线</param>
        /// <returns>中心点</returns>
        public static Point3d GetRecCenter(Polyline rec)
        {
            return GetCenter(rec.GetPoint3dAt(0), rec.GetPoint3dAt(2));
        }


    }
}
