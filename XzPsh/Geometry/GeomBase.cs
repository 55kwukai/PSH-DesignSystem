using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;
using ZwSoft.ZwCAD.Geometry;


namespace XzPsh
{
    class GeomBase
    {
        /// <summary>
        /// 获取多段线的所有点
        /// </summary>
        /// <param name="pline">多段线</param>
        /// <returns></returns>
        public Point3dCollection Vertices3d(Polyline pline)
        {
            Point3dCollection pointcol = new Point3dCollection();
            for (int i = 0; i < pline.NumberOfVertices; i++)
            {
                pointcol.Add(pline.GetPoint3dAt(i));
            }
            return pointcol;
        }
        /// <summary>
        /// 创建多段线
        /// </summary>
        /// <param name="db">图形数据库</param>
        /// <param name="pLine">多段线</param>
        /// <param name="pointcol">点集</param>
        public Polyline CreatePolyline(Point3dCollection pointCol)
        {
            Polyline pLine = new Polyline();
            for (int i = 0; i < pointCol.Count; i++)
            {
                //添加多段线的顶点
                pLine.AddVertexAt(i, new Point2d(pointCol[i].X, pointCol[i].Y), 0, 0, 0);

            }
            return pLine;
        }

        /// <summary>
        /// 判断点相等
        /// </summary>
        /// <param name="a">点a</param>
        /// <param name="b">点b</param>
        /// <param name="e">误差</param>
        /// <returns>bool</returns>
        public bool Equalspt(Point3d a, Point3d b, double e)
        {
            if (a.Equals(b))
                return true;
            else if (Math.Abs(a.X - b.X) < e && Math.Abs(a.Y - b.Y) < e)
                return true;
            else
                return false;

        }


        /// <summary>
        /// 根据Equip找到对应的Cell
        /// </summary>
        /// <param name="br">车型</param>
        /// <returns>Cell</returns>
        public Cell EquipFindCell(BlockReference br)
        {
            Cell cell = new Cell();
            double dMax = double.MaxValue;
            if (br != null)
            {
                if (Setting._dataBag.m_cells != null)
                {
                    for (var i = 0; i < Setting._dataBag.m_cells.Count; i++)
                    {
                        double d = br.Position.DistanceTo(Setting._dataBag.m_cells[i].GetCenter());
                        //待完善：找最小的d
                        if (d <= dMax)
                        {
                            dMax = d;
                            cell = Setting._dataBag.m_cells[i];
                        }
                    }
                }
            }
            //针对距离过大的cell pass掉
            if (dMax > DataBag.Equip2Cell)
            {
                cell = new Cell();
            }
            return cell;
        }


        /// <summary>
        /// 三个串联 找中间设备对应的Cell
        /// </summary>
        /// <param name="brPos">中间设备的位置</param>
        /// <returns></returns>
        public Cell EquipFindCell(Point3d brPos)
        {
            var cell = new Cell();
            var dMax = double.MaxValue;
            if (Setting._dataBag.m_cells != null)
            {
                for (int i = 0; i < Setting._dataBag.m_cells.Count; i++)
                {
                    double d = brPos.DistanceTo(Setting._dataBag.m_cells[i].GetCenter());
                    //待完善：找最小的d
                    if (d <= dMax)
                    {
                        dMax = d;
                        cell = Setting._dataBag.m_cells[i];
                    }
                }
            }
            return cell;
        }


        /// <summary>
        /// 输入一个Equip块，找到块对应的串联关系
        /// </summary>
        /// <param name="br">Equip块</param>
        /// <returns>块形式的串联关系</returns>
        public BlockReference EquipFindConnect(BlockReference br)
        {
            double dMax = double.MaxValue;
            List<Entity> connects = EntityOp.GetEntitiesOnLayerLike("_ParkArea");
            BlockReference nearConnect = null;
            foreach (var item in connects.Where(x => x is BlockReference))
            {
                BlockReference connect = item as BlockReference;
                double d = br.Position.DistanceTo(connect.Position);
                if (d < dMax)
                {
                    dMax = d;
                    nearConnect = connect;
                }
            }
            //防止过大，删掉其他设备的串联关系       ****待讨论
            if (dMax > 5400)
            {
                nearConnect = null;
            }
            return nearConnect;
        }


