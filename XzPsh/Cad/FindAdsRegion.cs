/* 2021-08-25 Created by Lin
 * FindAdmissableRegion -> FindAdsRegion
 * 
 * 方法：
 * 1. 用户在CAD图纸上用矩形框标出需要添加车位的区域，并用一根线标出车位出口位置，
 *    矩形和表示方向的线位于同一图层。矩形必须封闭，线开放。
 * 2. 分别裁剪矩形内部的 column 和 wall 图层中的几何元素，裁剪 dote（中心线）图层
 *    中的几何元素。
 * 3. 对每个矩形，分析、建立由四根 column 包围形成的 cell 之间的索引关系。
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
using System.Windows.Forms;
using ZwSoft.ZwCAD.Colors;

namespace XzPsh
{
    class FindAdsRegion
    {
        //每次新增加的裁剪窗口
        public List<ClipWnd> m_clipWnds = new List<ClipWnd>();
        //图纸中所有以line形式存储的Column
        public List<Line> m_columnLines;
        public List<Line> m_wallLines;
        public List<Line> m_doteLines;
        //裁剪窗口内以line形式存储的Column
        public List<Line> m_cLines;
        //裁剪窗口内与墙相交的扫描线
        public List<Line> m_wallScanline;
        public double m_scanInvl = 200.0;
        //此处Cell是否画出车位
        public bool cellIsDraw = false;

        /// <summary>
        /// 类的接口函数
        /// </summary>
        public void Run()
        {
            SetEquip form1 = new SetEquip();
            GeomBase gb = new GeomBase();
            //遍历每个裁剪窗口
            for (int i = 0; i < m_clipWnds.Count; i++)
            {
                List<Line> scanlines = GenerateScanlines(m_clipWnds[i]);
                //foreach (var scanline in scanlines)
                //{
                //    EntityOp.AddEntity(scanline);
                //}
                List<List<Line>> regions = SplitScanlines(scanlines);
                //遍历每个区间
                foreach (var region in regions)
                {
                    //提取Cell
                    Cell cell = ExtractCellFromScanlines(region, m_clipWnds[i].GetScanDirection());
                    //筛选Cell
                    if (cell.GetWidth() < 2000 || cell.GetLength() < 5000)
                    {
                        continue;
                    }

                    cell.m_isTwoHead = m_clipWnds[i].IsTwoHead();
                    //对于出口为两个方向或region内无墙的，把Cell放置在柱子中心
                    cell.isContainWall = gb.JudgeContains(region, m_wallScanline);
                    if (cell.m_isTwoHead || !cell.isContainWall)
                    {
                        if (cell.m_direction == new Vector3d(1, 0, 0) || cell.m_direction == new Vector3d(-1, 0, 0) || cell.m_direction == new Vector3d(0, 1, 0) || cell.m_direction == new Vector3d(0, -1, 0))
                        {
                            cell.PutCell();
                        }
                        //对于斜向车位的操作
                        else
                        {
                            cell.SlantPutCell(GetWndColuCens());
                        }
                    }
                    //cell.DrawCell();
                    cell.DrawEquip(form1.equipType);
                    //一旦有Cell画出车位，则为True
                    if (cell.isDraw)
                    {
                        cellIsDraw = true;
                        Setting._dataBag.m_cells.Add(cell);    //设备绘制成功，添加Cell
                        m_clipWnds[i]._cellsInWnd.Add(cell);   //添加Cell加入到当前裁剪窗口中
                    }
                }
                //自动串联
                EquipOp eo = new EquipOp();
                //当Cell中无设备且该裁剪窗口选择自动串联才执行
                if (m_clipWnds[i]._autoConnect && cellIsDraw)
                {
                    LayerOp.AddLayer_safe(LayerEnum.ParkArea1, 255, 255, 255);
                    LayerOp.AddLayer_safe(LayerEnum.ParkArea2, 255, 255, 255);
                    LayerOp.AddLayer_safe(LayerEnum.ParkArea2Add, 255, 255, 255);
                    eo.AutoConnect(m_clipWnds[i]);
                    //重新赋值
                    cellIsDraw = false;
                }
                //标记该裁剪窗口：已生成扫描线
                EntityOp.ChangeEntColor(m_clipWnds[i].m_wndPoly, Color.FromRgb(0, 255, 0));
            }
        }
        /// <summary>
        /// 获取单个对象
        /// </summary>
        /// <returns></returns>
        public static FindAdsRegion GetSingle()
        {
            if (Setting._dataBag.fr == null)
            {
                Setting._dataBag.fr = new FindAdsRegion();
            }
            return Setting._dataBag.fr;
        }
        /// <summary>
        /// 对 scanlines 进行分区，如果有相邻两条 scanlines 间距大于 m_scanInvl，则新建一个 region
        /// </summary>
        /// <param name="scanLines"></param>
        /// <returns></returns>
        public List<List<Line>> SplitScanlines(List<Line> scanLines)
        {
            List<List<Line>> regions = new List<List<Line>>();
            if (scanLines.Count == 0)
            {
                return regions;
            }

            List<Line> region = new List<Line>();
            regions.Add(region);
            region.Add(scanLines[0]);
            for (int i = 1; i < scanLines.Count; i++)
            {
                double d = GeomAlgo.GetDistanceOfParallelLines(scanLines[i], scanLines[i - 1]);
                //判断当前扫描线与前一条扫描线长度是否相同  
                var existGap = Math.Abs(scanLines[i].Length - scanLines[i - 1].Length) > scanLines[i].Length / 2
                                 && Math.Abs(scanLines[i].Length - scanLines[i - 1].Length) > scanLines[i - 1].Length / 2;
                //2为修正长度 
                if (d > m_scanInvl + 2 || existGap)
                {
                    region = new List<Line>();
                    regions.Add(region);
                }
                region.Add(scanLines[i]);
            }

            // 删掉第一个和最后一个 region    ***不严谨
            //if (regions.Count >= 2)
            //{
            //    regions.RemoveAt(0);
            //    regions.RemoveAt(regions.Count - 1);
            //}

            return regions;
        }

        /// <summary>
        /// 将截交计算后得到的扫描线整理为一个Cell，同时对左右进行扩张  这个函数还有问题
        /// </summary>
        /// <param name="lines"></param>
        public Cell ExtractCellFromScanlines(List<Line> lines, Vector3d dir)
        {
            int sz = lines.Count;
            if (sz == 0)
            {
                // do something...
            }
            ////画扫描线
            //foreach (var item in lines)
            //{
            //    EntityOp.AddEntity(item);
            //}
            //计算region两端扫描线与相邻column的间距
            double lMin1 = CalcDistScanline2Column(lines[0]);
            double lMin2 = CalcDistScanline2Column(lines[sz - 1]);
            //EntityOp.AddEntity(lines[0]);
            //EntityOp.AddEntity(lines[sz-1]);
            Vector3d nor = dir.GetPerpendicularVector();
            if (nor.CrossProduct(dir).Z > 0)
            {
                nor = nor.Negate();
            }
            nor = nor.GetNormal();
            //提取Cell
            Line frontLine = new Line((lines[0].StartPoint.Subtract(nor.MultiplyBy(lMin1))), (lines[sz - 1].StartPoint.Add(nor.MultiplyBy(lMin2))));
            //针对顺序错乱的扫描线          ***此为初步方案
            Vector3d vec = lines[0].StartPoint.GetVectorTo(lines[sz - 1].StartPoint);
            if (vec.DotProduct(nor) < 0)
            {
                frontLine = new Line((lines[0].StartPoint.Add(nor.MultiplyBy(lMin1))), (lines[sz - 1].StartPoint.Subtract(nor.MultiplyBy(lMin2))));
            }

            Vector3d v = lines[0].StartPoint.GetVectorTo(lines[0].EndPoint).GetNormal();
            double dMin = double.MaxValue;
            for (int i = 0; i < lines.Count; i++)
            {
                double d = lines[i].StartPoint.DistanceTo(lines[i].EndPoint);
                if (d < dMin)
                {
                    dMin = d;
                }
            }
            Line backLine = new Line(frontLine.StartPoint.Add(v.MultiplyBy(dMin)), frontLine.EndPoint.Add(v.MultiplyBy(dMin)));
            //画Cell的前线、后线
            //EntityOp.AddEntity(frontLine);
            //EntityOp.AddEntity(backLine);
            Cell cell = new Cell
            {
                m_frontLine = frontLine,
                m_backLine = backLine,
                m_direction = v.Negate()
            };

            return cell;
        }

        /// <summary>
        /// 根据裁剪窗口生成初始的扫描线
        /// </summary>
        /// <param name="wnd"></param>
        /// <param name="dir">
        /// 向量指向车位出口方向
        /// </param>
        public List<Line> GenerateInitScanlines(Polyline wndPoly, Vector3d dir)
        {
            BoundingBox bbx = Converter.Poly_to_SPoly(wndPoly).GetBoundingBox();

            // 确保 nor 的方向指向 dir 的左侧
            Vector3d nor = dir.GetPerpendicularVector();
            if (nor.CrossProduct(dir).Z > 0)
            {
                nor.Negate();
            }
            nor = nor.GetNormal();
            dir = dir.GetNormal();

            double diagLen = bbx.GetDiagLength() / 2.0;
            Point3d center = bbx.Center();
            Point3d ptS = center.Subtract(nor.MultiplyBy(diagLen));
            double dL = 0;
            List<Line> lines = new List<Line>();
            while (dL <= diagLen * 2)
            {
                Point3d pt1 = ptS.Add(nor.MultiplyBy(dL)).Add(dir.MultiplyBy(diagLen));
                Point3d pt2 = ptS.Add(nor.MultiplyBy(dL)).Subtract(dir.MultiplyBy(diagLen));
                lines.Add(new Line(pt1, pt2));
                dL += m_scanInvl;
            }

            List<Line> clipLines = ClipperAdaptor.Intersect(lines, wndPoly);

            // Clipper 处理后，line 的方向可能会错，需要调整下方向
            // 注意：扫描线的方向（start 和 end 的位置）是从车位出口指向里面，即和 dir 的方向相反
            if (clipLines.Count > 0)
            {
                Vector3d vs = lines[0].StartPoint.GetVectorTo(lines[0].EndPoint);
                for (int i = 0; i < clipLines.Count; i++)
                {
                    Vector3d vc = clipLines[i].StartPoint.GetVectorTo(clipLines[i].EndPoint);
                    if (vc.DotProduct(vs) < 0)
                    {
                        clipLines[i] = new Line(clipLines[i].EndPoint, clipLines[i].StartPoint);
                    }
                }
            }

            return clipLines;


            // 可能需要对 clipLines 排下顺序
            // ...
        }

        /// <summary>
        /// 切割扫描线
        /// </summary>
        /// <param name="wnd"></param>
        public List<Line> GenerateScanlines(ClipWnd wnd)
        {
            m_wallScanline = new List<Line>();
            // 获取裁剪窗口内的 columns 和 walls 线，保存成 Line 的列表
            m_cLines = ClipperAdaptor.Intersect(m_columnLines, wnd.m_wndPoly);  // column lines
            List<Line> wLines = ClipperAdaptor.Intersect(m_wallLines, wnd.m_wndPoly);    // wall lines

            //List<Line> dLines = ClipperAdaptor.Intersect(m_doteLines, wnd.m_wndPoly);

            // 生成裁剪窗口内的初始扫描线
            List<Line> scanlines = GenerateInitScanlines(wnd.m_wndPoly, wnd.GetScanDirection());

            // 如果扫描线和 columns 中的任何线有相交，则删掉那条扫描线
            for (int i = scanlines.Count - 1; i >= 0; i--)
            {
                if (GeomAlgo.IsLineLinesIntersect(scanlines[i], m_cLines))
                {
                    scanlines.RemoveAt(i);
                }
            }

            // 计算剩余扫描线和 walls 线的交点，从交点处截断扫描线
            for (int i = scanlines.Count - 1; i >= 0; i--)
            {
                Line newLine = GetValidScanline(scanlines[i], wLines);
                scanlines[i] = newLine;
            }
            return scanlines;
        }

        /// <summary>
        /// 扫描线与墙体相交->截断扫描线
        /// </summary>
        /// <param name="scanline"></param>
        /// <param name="wLines"></param>
        /// <returns></returns>
        public Line GetValidScanline(Line scanline, List<Line> wLines)
        {
            List<Point2d> pts = GeomAlgo.IntersectLineLines(scanline, wLines);
            if (pts.Count == 0)
            {
                return scanline;
            }

            Point2d ptS = new Point2d(scanline.StartPoint.X, scanline.StartPoint.Y);
            double dMin = double.MaxValue;
            int iMinAt = 0;
            for (int i = 0; i < pts.Count; i++)
            {
                double d = ptS.GetDistanceTo(pts[i]);
                if (d < dMin)
                {
                    dMin = d;
                    iMinAt = i;
                }
            }

            Point2d ptE = pts[iMinAt];
            Line newLine = new Line(new Point3d(ptS.X, ptS.Y, 0), new Point3d(ptE.X, ptE.Y, 0));
            m_wallScanline.Add(newLine);
            // 这里对切割过的 scanline，应该做下标识，有切割过表示有墙存在，这里可能要新建一个从 Line 继承过来的新类 Scanline
            return newLine;
        }

        /// <summary>
        /// 获取裁剪窗口
        /// </summary>
        public void GetClipWnds()
        {
            List<Entity> ens = EntityOp.GetEntitiesOnLayerLike(LayerEnum.ParkRegionMark);
            var polys = ens.Where(x => x is Polyline);
            //遍历所有多段线
            foreach (var item in polys.Where(x => x.Color != Color.FromRgb(0, 255, 0)))
            {
                var poly = item as Polyline;
                //仅当多段线是四边形时：有效
                if (poly.Closed && (poly.NumberOfVertices == 4 || poly.NumberOfVertices == 5))
                {
                    ClipWnd wnd = new ClipWnd();
                    wnd.m_wndPoly = poly;
                    wnd.m_layer = item.Layer;
                    //获取poly的扩展属性
                    ResultBuffer xData1 = poly.GetXDataForApplication("isAutoConnect");
                    //数组接收Xdata
                    TypedValue[] typedValues1 = xData1.AsArray();
                    //判断数组第二对的值
                    if (typedValues1[1].Value.ToString() == "1")
                    {
                        wnd._autoConnect = true;
                    }
                    ResultBuffer xData2 = poly.GetXDataForApplication("isOneConnect");
                    TypedValue[] typedValues2 = xData2.AsArray();
                    if (typedValues2[1].Value.ToString() == "1")
                    {
                        wnd._isOneConnect = true;
                    }
                    ResultBuffer xData3 = poly.GetXDataForApplication("isTwoConnect");
                    TypedValue[] typedValues3 = xData3.AsArray();
                    if (typedValues3[1].Value.ToString() == "1")
                    {
                        wnd._isTwoConnect = true;
                    }
                    ResultBuffer xData4 = poly.GetXDataForApplication("isThreeConnect");
                    TypedValue[] typedValues4 = xData4.AsArray();
                    if (typedValues4[1].Value.ToString() == "1")
                    {
                        wnd._isThreeConnect = true;
                    }
                    ResultBuffer xData5 = poly.GetXDataForApplication("repeatedConnect");
                    TypedValue[] typedValues5 = xData5.AsArray();
                    if (typedValues5[1].Value.ToString() == "1")
                    {
                        wnd._repeatedColCon = true;
                    }
                    m_clipWnds.Add(wnd);
                }
            }
        }


        /// <summary>
        /// 获取Column，以柱子的中心点保存
        /// </summary>
        /// <returns></returns>
        public Point3dCollection GetColumns()
        {
            List<Entity> ens = EntityOp.GetEntitiesOnLayer(LayerEnum.Column);

            List<Line> lines = new List<Line>();
            List<Polyline> polys = new List<Polyline>();
            List<Solid> solids = new List<Solid>();
            Point3dCollection pnts = new Point3dCollection();
            foreach (var item in ens)
            {
                if (item is Line)
                {
                    lines.Add(item as Line);
                }
                else if (item is Polyline)
                {
                    polys.Add(item as Polyline);
                }
                else if (item is Solid)
                {
                    solids.Add(item as Solid);
                }
                else if (item is BlockReference)
                {
                    //这里应该存储不能炸开的块
                }
            }

            List<SPolyline> sPolys = new List<SPolyline>();
            sPolys.AddRange(LinkLines(lines));
            sPolys.AddRange(Converter.Polys_to_SPolys(polys));
            sPolys.AddRange(Converter.Solids_to_SPolys(solids));
            foreach (SPolyline sPoly in sPolys)
            {
                if (sPoly.IsQuad())
                {
                    Point3d p3d = sPoly.GetMidpoint();
                    pnts.Add(p3d);
                }
            }
            return pnts;

        }


        /// <summary>
        /// 以 Line 列表的数据格式返回所有 COLUMN，数据存放在 m_columnLines 中，
        /// 不再对 Line 进行拼接，完全离散的形式，方便直接对 Line 和【扫描线】进行求交
        /// </summary>
        /// <returns></returns>
        public void GetColumnsLines()
        {
            var ens = EntityOp.GetEntitiesOnLayerLike(LayerEnum.Column);
            //优先炸开块参照
            var brs = ens.FindAll(x => x is BlockReference);
            ens.AddRange(Converter.Blocks_to_Entities(brs));
            m_columnLines = Converter.Entities_to_Lines(ens);
        }


        /// <summary>
        /// 以 Line 列表的数据格式返回所有 WALL，数据存放在 m_wallLines 中，
        /// 不再对 Line 进行拼接，完全离散的形式，方便直接对 Line 和【扫描线】进行求交
        /// </summary>
        /// <returns></returns>
        public void GetWallsLines()
        {
            //读取图层名中包含"WALL"的所有图层
            var ens = EntityOp.GetEntitiesOnLayerLike(LayerEnum.Wall);
            var brs = ens.FindAll(x => x is BlockReference);
            ens.AddRange(Converter.Blocks_to_Entities(brs));
            m_wallLines = Converter.Entities_to_Lines(ens);
        }

        /// <summary>
        /// 以 Line 列表的数据格式返回所有 DOTE 中心线，数据存放在 m_doteLines 中，
        /// </summary>
        public void GetDoteLines()
        {
            List<Entity> ens = EntityOp.GetEntitiesOnLayer(LayerEnum.Dote);
            m_doteLines = Converter.Entities_to_Lines(ens);
        }


        public List<SPolyline> LinkLines(List<Line> lines)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (lines[i].StartPoint.IsEqualTo(lines[i].EndPoint))
                {
                    lines.RemoveAt(i);
                }
            }

            // brutal-force 的方法进行拼接
            List<SPolyline> polys = new List<SPolyline>();
            while (lines.Count > 0)
            {
                SPolyline poly = new SPolyline();
                while (true)
                {
                    bool bLink = false;
                    for (int i = lines.Count - 1; i >= 0; i--)
                    {
                        if (poly.Append(lines[i]))
                        {
                            lines.RemoveAt(i);
                            bLink = true;
                            break;
                        }
                    }
                    if (bLink == false)
                    {
                        break;
                    }
                    if (poly.IsClosed())
                    {
                        break;
                    }
                }
                if (poly.m_pts.Count > 0)
                {
                    polys.Add(poly);
                }
            }

            return polys;
        }
        /// <summary>
        /// 计算region两端扫描线与column距离
        /// </summary>
        /// <param name="scanline">扫描线</param>
        /// <returns></returns>
        public double CalcDistScanline2Column(Line scanline)
        {
            double lMin = double.MaxValue;
            double l;
            //遍历裁剪窗口内的column
            for (int i = 0; i < m_cLines.Count; i++)
            {
                //保持扫描线与柱子的夹角始终小于150度
                if (Utility.Deg2Rad(Math.Abs(scanline.Delta.GetAngleTo(m_cLines[i].Delta))) > 150)
                {
                    m_cLines[i] = new Line(m_cLines[i].EndPoint, m_cLines[i].StartPoint);
                }
                LineSegment2d ls1 = Converter.Line_to_LineSegment2d(m_cLines[i]);
                LineSegment2d ls2 = Converter.Line_to_LineSegment2d(scanline);
                //寻找与扫描线平行的柱子线   ***5度为容差
                if (Utility.Deg2Rad(Math.Abs(ls1.Direction.GetAngleTo(ls2.Direction))) > 5)
                {
                    continue;
                }
                //小于5度均算为平行
                else
                {
                    //绘制出与立柱平行的直线
                    //var cline = new Line(m_cLines[i].StartPoint, m_cLines[i].EndPoint);
                    //cline.Color = Color.FromColorIndex(ColorMethod.ByAci, 1);
                    //EntityOp.AddEntity(cline);
                    l = ls1.GetDistanceTo(ls2);
                    if (l < lMin)
                    {
                        lMin = l;
                    }
                }
            }

            if (lMin > 201)
            {
                lMin = 0;
            }
            return lMin;
        }

        /// <summary>
        /// 获取裁剪窗口内的柱子中心点
        /// </summary>
        /// <returns></returns>
        public List<Point3d> GetWndColuCens()
        {
            List<Point3d> coluCenters = new List<Point3d>();
            List<Line> lines = new List<Line>();
            lines.AddRange(m_cLines);
            List<SPolyline> sPolys = LinkLines(lines);
            foreach (var sPoly in sPolys)
            {
                coluCenters.Add(sPoly.GetMidpoint());
            }
            return coluCenters;
        }

        /// <summary>
        /// 检测室内机型是否被导入
        /// </summary>
        /// <returns></returns>
        public bool IsExistEquip()
        {
            var ms = ModelSelection.GetSingle();
            var bools = new List<bool>
            {
                ms.b1,ms.b2,ms.b3,ms.b4,ms.b5,ms.b6,ms.b7
            };
            return bools.FindAll(x => x == true).Count() != 0;
        }
    }
}

