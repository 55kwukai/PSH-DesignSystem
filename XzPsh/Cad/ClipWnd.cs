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
    class ClipWnd
    {
        public Polyline m_wndPoly;
        public Line m_dirLine;
        public List<Column> m_columns = new List<Column>();
        public List<Polyline> m_walls = new List<Polyline>();
        public string m_layer = "";
        public bool m_draw = false;
        //当前裁剪窗口内的Cell集合
        public List<Cell> _cellsInWnd = new List<Cell>();
        public bool _autoConnect = false;
        //是否是单独串联、二组串联、三组串联
        public bool _isOneConnect = false;
        public bool _isTwoConnect = false;
        public bool _isThreeConnect = false;
        //重列是否串联
        public bool _repeatedColCon = false;

        public Vector3d GetScanDirection()
        {
            Vector3d downDir = Draw.downDir;
            if (m_layer == LayerEnum.ParkRegionMark_up)
            {
                return new Vector3d(0, 1, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_down)
            {
                return new Vector3d(0, -1, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_left)
            {
                return new Vector3d(-1, 0, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_right)
            {
                return new Vector3d(1, 0, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_upDown)
            {
                return new Vector3d(0, 1, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_leftRight)
            {
                return new Vector3d(1, 0, 0);
            }
            else if (m_layer == LayerEnum.ParkRegionMark_slantDown)
            {
                return downDir;
            }
            else if (m_layer == LayerEnum.ParkRegionMark_slantUp)
            {
                return downDir.Negate();
            }
            return new Vector3d(1, 0, 0);
        }

        /// <summary>
        /// 检测外部 line 是否和 m_wndPoly 存在相交的情况
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public bool CheckIntersection(Line line)
        {
            LineSegment2d cSeg = Converter.Line_to_LineSegment2d(line);
            for (int i = 0; i < m_wndPoly.NumberOfVertices; i++)
            {
                LineSegment2d seg = m_wndPoly.GetLineSegment2dAt(i);
                Point2d[] pts = cSeg.IntersectWith(seg);
                if (pts != null && pts.Length > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取当前裁剪窗口里的 columns
        /// 会比较繁琐，需要遍历多种情况！
        /// </summary>
        public void GetColumns()
        {
            List<Entity> ens = EntityOp.GetEntitiesOnLayer(LayerEnum.Column);
            List<Entity> valid_ens = new List<Entity>();


            foreach (var en in ens)
            {
                if (en is Line)
                {

                }
                else if (en is Polyline)
                {

                }
                else if (en is BlockReference)
                {

                }
                else if (en is Solid)
                {

                }
                else if (en is Hatch)
                {
                    // do nothing
                }

            }

        }

        /// <summary>
        /// 判断裁剪窗口是否是两头出
        /// </summary>
        /// <returns></returns>
        public bool IsTwoHead()
        {
            bool b = false;
            if (m_layer == LayerEnum.ParkRegionMark_leftRight || m_layer == LayerEnum.ParkRegionMark_upDown)
            {
                b = true;
            }
            return b;
        }
    }
}
