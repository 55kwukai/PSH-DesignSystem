using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.Colors;

namespace XzPsh
{
    class Draw
    {
        public static double angle = 0;
        public static Vector3d downDir;
        public static void DrawArrow(Point3d startPoint, Point3d endPoint, string layerName = "")
        {
            Vector3d v = startPoint.GetVectorTo(endPoint);
            Vector3d n = v.GetPerpendicularVector().GetNormal();
            double L = v.Length;
            Point3d M = startPoint.Add(v.MultiplyBy(0.6));
            Point3d UP = M.Add(n.MultiplyBy(L / 3.4));
            Point3d DN = M.Subtract(n.MultiplyBy(L / 3.4));

            Line line1 = new Line(startPoint, endPoint);
            Line line2 = new Line(endPoint, UP);
            Line line3 = new Line(endPoint, DN);

            if (layerName != "")
            {
                line1.Layer = layerName;
                line2.Layer = layerName;
                line3.Layer = layerName;
            }

            EntityOp.AddEntity(line1);
            EntityOp.AddEntity(line2);
            EntityOp.AddEntity(line3);
        }
        public static void DrawArrow(Point3d startPoint, Vector3d dir, double length, string layerName = "")
        {
            DrawArrow(startPoint, startPoint.Add(dir.MultiplyBy(length)), layerName);
        }
        public static void DrawArrowOnMid(Point3d midPoint, Vector3d dir, double length, string layerName = "")
        {
            DrawArrow(midPoint.Subtract(dir.MultiplyBy(length / 2.0)), dir, length, layerName);
        }
        public static void DrawRectWithArrow(string rectLayerName, bool isAutoConnect,bool isOne,bool isTwo,bool isThree,bool repeatedColCon)
        {
            Editor ed = CadEnv.GetEditor();
            PromptPointResult ppr1 = ed.GetPoint("指定第一个角点");
            if (ppr1.Status == PromptStatus.OK)
            {
                Point3d basePnt = ppr1.Value;

                PromptCornerOptions option = new PromptCornerOptions("指定第二个角点", basePnt);
                PromptPointResult ppr2 = ed.GetCorner(option);
                if (ppr2.Status == PromptStatus.OK)
                {
                    Point3d targetPt = ppr2.Value;
                    Point2d pt1 = new Point2d(basePnt.X, basePnt.Y);
                    Point2d pt2 = new Point2d(targetPt.X, basePnt.Y);
                    Point2d pt3 = new Point2d(targetPt.X, targetPt.Y);
                    Point2d pt4 = new Point2d(basePnt.X, targetPt.Y);
                    Polyline poly = new Polyline(5);
                    poly.AddVertexAt(0, pt1, 0, 0, 0);
                    poly.AddVertexAt(1, pt2, 0, 0, 0);
                    poly.AddVertexAt(2, pt3, 0, 0, 0);
                    poly.AddVertexAt(3, pt4, 0, 0, 0);
                    poly.Closed = true;
                    poly.Layer = rectLayerName;
                    poly.Color = Color.FromRgb(255, 255, 255);
                    //加自动串联的附加属性
                    EntityOp.SetXdata(poly, isAutoConnect,"isAutoConnect");
                    //分别添加自动串联方式的属性
                    EntityOp.SetXdata(poly, isOne, "isOneConnect");
                    EntityOp.SetXdata(poly, isTwo, "isTwoConnect");
                    EntityOp.SetXdata(poly, isThree, "isThreeConnect");
                    EntityOp.SetXdata(poly, repeatedColCon, "repeatedConnect");
                    EntityOp.AddEntity(poly);


                    // draw arrows
                    LayerOp.AddLayer_safe(LayerEnum.ParkRegionArrow, 255, 255, 255);
                    BoundingBox bbx = Converter.Poly_to_SPoly(poly).GetBoundingBox();
                    if (rectLayerName == LayerEnum.ParkRegionMark_up)
                    {
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMax, 0), new Vector3d(0, 1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.ParkRegionMark_down)
                    {
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMin, 0), new Vector3d(0, -1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.ParkRegionMark_upDown)
                    {
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMax, 0), new Vector3d(0, 1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMin, 0), new Vector3d(0, -1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.ParkRegionMark_left)
                    {
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMin, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(-1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.ParkRegionMark_right)
                    {
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMax, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.ParkRegionMark_leftRight)
                    {
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMin, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(-1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMax, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                }
            }
        }
        /// <summary>
        /// 画带箭头的“斜矩形”框
        /// </summary>
        /// <param name="rectLayerName"></param>
        public static void DrawSlantRect(string rectLayerName, bool isAutoConnect, bool isOne, bool isTwo, bool isThree, bool repeatedColCon)
        {
            LayerOp.SetAsCLayer(LayerEnum.ParkRegion);
            downDir = EntityOp.GetLineDirection();
            Polyline poly = EntityOp.CreateRectByJig(downDir);
            poly.Layer = rectLayerName;
            poly.Color = Color.FromRgb(255, 255, 255);
            //加自动串联的附加属性
            EntityOp.SetXdata(poly, isAutoConnect, "isAutoConnect");
            //分别添加自动串联方式的属性
            EntityOp.SetXdata(poly, isOne, "isOneConnect");
            EntityOp.SetXdata(poly, isTwo, "isTwoConnect");
            EntityOp.SetXdata(poly, isThree, "isThreeConnect");
            EntityOp.SetXdata(poly, repeatedColCon, "repeatedConnect");
            EntityOp.AddEntity(poly);

            // draw arrows
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionArrow, 255, 255, 255);

            Point3d m1 = GeomAlgo.GetCenter(poly.GetPoint3dAt(1), poly.GetPoint3dAt(2));
            Point3d m2 = GeomAlgo.GetCenter(poly.GetPoint3dAt(0), poly.GetPoint3dAt(3));
            if (rectLayerName == LayerEnum.ParkRegionMark_slantDown)
            {
                DrawArrowOnMid(m1, downDir, DataBag.arrowLen, LayerEnum.ParkRegionArrow);
            }
            else if (rectLayerName == LayerEnum.ParkRegionMark_slantUp)
            {
                DrawArrowOnMid(m2, downDir.Negate(), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
            }
        }

        /// <summary>
        /// 绘制室外PSH矩形框
        /// </summary>
        /// <param name="rectLayerName">矩形框所在图层名</param>
        public static bool DrawRecOutdoor(string rectLayerName)
        {
            bool hasDraw = false;
            Editor ed = CadEnv.GetEditor();
            PromptPointResult ppr1 = ed.GetPoint("指定第一个角点");
            if (ppr1.Status == PromptStatus.OK)
            {
                Point3d basePnt = ppr1.Value;

                PromptCornerOptions option = new PromptCornerOptions("指定第二个角点", basePnt);
                PromptPointResult ppr2 = ed.GetCorner(option);
                if (ppr2.Status == PromptStatus.OK)
                {
                    Point3d targetPt = ppr2.Value;
                    Point2d pt1 = new Point2d(basePnt.X, basePnt.Y);
                    Point2d pt2 = new Point2d(targetPt.X, basePnt.Y);
                    Point2d pt3 = new Point2d(targetPt.X, targetPt.Y);
                    Point2d pt4 = new Point2d(basePnt.X, targetPt.Y);
                    Polyline poly = new Polyline(5);
                    poly.AddVertexAt(0, pt1, 0, 0, 0);
                    poly.AddVertexAt(1, pt2, 0, 0, 0);
                    poly.AddVertexAt(2, pt3, 0, 0, 0);
                    poly.AddVertexAt(3, pt4, 0, 0, 0);
                    poly.Closed = true;
                    poly.Layer = rectLayerName;
                    poly.Color = Color.FromRgb(255, 255, 255);
                    EntityOp.AddEntity(poly);
                    // draw arrows
                    LayerOp.AddLayer_safe(LayerEnum.ParkRegionArrow, 255, 255, 255);
                    BoundingBox bbx = Converter.Poly_to_SPoly(poly).GetBoundingBox();
                    if (rectLayerName == LayerEnum.OutdoorUp)
                    {
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMax, 0), new Vector3d(0, 1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.OutdoorDown)
                    {
                        Draw.DrawArrowOnMid(new Point3d((bbx.m_xMin + bbx.m_xMax) / 2.0, bbx.m_yMin, 0), new Vector3d(0, -1, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.OutdoorLeft)
                    {
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMin, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(-1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    else if (rectLayerName == LayerEnum.OutdoorRight)
                    {
                        Draw.DrawArrowOnMid(new Point3d(bbx.m_xMax, (bbx.m_yMin + bbx.m_yMax) / 2.0, 0), new Vector3d(1, 0, 0), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
                    }
                    hasDraw = true;
                }
            }
            return hasDraw;
        }
        /// <summary>
        /// 绘制室外PSH斜向矩形框
        /// </summary>
        /// <param name="rectLayerName">矩形所在图层</param>
        public static void DrawSlantOutdoor(string rectLayerName)
        {
            LayerOp.SetAsCLayer(LayerEnum.ParkRegion);
            downDir = EntityOp.GetLineDirection();
            Polyline poly = EntityOp.CreateRectByJig(downDir);
            poly.Layer = rectLayerName;
            poly.Color = Color.FromRgb(255, 255, 255);
            // draw arrows
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionArrow, 255, 255, 255);
            Point3d m1 = GeomAlgo.GetCenter(poly.GetPoint3dAt(1), poly.GetPoint3dAt(2));
            Point3d m2 = GeomAlgo.GetCenter(poly.GetPoint3dAt(0), poly.GetPoint3dAt(3));
            if (rectLayerName == LayerEnum.OutdoorSlantDown)
            {
                DrawArrowOnMid(m1, downDir, DataBag.arrowLen, LayerEnum.ParkRegionArrow);
            }
            else if (rectLayerName == LayerEnum.OutdoorSlantUp)
            {
                DrawArrowOnMid(m2, downDir.Negate(), DataBag.arrowLen, LayerEnum.ParkRegionArrow);
            }
        }

    }
}
