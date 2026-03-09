using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.EditorInput;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using ZwSoft.ZwCAD.Colors;

namespace XzPsh
{
    class Cell
    {
        public Line m_frontLine;
        public Line m_backLine;
        public Vector3d m_direction;
        public bool m_isTwoHead = false;
        public EquipParam m_ep;
        public ObjectId m_equipId = ObjectId.Null;
        //两头出车位，复制的块
        public BlockReference _copyBlock = null;
        //与Cell对应的Equip块
        public BlockReference _block = null;
        //是否在Cell上画出了车位
        public bool isDraw = false;
        //判断过道距离，每个Cell做出的"射线"
        public List<Line> rays = new List<Line>();
        //两条线，用于测量过道距离
        public Line l1 = null;
        public Line l2 = null;
        //标识Cell内模块车长是否合适
        public bool lengthIsOk = true;
        //标识Cell是否靠墙
        public bool isContainWall = false;
        public List<Point3d> startPts = new List<Point3d>();



        public double GetWidth()
        {
            return m_frontLine.StartPoint.DistanceTo(m_frontLine.EndPoint);
        }

        public double GetDeep()
        {
            return m_frontLine.StartPoint.DistanceTo(m_backLine.EndPoint);
        }

        public double GetLength()
        {
            return m_frontLine.StartPoint.DistanceTo(m_backLine.StartPoint);
        }

        public Point3d GetCenter()
        {
            Point3d p1 = GeomAlgo.GetCenter(m_frontLine.StartPoint, m_frontLine.EndPoint);
            Point3d p2 = GeomAlgo.GetCenter(m_backLine.StartPoint, m_backLine.EndPoint);
            return GeomAlgo.GetCenter(p1, p2);
        }
        //得到Cell的矩形多段线
        public Polyline GetPolyline()
        {
            GeomBase gb = new GeomBase();
            Point3dCollection pointCol = new Point3dCollection();
            pointCol.Add(m_frontLine.StartPoint);
            pointCol.Add(m_frontLine.EndPoint);
            pointCol.Add(m_backLine.EndPoint);
            pointCol.Add(m_backLine.StartPoint);
            pointCol.Add(m_frontLine.StartPoint);
            return gb.CreatePolyline(pointCol);
        }
        // test
        public void DrawCell()
        {
            if (!LayerOp.ExistLayer(LayerEnum.ParkRegion))
            {
                LayerOp.AddLayer(LayerEnum.ParkRegion, 0, 255, 0);
            }
            m_frontLine.Layer = LayerEnum.ParkRegion;
            m_backLine.Layer = LayerEnum.ParkRegion;
            Line side1 = new Line(m_frontLine.EndPoint, m_backLine.EndPoint);
            side1.Layer = LayerEnum.ParkRegion;
            Line side2 = new Line(m_frontLine.StartPoint, m_backLine.StartPoint);
            side2.Layer = LayerEnum.ParkRegion;
            Line cross1 = new Line(m_frontLine.EndPoint, m_backLine.StartPoint);
            cross1.Layer = LayerEnum.ParkRegion;
            Line cross2 = new Line(m_frontLine.StartPoint, m_backLine.EndPoint);
            cross2.Layer = LayerEnum.ParkRegion;

            EntityOp.AddEntity(m_frontLine);
            EntityOp.AddEntity(m_backLine);
            EntityOp.AddEntity(side1);
            EntityOp.AddEntity(side2);
            EntityOp.AddEntity(cross1);
            EntityOp.AddEntity(cross2);
        }

