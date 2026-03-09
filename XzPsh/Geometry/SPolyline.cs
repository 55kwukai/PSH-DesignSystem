// Simple Polyline

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    class SPolyline
    {
        public static double err = 1.0e-4;
        public List<Point3d> m_pts = new List<Point3d>();
        public void Add(Point3d pt3d)
        {
            m_pts.Add(pt3d);
        }

        public Point3d StartPoint()
        {
            return m_pts[0];
        }

        public Point3d EndPoint()
        {
            return m_pts[m_pts.Count - 1];
        }

        public BoundingBox GetBoundingBox()
        {
            BoundingBox bbx = new BoundingBox();
            foreach (var pt in m_pts)
            {
                if (pt.X < bbx.m_xMin)
                {
                    bbx.m_xMin = pt.X;
                }
                if (pt.X > bbx.m_xMax)
                {
                    bbx.m_xMax = pt.X;
                }
                if (pt.Y < bbx.m_yMin)
                {
                    bbx.m_yMin = pt.Y;
                }
                if (pt.Y > bbx.m_yMax)
                {
                    bbx.m_yMax = pt.Y;
                }
            }
            return bbx;
        }

        public bool Append(Line line)
        {
            int sz = m_pts.Count;
            if (sz == 0)
            {
                m_pts.Add(line.StartPoint);
                m_pts.Add(line.EndPoint);
                return true;
            }
            else
            {
                if (m_pts[sz - 1].DistanceTo(line.StartPoint) < err)
                {
                    m_pts.Add(line.EndPoint);
                    return true;
                }
                else if (m_pts[sz - 1].DistanceTo(line.EndPoint) < err)
                {
                    m_pts.Add(line.StartPoint);
                    return true;
                }
                else if (m_pts[0].DistanceTo(line.StartPoint) < err)
                {
                    m_pts.Insert(0, line.EndPoint);
                    return true;
                }
                else if (m_pts[0].DistanceTo(line.EndPoint) < err)
                {
                    m_pts.Insert(0, line.StartPoint);
                    return true;
                }
                return false;
            }
        }

        public bool IsClosed()
        {
            if (m_pts.Count >= 2)
            {
                if (m_pts[0].DistanceTo(m_pts[m_pts.Count - 1]) < err)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取多段线中点
        /// </summary>
        /// <returns>Point3d</returns>
        public Point3d GetMidpoint()
        {
            Point3d p1 = m_pts[0];
            Point3d p2;
            if (m_pts.Count < 3)
            {
                p2 = m_pts[1];
            }
            else
            {
                p2 = m_pts[2];
            }
            Point3d position = new Point3d((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2, 0);
            return position;
        }

        /// <summary>
        /// 判断多段线是否为四边形
        /// </summary>
        /// <returns></returns>
        public bool IsQuad()
        {
            bool rtn = false;
            if ((m_pts.Count == 4 || m_pts.Count == 5))
            {
                //if (m_pts[0].DistanceTo(m_pts[m_pts.Count - 1]) < err)
                //{
                //Point3d p1 = m_pts[0];
                //Point3d p2 = m_pts[1];
                //Point3d p3 = m_pts[2];
                //Point3d p4 = m_pts[3];
                //Vector2d vp1p2 = p1.GetVectorTo(p2).Convert2d(new Plane(Point3d.Origin, Vector3d.ZAxis));
                //Vector2d vp2p3 = p2.GetVectorTo(p3).Convert2d(new Plane(Point3d.Origin, Vector3d.ZAxis));
                //Vector2d vp3p4 = p3.GetVectorTo(p4).Convert2d(new Plane(Point3d.Origin, Vector3d.ZAxis));
                //Vector2d vp4p1 = p4.GetVectorTo(p1).Convert2d(new Plane(Point3d.Origin, Vector3d.ZAxis));
                //bool b1 = Math.Abs(vp1p2.Length - vp3p4.Length) <= 1e-8 && Math.Abs(vp2p3.Length - vp4p1.Length) <= 1e-8;
                //bool b2 = vp1p2.IsParallelTo(vp3p4) && vp2p3.IsParallelTo(vp4p1);
                //bool b3 = vp1p2.IsPerpendicularTo(vp2p3) && vp3p4.IsPerpendicularTo(vp4p1);
                //if (b1 && b2)
                //{
                //    rtn = true;
                //}
                    rtn = true;
                //}
            }
            return rtn;
        }
    }
}
