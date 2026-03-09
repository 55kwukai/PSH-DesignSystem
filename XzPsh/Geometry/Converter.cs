/* 2021-08-30 Created by Lin
 * 提供一些几何元素的转化函数，如将三维点转化为二维点等。
 * 
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;

namespace XzPsh
{
    class Converter
    {
        static public Point2d Point3d_to_Point2d(Point3d p3d)
        {
            Point2d p2d = new Point2d(p3d.X, p3d.Y);
            return p2d;
        }

        static public Point3d Point2d_to_Point3d(Point2d p2d)
        {
            Point3d p3d = new Point3d(p2d.X, p2d.Y, 0);
            return p3d;
        }

        static public LineSegment2d Line_to_LineSegment2d(Line line)
        {
            LineSegment2d seg = new LineSegment2d(Point3d_to_Point2d(line.StartPoint), Point3d_to_Point2d(line.EndPoint));
            return seg;
        }

        /// <summary>
        /// 将直线转化成Polyline
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        static public Polyline Line_to_Polyline(Line line)
        {
            Polyline poly = new Polyline();
            poly.AddVertexAt(0, Point3d_to_Point2d(line.StartPoint), 0, 0, 0);
            poly.AddVertexAt(1, Point3d_to_Point2d(line.EndPoint), 0, 0, 0);
            return poly;
        }

        static public SPolyline Poly_to_SPoly(Polyline poly)
        {
            SPolyline sPoly = new SPolyline();
            for (int i = 0; i < poly.NumberOfVertices; i++)
            {
                Point3d pt = poly.GetPoint3dAt(i);
                sPoly.m_pts.Add(pt);
            }
            return sPoly;
        }

        static public List<SPolyline> Polys_to_SPolys(List<Polyline> polys)
        {
            List<SPolyline> sPolys = new List<SPolyline>();
            for (int i = 0; i < polys.Count; i++)
            {
                sPolys.Add(Poly_to_SPoly(polys[i]));
            }
            return sPolys;
        }

        static public SPolyline Solid_to_SPoly(Solid solid)
        {
            SPolyline poly = new SPolyline();
            poly.m_pts.Add(solid.GetPointAt(0));
            poly.m_pts.Add(solid.GetPointAt(1));
            poly.m_pts.Add(solid.GetPointAt(3));
            poly.m_pts.Add(solid.GetPointAt(2));
            return poly;
        }

        static public List<SPolyline> Solids_to_SPolys(List<Solid> solids)
        {
            List<SPolyline> sPolys = new List<SPolyline>();
            for (int i = 0; i < solids.Count; i++)
            {
                sPolys.Add(Solid_to_SPoly(solids[i]));
            }
            return sPolys;
        }

        /// <summary>
        /// 将实体转为直线形式
        /// </summary>
        /// <param name="ens">实体集合</param>
        /// <returns></returns>
        static public List<Line> Entities_to_Lines(List<Entity> ens)
        {
            List<Line> lines = new List<Line>();
            foreach (var item in ens)
            {
                if (item is Line)
                {
                    lines.Add(item as Line);
                }
                else if (item is Polyline poly)
                {
                    for (int i = 0; i < poly.NumberOfVertices; i++)
                    {
                        Point3d pt1 = poly.GetPoint3dAt(i);
                        Point3d pt2;
                        if (i == poly.NumberOfVertices - 1)
                        {
                            pt2 = poly.GetPoint3dAt(0);
                        }
                        else
                        {
                            pt2 = poly.GetPoint3dAt(i + 1);
                        }
                        Line line = new Line(pt1, pt2);
                        lines.Add(line);
                    }
                }
                else if (item is Solid solid)
                {
                    lines.Add(new Line(solid.GetPointAt(0), solid.GetPointAt(1)));
                    lines.Add(new Line(solid.GetPointAt(1), solid.GetPointAt(3)));
                    lines.Add(new Line(solid.GetPointAt(3), solid.GetPointAt(2)));
                    lines.Add(new Line(solid.GetPointAt(2), solid.GetPointAt(0)));
                }
                else if (item is Circle circle)
                {
                    //定义圆的外接矩形
                    var p1 = circle.Center.Subtract(Vector3d.XAxis.MultiplyBy(circle.Radius)).Add(Vector3d.YAxis.MultiplyBy(circle.Radius));
                    var p2 = p1.Add(Vector3d.XAxis.MultiplyBy(2*circle.Radius));
                    var p3 = p2.Subtract(Vector3d.YAxis.MultiplyBy(2 * circle.Radius));
                    var p4 = p3.Subtract(Vector3d.XAxis.MultiplyBy(2 * circle.Radius));
                    lines.Add(new Line(p1,p2));
                    lines.Add(new Line(p2,p3));
                    lines.Add(new Line(p3,p4));
                    lines.Add(new Line(p4,p1));
                }
            }
            return lines;
        }

        /// <summary>
        /// 将实体转化为多段线 SPolyline 列表
        /// </summary>
        /// <param name="ens"></param>
        /// <returns></returns>
        static public List<SPolyline> Entities_to_SPolys(List<Entity> ens)
        {
            List<SPolyline> sPolys = new List<SPolyline>();
            foreach (var en in ens)
            {
                if (en is Line)
                {
                    Line ln = en as Line;
                    SPolyline poly = new SPolyline();
                    poly.m_pts.Add(ln.StartPoint);
                    poly.m_pts.Add(ln.EndPoint);
                    sPolys.Add(poly);
                }
                else if (en is Polyline)
                {
                    SPolyline sPoly = Poly_to_SPoly(en as Polyline);
                    sPolys.Add(sPoly);
                }
                else if (en is Solid)
                {
                    SPolyline sPoly = Solid_to_SPoly(en as Solid);
                    sPolys.Add(sPoly);
                }
                else if (en is BlockReference)
                {
                    // to be added...
                }
            }
            return sPolys;
        }

        /// <summary>
        /// 从给定的实体中提取多边形轮廓，如果是直线，也将直线转化成多边形保存
        /// </summary>
        /// <param name="ens"></param>
        /// <returns></returns>
        static public List<Polyline> Entities_to_Polys(List<Entity> ens)
        {
            List<Polyline> polys = new List<Polyline>();
            foreach (var en in ens)
            {
                if (en is Line)
                {
                    polys.Add(Line_to_Polyline(en as Line));
                }
                else if (en is Polyline)
                {
                    polys.Add(en as Polyline);
                }
                else if (en is BlockReference)
                {

                }
                else if (en is Solid)
                {

                }
                else if (en is Hatch)
                {

                }
            }

            return null;
        }

        /// <summary>
        /// 将多段线转为直线组合
        /// </summary>
        /// <param name="poly">多段线</param>
        /// <returns>直线集合</returns>
        public static List<Line> Poly_to_Lines(Polyline poly)
        {
            List<Line> lines = new List<Line>();
            Line line;
            for (int i = 0; i < 4; i++)
            {
                if (i == 3)
                {
                    line = new Line(poly.GetPoint3dAt(i), poly.GetPoint3dAt(0));
                }
                else
                {
                    line = new Line(poly.GetPoint3dAt(i), poly.GetPoint3dAt(i + 1));
                }
                lines.Add(line);
            }
            return lines;

        }

        /// <summary>
        /// 单个块炸开转实体集合
        /// </summary>
        /// <param name="br">块参照</param>
        /// <returns></returns>
        public static List<Entity> Block_to_Entities(Entity br)
        {
            var ens = new List<Entity>();
            var dbObjects = new DBObjectCollection();
            if (!(br is BlockReference)) return ens;
            //块炸开————异常捕捉
            try
            {
                br.Explode(dbObjects);
                foreach (DBObject dbObject in dbObjects)
                {
                    if (dbObject is not Entity ent) continue;
                    //块参照
                    if (ent is BlockReference)
                    {
                        //递归炸开所有的块
                        ens.AddRange(Block_to_Entities(dbObject as BlockReference));
                    }
                    //非块参照的其他实体
                    else
                    {
                        ens.Add(ent);
                    }
                }
            }
            catch(ZwSoft.ZwCAD.Runtime.Exception e)
            {
                var ed = CadEnv.GetEditor();
                ed.WriteMessage(e.ToString());

            }
            return ens;
        }

        /// <summary>
        /// 将块炸开转化为其他实体
        /// </summary>
        /// <param name="brs">块集合</param>
        /// <returns></returns>
        public static List<Entity> Blocks_to_Entities(List<Entity> brs)
        {
            var ens = new List<Entity>();
            foreach (var br in brs)
            {
                ens.AddRange(Block_to_Entities(br));
            }

            return ens;
        }
    }
}