        /// <summary>
        /// 根据串联关系找到对应的一个Cell
        /// </summary>
        /// <param name="connect">串联块</param>
        /// <param name="equips">Equip块</param>
        /// <returns></returns>
        public Cell ConnectFindCell(Entity connect, List<Entity> equips)
        {
            double dMax = double.MaxValue;
            Cell cell = new Cell();
            foreach (var item in equips.Where(x => x is BlockReference))
            {
                BlockReference equip = item as BlockReference;
                double d=0;
                if (connect is BlockReference br)
                {
                    d = br.Position.DistanceTo(equip.Position);
                }
                else
                {
                    var mText = connect as MText;
                    d = mText.Location.DistanceTo(equip.Position);
                }
                if (d < dMax)
                {
                    dMax = d;
                    cell = EquipFindCell(equip);
                }
            }
            return cell;
        }


        /// <summary>
        /// 两个直线列表求交集
        /// </summary>
        /// <param name="listLine">表1</param>
        /// <param name="lineGroup">表2</param>
        /// <returns></returns>
        public bool JudgeContains(List<Line> listLine, List<Line> lineGroup)
        {
            bool b = false;
            for (int i = 0; i < lineGroup.Count; i++)
            {
                b = listLine.Contains(lineGroup[i]);
                if (b)
                {
                    break;
                }
            }
            return b;
        }

        /// <summary>
        /// 获取三个点中的中间点
        /// </summary>
        /// <param name="a">点a</param>
        /// <param name="b">点b</param>
        /// <param name="c">点c</param>
        /// <returns>中间点</returns>
        public Point3d GetMiddlePoint(Point3d a, Point3d b, Point3d c)
        {
            //分别从每个点做出到另外两点的向量
            Vector3d v1 = a.GetVectorTo(b);
            Vector3d v2 = a.GetVectorTo(c);
            Vector3d v3 = b.GetVectorTo(a);
            Vector3d v4 = b.GetVectorTo(c);
            Vector3d v5 = c.GetVectorTo(a);
            Vector3d v6 = c.GetVectorTo(b);
            //点积小于0，则该点位于其余两点中间
            if (v1.DotProduct(v2) < 0)
            {
                return a;
            }
            if (v3.DotProduct(v4) < 0)
            {
                return b;
            }
            if (v5.DotProduct(v6) < 0)
            {
                return c;
            }
            return new Point3d();

        }

        /// <summary>
        /// 根据前后两个设备，找出两设备中间的Cell
        /// </summary>
        /// <param name="lastBr"></param>
        /// <param name="nextBr"></param>
        /// <returns>Cell</returns>
        public Cell FindMiddleCell(BlockReference lastBr, BlockReference nextBr)
        {
            //定义中间Cell为空
            Cell middleCell = null;
            //创建一条始末点为两个块基点的直线
            Line line = new Line(lastBr.Position, nextBr.Position);
            //已画出设备的所有Cell
            List<Cell> allCells = Setting._dataBag.m_cells;
            foreach (var cell in allCells)
            {
                //获取每个Cell对应的Polyline
                Polyline poly = cell.GetPolyline();
                //将polyline转为直线组合
                List<Line> lines = Converter.Poly_to_Lines(poly);
                //求交点
                List<Point2d> interPts = GeomAlgo.IntersectLineLines(line, lines);
                //交点为2个，则说明此Cell位于中间
                if (interPts.Count == 2)
                {
                    middleCell = cell;
                    break;
                }
            }
            return middleCell;
        }


        /// <summary>
        /// 用于室外机型：串联块寻找对应的设备
        /// </summary>
        /// <returns></returns>
        public EquipParam ConnectFindEp(Entity connect, List<Entity> equips)
        {
            var ep = new EquipParam();
            if (equips.Count == 0) return ep;
            double maxV = double.MaxValue;
            BlockReference SpecificEquip = null;
            //找出距离最小的Equip
            foreach (var item in equips.Where(x=>x is BlockReference))
            {
                var equip = item as BlockReference;
                double dis = 0;
                if (connect is BlockReference br)
                {
                    dis = equip.Position.DistanceTo(br.Position);
                }
                else if (connect is MText mText)
                {
                    dis = equip.Position.DistanceTo(mText.Location);
                }
                if (dis < maxV)
                {
                    maxV = dis;
                    SpecificEquip = equip;
                }
            }
            foreach (var outdoorEp in Setting.OutdoorEps)
            {
                if (outdoorEp.m_name == SpecificEquip.Name)
                {
                    ep = outdoorEp;
                    break;
                }
            }
            if (maxV < ep.m_deep) return ep;
            return new EquipParam();
        }

    }
}