        /// <summary>
        /// 绘制停车设备
        /// </summary>
        public void DrawEquip(string equipType)
        {
            double width = GetWidth();
            double deep = GetDeep();
            //双出口车位
            if (m_isTwoHead)
            {
                //添加窗口，让用户选择摆放01系列or04系列
                Form form1 = ChoseForm1.GetSingle();
                //此处只有PSH3机型才让用户选择，其余默认摆放01系列
                if (DataBag._form1.b == false && equipType == EquipEnum._A3)
                {
                    form1.ShowDialog();
                }
                //上面窗口会对括号中变量赋值
                m_ep = FindNearEquip(FilterEquip(DataBag.m_equipNumber1, equipType));
            }
            //非双出口车位
            else
            {
                //判断距离是否过长
                if (GetLength() > 11390)
                {
                    Form form3 = ChoseForm3.GetSingle();
                    if (DataBag._form3.isDefault == false)
                    {
                        form3.ShowDialog();
                    }
                    if (DataBag._form3.b)
                    {
                        Form form2 = ChoseForm2.GetSingle();
                        //添加窗口，让用户选择摆放02系列or03系列
                        if (Setting._dataBag._form2.b == false)
                        {
                            form2.ShowDialog();
                        }
                        //默认为03系列(共柱)
                        m_ep = FindNearEquip(FilterEquip(DataBag.m_equipNumber2, equipType));
                    }
                    else
                    {
                        m_ep = FindNearEquip(FilterEquip("01", equipType));
                    }
                }
                //长度不长，直接摆放01系列
                else
                {
                    m_ep = FindNearEquip(FilterEquip("01", equipType));
                }
            }
            //产生Cell后再判断是否存在Equip
            if (!ExistEquip())
            {
                if (m_ep != null)
                {
                    try
                    {
                        LayerOp.AddLayer_safe(LayerEnum.ParkRegion, 0, 255, 0);
                        string name = m_ep.m_name;
                        if (!Setting._dataBag.m_blockDic.ContainsKey(name))
                        {
                            ObjectId id = DatabaseOp.ExistBlock(name);
                            if (id == ObjectId.Null)
                            {
                                //id = DatabaseOp.AddBlockFromFile(Setting.DwgFileDir + m_ep.m_type + "//" + name + ".dwg", name);
                                id = DatabaseOp.AddBlockIntoLibrary(Setting.DwgFileDir + m_ep.m_type + "//" + name + ".dwg", name);
                            }
                            m_equipId = id;
                            Setting._dataBag.m_blockDic.Add(name, id);
                        }
                        //针对靠墙的车位
                        Point3d backLineCenter = GeomAlgo.GetCenter(m_backLine.StartPoint, m_backLine.EndPoint);
                        Vector3d dir = m_direction.GetNormal();
                        Point3d pos = backLineCenter.Add(dir.MultiplyBy(m_ep.m_deep / 2.0 + m_ep.GetEquipToWallDis()));
                        BlockReference br = new BlockReference(pos, Setting._dataBag.m_blockDic[name]);
                        //针对不靠墙的车位
                        if (!isContainWall)
                        {
                            pos = GetCenter();
                            br = new BlockReference(pos, Setting._dataBag.m_blockDic[name]);
                        }
                        //针对两个出口的车位
                        if (m_isTwoHead && m_ep.m_number == "01")
                        {
                            pos = GetCenter().Add(dir.MultiplyBy(m_ep.m_deep / 2 + m_ep.GetEquipToEquipDis() / 2.0));        //150是人为设定的两个车位的间距
                            br = new BlockReference(pos, Setting._dataBag.m_blockDic[name]);
                        }
                        _block = br;
                        br.Layer = LayerEnum.ParkRegion;
                        br.Rotation = GetRotationAngle();

                        if (m_isTwoHead && m_ep.m_number == "01")
                        {
                            BlockReference br2 = EntityOp.CopyTo(br, pos, pos.Subtract(dir.MultiplyBy(m_ep.m_deep + m_ep.GetEquipToEquipDis()))) as BlockReference;
                            br2.Rotation = br.Rotation + Math.PI;
                            br2.Layer = LayerEnum.ParkRegion;
                            //将复制的块加入到复制块链表
                            _copyBlock = br2;
                            EntityOp.AddEntity(br2);
                        }
                        EntityOp.AddEntity(br);
                        //已经画完车位，此处赋值为ture
                        isDraw = true;
                    }

                    catch (Exception ex)
                    {
                        CadEnv.WriteMessage(ex.Message + "\n" + ex.StackTrace);
                    }
                }
                else
                {
                    CadEnv.WriteMessage("当前区域未能匹配到合适车型！请重试！");
                }
            }
        }

        /// <summary>
        /// 找出与Cell尺寸大小最接近的Equip                   ***初步方案
        /// </summary>
        /// <param name="eps"></param>
        /// <returns></returns>
        public EquipParam FindNearEquip(List<EquipParam> eps)
        {
            List<EquipParam> equips = new List<EquipParam>();
            //获取Cell的宽度
            double width = Math.Round(GetWidth());
            //遍历设备集合，找到宽度符合要求的设备
            foreach (var item in eps)
            {
                //判断宽度是否满足要求
                if (width >= item.GetEquipPutWidth())
                {
                    equips.Add(item);
                }
            }
            //声明自定义比较器
            EquipComparer eComp = new EquipComparer();
            //按指定规则对设备进行排序
            equips.Sort(eComp);
            EquipParam ep = null;
            //遍历排序后的设备表
            foreach (var equip in equips)
            {
                if (equip.m_carWidth>IndoorChooseEp.SpecificWidth+1)
                {
                    continue;
                }
                //获取每个车宽最推荐的车长
                ep = equip.GetNormalEquip();
                if (ep != null)
                {
                    break;
                }
            }
            //若此时ep仍为空
            if (ep == null)
            {
                if (equips.Count != 0)
                {
                    ep = equips[0];
                }
            }
            return ep;
        }


        /// <summary>
        /// 将不同种车型放入不同的列表中
        /// </summary>
        /// <returns></returns>
        public List<EquipParam> FilterEquip(string number, string equipType)
        {
            List<EquipParam> eps = new List<EquipParam>();
            foreach (var item in Setting._dataBag.m_equipParams.Where(e => e.m_number == number))
            {
                if (item.m_type == equipType)
                {
                    //将对应的车型序号放进list中
                    eps.Add(item);
                }
            }
            return eps;
        }

        public double GetRotationAngle()
        {
            double angle = m_direction.GetAngleTo(new Vector3d(0, -1, 0));
            if (m_direction.X < 0)
            {
                angle = Math.PI * 2 - angle;
            }
            return angle;
        }

        /// <summary>
        /// 放置Cell到柱子中心点
        /// </summary>
        public void PutCell()
        {
            FindAdsRegion fr = FindAdsRegion.GetSingle();
            //获取裁剪窗口内的柱子
            var pnts = fr.GetWndColuCens();
            //获取Cell的中心点，作为原始点
            Point3d sourcePoint = GetCenter();
            SPolyline sPline = new SPolyline();
            double d = GetDeep();
            foreach (Point3d pnt in pnts)
            {
                if (sourcePoint.DistanceTo(pnt) < d / 2.0)
                {
                    sPline.Add(pnt);
                }
            }
            //将四个柱子围成的多段线定义为bbx
            BoundingBox bbx = sPline.GetBoundingBox();
            Point3d targetPoint = bbx.Center();
            //移动Cell
            Vector3d vec = sourcePoint.GetVectorTo(targetPoint);
            //限制Cell只能沿出入口方向移动
            var moveVec = m_direction.MultiplyBy(vec.DotProduct(m_direction));
            Matrix3d mt = Matrix3d.Displacement(moveVec);
            m_frontLine.TransformBy(mt);
            m_backLine.TransformBy(mt);
            //第一次移动后，检验是否有Cell与某一立柱对齐
            if (sPline.m_pts.Count < 5)
            {
                foreach (var pt in sPline.m_pts)
                {
                    var v1 = pt.GetVectorTo(GetCenter());
                    //如果Cell中心和其中一个柱子的连线 和出口方向 垂直    0.017代表cos(89°)
                    if (Math.Abs(v1.GetNormal().DotProduct(m_direction)) < 0.017)
                    {
                        //再次移动
                        var mt2 = Matrix3d.Displacement(m_direction.Negate().MultiplyBy(2000));
                        m_frontLine.TransformBy(mt2);
                        m_backLine.TransformBy(mt2);
                        return;
                    }
                }
            }
        }
        /// <summary>
        /// 针对斜放Cell，把Cell放在柱子中心
        /// </summary>
        public void SlantPutCell(List<Point3d> coluCenters)
        {
            //获取Cell的中心点，作为原始点
            Point3d sourcePoint = GetCenter();
            double d = GetDeep();
            Point3dCollection points = new Point3dCollection();
            Point3d targetPoint = new Point3d();
            foreach (Point3d center in coluCenters)
            {
                if (sourcePoint.DistanceTo(center) < d / 2.0)
                {
                    points.Add(center);
                }
            }
            if (points.Count == 4)
            {
                double d1 = points[0].DistanceTo(points[1]);
                double d2 = points[0].DistanceTo(points[2]);
                double d3 = points[0].DistanceTo(points[3]);
                if (d1 > d2 && d1 > d3)
                {
                    targetPoint = GeomAlgo.GetCenter(points[0], points[1]);
                }
                if (d2 > d1 && d2 > d3)
                {
                    targetPoint = GeomAlgo.GetCenter(points[0], points[2]);
                }
                if (d3 > d1 && d3 > d2)
                {
                    targetPoint = GeomAlgo.GetCenter(points[0], points[3]);
                }
            }
            if (points.Count == 3)
            {
                double d1 = points[0].DistanceTo(points[1]);
                double d2 = points[0].DistanceTo(points[2]);
                double d3 = points[1].DistanceTo(points[2]);
                if (d1 > d2 && d1 > d3)
                {
                    targetPoint = GeomAlgo.GetCenter(points[0], points[1]);
                }
                if (d2 > d1 && d2 > d3)
                {
                    targetPoint = GeomAlgo.GetCenter(points[0], points[2]);
                }
                if (d3 > d1 && d3 > d2)
                {
                    targetPoint = GeomAlgo.GetCenter(points[1], points[2]);
                }
            }
            //移动Cell
            Vector3d vec = sourcePoint.GetVectorTo(targetPoint);
            var moveVec = m_direction.MultiplyBy(vec.DotProduct(m_direction));
            Matrix3d mt = Matrix3d.Displacement(moveVec);
            m_frontLine.TransformBy(mt);
            m_backLine.TransformBy(mt);
        }

        /// <summary>
        /// 判断Cell中是否存在Equip
        /// </summary>
        /// <param name="cell"></param>
        /// <returns>bool</returns>
        public bool ExistEquip()
        {
            bool b = false;
            List<Entity> ens = EntityOp.GetEntitiesOnLayer(LayerEnum.ParkRegion);
            foreach (var item in ens.Where(x => x is BlockReference))
            {
                BlockReference br = item as BlockReference;
                if (GeomAlgo.IsInQuadrangle(br.Position, GetPolyline()))
                {
                    return true;
                }
            }
            return b;
        }

        public void DrawSymbol()
        {
            if (!lengthIsOk)
            {
                Circle c = new Circle(GetCenter(), new Vector3d(0, 0, 1), 800);
                c.Color = Color.FromRgb(0, 255, 0);
                c.LineWeight = LineWeight.LineWeight020;
                c.Layer = LayerEnum.SymbolAndDim;
                EntityOp.AddEntity(c);
                //重新赋值为true，为了下次检测
                lengthIsOk = true;
            }

        }

    }
}
