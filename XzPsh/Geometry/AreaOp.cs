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
    class AreaOp
    {
        //声明存储串联块基点的链表
        public List<Point3d> positions;
        //声明一个字典存储:块基点和块
        public Dictionary<Point3d, BlockReference> brPositionDic = new Dictionary<Point3d, BlockReference>();
        //声明存储电源引入点的链表
        public List<Point3d> _powerPositions;
        //电源引入点位置  串联块
        public Dictionary<Point3d, BlockReference> powerPosAreaDic = new Dictionary<Point3d, BlockReference>();


        /// <summary>
        /// 串联块的中心点
        /// </summary>
        public List<Point3d> ConnectLocs = new List<Point3d>();

        /// <summary>
        /// 串联块点坐标及串联块实体
        /// </summary>
        public Dictionary<Point3d, Entity> PosConnects = new Dictionary<Point3d, Entity>();

        /// <summary>
        /// 零散的串联块
        /// </summary>
        public List<List<Entity>> ScatteredConnects = new List<List<Entity>>();
        /// <summary>
        /// 完整的串联块
        /// </summary>
        public List<BlockReference> IntegratedConnects = new List<BlockReference>();
        /// <summary>
        /// 室外设备的集合
        /// </summary>
        public List<Entity> Equips = new List<Entity>();
        /// <summary>
        /// 图纸中的电源引入点
        /// </summary>
        public List<Entity> Powers = new List<Entity>();



        /// <summary>
        /// 构造函数
        /// </summary>
        public AreaOp()
        {
            //从区域图层中读取串联块
            List<Entity> areas = EntityOp.GetEntitiesOnLayerLike("ParkArea");
            BlockReference area = null;
            positions = new List<Point3d>();
            //遍历串联块集合
            foreach (var item in areas.Where(x => x is BlockReference))
            {
                area = item as BlockReference;
                //判断是否存在相同的键
                if (!brPositionDic.ContainsKey(area.Position))
                {
                    //将块与块基点坐标加入字典中
                    brPositionDic.Add(area.Position, area);
                }
                //防止添加重复的基点
                if (!positions.Contains(area.Position))
                {
                    positions.Add(area.Position);
                }
            }

            //从电源引入点图层获取所有电源引入点的位置
            List<Entity> powers = EntityOp.GetEntitiesOnLayer(LayerEnum.Power);
            _powerPositions = new List<Point3d>();
            foreach (var item in powers.Where(x => x is BlockReference))
            {
                BlockReference power = item as BlockReference;
                if (!_powerPositions.Contains(power.Position))
                {
                    _powerPositions.Add(power.Position);
                }
            }
        }

        public AreaOp(string layerName)
        {
            //从区域图层中读取串联块
            List<Entity> connects = EntityOp.GetEntitiesOnLayerLike(layerName);
            Equips = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorCar);
            GetConnectsLoc(connects);
            Powers = EntityOp.GetEntitiesOnLayer(LayerEnum.Power);
        }


        /// <summary>
        /// 获取串联块的坐标及图元
        /// </summary>
        /// <param name="connects"></param>
        public void GetConnectsLoc(List<Entity> connects)
        {
            var connectLines = new List<Line>();
            var connectLocs = new List<Point3d>();
            var connectMtexts = new List<MText>();
            List<Entity> scatterConnect;
            //遍历所有串联块
            foreach (var item in connects)
            {
                if (item is BlockReference br)
                {
                    connectLocs.Add(br.Position);
                    IntegratedConnects.Add(br);
                    PosConnects.Add(br.Position, br);
                }
                else if (item is Line line)
                {
                    connectLines.Add(line);
                }
                else if (item is MText mText)
                {
                    connectMtexts.Add(mText);
                }
            }

            for (int i = connectLines.Count-1; i >=0; i=i-2)
            {
                var line1 = connectLines[i];
                scatterConnect = new List<Entity>();
                ScatteredConnects.Add(scatterConnect);
                connectLines.Remove(line1);
                for (int j = connectLines.Count - 1; j >= 0; j--)
                {
                    var intersection = GeomAlgo.IntersectLineLine(line1, connectLines[j]);
                    if (intersection.Length == 0) continue;
                    //有交点
                    var loc = Converter.Point2d_to_Point3d(intersection[0]);

                    double dMax = double.MaxValue;
                    MText mText = null;
                    foreach (var item in connectMtexts)
                    {
                        if (item.Location.DistanceTo(loc) > dMax) continue;
                        dMax = item.Location.DistanceTo(loc);
                        mText = item;
                    }
                    connectLocs.Add(loc);
                    PosConnects.Add(loc, mText);
                    scatterConnect.Add(line1);
                    scatterConnect.Add(connectLines[j]);
                    scatterConnect.Add(mText);
                    connectLines.RemoveAt(j);
                }
            }
            ConnectLocs = connectLocs;
        }


        ///// <summary>
        ///// 重新设置区号
        ///// </summary>
        //public void SetAreaCode()
        //{
        //    //升序排序
        //    //positions = positions.OrderBy(p3d => Math.Floor(p3d.X)).ToList();
        //    //声明比较器
        //    CodeComparer comparer = new CodeComparer();
        //    //根据比较器进行排序
        //    positions.Sort(comparer);
        //    DBObjectCollection objs = new DBObjectCollection();
        //    List<string> layers = new List<string>();
        //    for (int i = 0; i < positions.Count; i++)
        //    {
        //        try
        //        {
        //            layers.Add(brPositionDic[positions[i]].Layer);
        //            //把串联块炸开
        //            brPositionDic[positions[i]].Explode(objs);
        //            //删除原来的块
        //            EntityOp.DelEntity(brPositionDic[positions[i]].ObjectId);
        //        }
        //        catch
        //        {
        //            Editor ed = CadEnv.GetEditor();
        //            ed.WriteMessage("块未炸开！");
        //        }
        //    }
        //    //块被完全炸开时
        //    if (objs.Count == positions.Count * 3)
        //    {
        //        int i = 0;
        //        foreach (var item in objs)
        //        {
        //            //修改块里多行文字的内容
        //            if (item is MText)
        //            {
        //                //修改区号
        //                MText mText = item as MText;
        //                //修改区号
        //                string text = mText.Contents;
        //                string[] ss = text.Split('区');
        //                mText.Contents = (i + 1).ToString() + "区" + ss[1];
        //                //创建一个新的集合存储三个object
        //                DBObjectCollection dBObject = new DBObjectCollection();
        //                dBObject.Add(objs[3 * i]);
        //                dBObject.Add(objs[3 * i + 1]);
        //                dBObject.Add(objs[3 * i + 2]);
        //                //创建新的块
        //                BlockReference block = new BlockReference(positions[i], EntityOp.AddBlock(dBObject, (i + 1).ToString(), positions[i]));
        //                //修改块的图层
        //                block.Layer = layers[i];
        //                EntityOp.AddEntity(block);
        //                i++;
        //            }
        //        }
        //    }
        //}


        public void SetAreaCode2()
        {
            var comparer = new CodeComparer();
            ConnectLocs.Sort(comparer);
            List<string> layers = new List<string>();
            var objs = new DBObjectCollection();
            List<int> codes = new List<int>();
            for (int i = 0; i < ConnectLocs.Count; i++)
            {
                var ent = PosConnects[ConnectLocs[i]];
                if (ent is BlockReference br)
                {
                    try
                    {
                        codes.Add(i);
                        layers.Add(br.Layer);
                        //把串联块炸开
                        br.Explode(objs);
                        EntityOp.DelEntity(br.ObjectId);
                    }
                    catch
                    {
                        Editor ed = CadEnv.GetEditor();
                        ed.WriteMessage("块未炸开！");
                    }
                }
                else if (ent is MText mText)
                {
                    ModifyText(mText.ObjectId, i);
                }
            }

            //块被完全炸开时
            if (objs.Count == codes.Count * 3)
            {
                int i = 0;
                foreach (var item in objs)
                {
                    //修改块里多行文字的内容
                    if (item is MText mText)
                    {
                        //修改区号
                        string text = mText.Contents;
                        string[] ss = text.Split('区');
                        mText.Contents = (codes[i] + 1).ToString() + "区" + ss[1];
                        //创建一个新的集合存储三个object
                        DBObjectCollection dBObject = new DBObjectCollection();
                        dBObject.Add(objs[3 * i]);
                        dBObject.Add(objs[3 * i + 1]);
                        dBObject.Add(objs[3 * i + 2]);
                        //创建新的块
                        BlockReference block = new BlockReference(ConnectLocs[i], EntityOp.AddBlock(dBObject, (i + 1).ToString(), ConnectLocs[i]));
                        //修改块的图层
                        block.Layer = layers[i];
                        EntityOp.AddEntity(block);
                        i++;
                    }
                }
            }

        }

        /// <summary>
        /// 修改串联块的区号
        /// </summary>
        /// <param name="mText"></param>
        /// <param name="areaCode"></param>
        public void ModifyText(ObjectId id, int areaCode)
        {
            var db = CadEnv.GetDataBase1();
            using (var trans = db.TransactionManager.StartTransaction())
            {
                var mText = trans.GetObject(id, OpenMode.ForWrite) as MText;
                //修改区号
                string text = mText.Contents;
                string[] ss = text.Split('区');
                mText.Contents = (areaCode + 1) + "区" + ss[1];
                trans.Commit();
            }
        }


        /// <summary>
        /// 插入电源引入点到指定位置
        /// </summary>
        //public void InsertPower()
        //{
        //    Editor ed = CadEnv.GetEditor();
        //    //遍历字典中键值对 
        //    foreach (KeyValuePair<Point3d, BlockReference> kv in brPositionDic)
        //    {
        //        DBObjectCollection objs = new DBObjectCollection();
        //        Point3d location = new Point3d();
        //        Line l1 = null;
        //        Line l2 = null;
        //        try
        //        {
        //            //将块炸开，并存储到集合中
        //            kv.Value.Explode(objs);
        //        }
        //        catch
        //        {
        //            ed.WriteMessage("块未炸开！");
        //        }
        //        //遍历单个块炸开后的集合
        //        foreach (var item in objs)
        //        {
        //            if (item is MText)
        //            {
        //                //获取多行文字位置
        //                MText text = item as MText;
        //                location = text.Location;
        //            }
        //            //两条直线任选一条
        //            if (item is Line)
        //            {
        //                //先赋值L1、再赋值L2
        //                if (l1 == null)
        //                {
        //                    l1 = item as Line;
        //                }
        //                else
        //                {
        //                    l2 = item as Line;
        //                }
        //            }
        //        }
        //        //获取车位出口方向
        //        Vector3d dir = kv.Key.GetVectorTo(location).GetNormal();
        //        Vector3d v1 = l1.StartPoint.GetVectorTo(l1.EndPoint);
        //        Vector3d v2 = l2.StartPoint.GetVectorTo(l2.EndPoint);
        //        Vector3d moveVec = new Vector3d();
        //        //点乘和叉乘符号相同
        //        if ((dir.DotProduct(v1) * dir.CrossProduct(v1).Z) > 0)
        //        {
        //            if (dir.DotProduct(v1) > 0)
        //            {
        //                v1 = v1.Negate();
        //            }
        //            moveVec = v1.GetNormal();
        //        }
        //        //符号不同
        //        else
        //        {
        //            if (dir.DotProduct(v2) > 0)
        //            {
        //                v2 = v2.Negate();
        //            }
        //            moveVec = v2.GetNormal();
        //        }
        //        //两两串联移动距离
        //        double moveDis = Math.Abs(l1.Delta.DotProduct(dir)) / 2;
        //        //三组串联移动距离
        //        Vector3d nor = dir.GetPerpendicularVector();
        //        if (dir.CrossProduct(nor).Z < 0)
        //        {
        //            nor = nor.Negate();
        //        }
        //        double dis = (l1.Length / 2) * Math.Abs(Math.Sin(v1.GetAngleTo(nor)));
        //        //电源引入点插入位置
        //        Point3d powerPosition = new Point3d();
        //        //针对单独串联
        //        if (kv.Value.Layer == LayerEnum.ParkArea1)
        //        {
        //            powerPosition = kv.Key.Add(moveVec.MultiplyBy(l1.Length / 2 + 500));
        //        }
        //        //针对两两串联
        //        if (kv.Value.Layer == LayerEnum.ParkArea2 || kv.Value.Layer == LayerEnum.ParkArea2Add)
        //        {
        //            powerPosition = kv.Key.Subtract(dir.MultiplyBy(moveDis));
        //        }
        //        if (kv.Value.Layer == LayerEnum.ParkArea3 || kv.Value.Layer == LayerEnum.ParkArea3Add)
        //        {
        //            //2500为暂定值
        //            powerPosition = kv.Key.Subtract(dir.MultiplyBy(dis)).Add(nor.MultiplyBy(2500));
        //        }
        //        //判断字典中是否包含电源引入点的坐标
        //        if (!powerPosAreaDic.ContainsKey(powerPosition))
        //        {
        //            powerPosAreaDic.Add(powerPosition, kv.Value);
        //        }

        //        //判断此电源引入点是否与现有重复,重复则不需要画
        //        if (!_powerPositions.Contains(powerPosition))
        //        {
        //            //从外部图纸中插入电源块
        //            string name = "Power";
        //            ObjectId id = DatabaseOp.ExistBlock(name);
        //            if (id == ObjectId.Null)
        //            {
        //                //id = DatabaseOp.AddBlockFromFile(Setting.PowerFileDir + name + ".dwg", name);
        //                id = DatabaseOp.AddBlockIntoLibrary(Setting.PowerFileDir + name + ".dwg", name);
        //            }
        //            BlockReference br = new BlockReference(powerPosition, id);
        //            LayerOp.AddLayer_safe(LayerEnum.Power, 255, 0, 0);
        //            //暂时将电源引入点放入Power图层中
        //            br.Layer = LayerEnum.Power;
        //            EntityOp.AddEntity(br);
        //        }
        //    }


        //}

        public void InsertPower2()
        {
            //如果存在电源引入点，则跳过
            if (Powers.Count == ConnectLocs.Count) return;
            Editor ed = CadEnv.GetEditor();
            //完整的串联块
            foreach (var integratedC in IntegratedConnects)
            {
                DBObjectCollection objs = new DBObjectCollection();
                var ens = new List<Entity>();
                try
                {
                    integratedC.Explode(objs);
                    foreach (var item in objs)
                    {
                        if (item is Entity ent)
                        {
                            ens.Add(ent);
                        }
                    }
                    var powerPos = GetInsertFromConnects(ens);
                    DrawPower(powerPos);
                }
                catch
                {
                    ed.WriteMessage("块未炸开！");
                }

            }

            //零散的串联块
            foreach (var scatteredC in ScatteredConnects)
            {
                var powerPos = GetInsertFromConnects(scatteredC);
                DrawPower(powerPos);
            }



        }

        /// <summary>
        /// 根据Position绘制电源引入点
        /// </summary>
        /// <param name="powerPosition"></param>
        public void DrawPower(Point3d powerPosition)
        {
            LayerOp.AddLayer_safe(LayerEnum.Power, 255, 0, 0);
            //从外部图纸中插入电源块
            string name = "Power";
            ObjectId id = DatabaseOp.ExistBlock(name);
            if (id == ObjectId.Null)
            {
                //id = DatabaseOp.AddBlockFromFile(Setting.PowerFileDir + name + ".dwg", name);
                id = DatabaseOp.AddBlockIntoLibrary(Setting.PowerFileDir + name + ".dwg", name);
            }
            BlockReference br = new BlockReference(powerPosition, id);

            //暂时将电源引入点放入Power图层中
            br.Layer = LayerEnum.Power;
            EntityOp.AddEntity(br);
        }

        public Point3d GetInsertFromConnects(List<Entity> connect)
        {
            Point3d textLoc = new Point3d();
            Line l1 = null;
            Line l2 = null;
            var gb = new GeomBase();
            MText mText = null;

            //遍历单个块炸开后的集合
            foreach (var item in connect)
            {
                if (item is MText)
                {
                    //获取多行文字位置
                    mText = item as MText;
                    textLoc = mText.Location;
                }
                //两条直线任选一条
                if (item is Line)
                {
                    //先赋值L1、再赋值L2
                    if (l1 == null)
                    {
                        l1 = item as Line;
                    }
                    else
                    {
                        l2 = item as Line;
                    }
                }
            }
            //求l1与l2交点
            var intersection = Converter.Point2d_to_Point3d(GeomAlgo.IntersectLineLine(l1, l2)[0]);
            //获取车位出口方向
            Vector3d dir = intersection.GetVectorTo(textLoc).GetNormal();
            Vector3d v1 = l1.StartPoint.GetVectorTo(l1.EndPoint);
            Vector3d v2 = l2.StartPoint.GetVectorTo(l2.EndPoint);
            Vector3d moveVec = new Vector3d();
            //点乘和叉乘符号相同
            if ((dir.DotProduct(v1) * dir.CrossProduct(v1).Z) > 0)
            {
                if (dir.DotProduct(v1) > 0)
                {
                    v1 = v1.Negate();
                }
                moveVec = v1.GetNormal();
            }
            //符号不同
            else
            {
                if (dir.DotProduct(v2) > 0)
                {
                    v2 = v2.Negate();
                }
                moveVec = v2.GetNormal();
            }

            //两两串联移动距离
            double moveDis = Math.Abs(l1.Delta.DotProduct(dir)) / 2;
            //三组串联移动距离
            Vector3d nor = dir.GetPerpendicularVector();
            if (dir.CrossProduct(nor).Z < 0)
            {
                nor = nor.Negate();
            }
            double dis = (l1.Length / 2) * Math.Abs(Math.Sin(v1.GetAngleTo(nor)));
            //电源引入点插入位置
            Point3d powerPosition = new Point3d();
            //针对单独串联
            if (mText.Layer == LayerEnum.ParkArea1)
            {
                powerPosition = intersection.Add(moveVec.MultiplyBy(l1.Length / 2 + 500));
            }
            //针对两两串联
            else if (mText.Layer == LayerEnum.ParkArea2 || mText.Layer == LayerEnum.ParkArea2Add)
            {
                powerPosition = intersection.Subtract(dir.MultiplyBy(moveDis));
            }
            else if (mText.Layer == LayerEnum.ParkArea3 || mText.Layer == LayerEnum.ParkArea3Add)
            {
                //2500为暂定值
                powerPosition = intersection.Subtract(dir.MultiplyBy(dis)).Add(nor.MultiplyBy(2500));
            }
            //室外机型
            else if (mText.Layer == LayerEnum.OutdoorConnect)
            {
                var ep = gb.ConnectFindEp(mText, Equips);
                powerPosition = intersection.Subtract(dir.MultiplyBy(moveDis)).Subtract(nor.MultiplyBy(GetDiffEquipDis(ep)));
            }
            return powerPosition;
        }

        /// <summary>
        /// 获取室外机型一个方向的移动距离
        /// </summary>
        /// <param name="ep"></param>
        /// <returns></returns>
        public double GetDiffEquipDis(EquipParam ep)
        {
            double dis = 0;
            double d = ep.m_width / ep.m_columnCount / 2;
            switch (ep.m_columnCount)
            {
                case 2:
                    dis = 2 * d;
                    break;
                case 3:
                    dis = 3 * d;
                    break;
                case 5:
                    dis = -d;
                    break;
                case 7:
                    dis = d;
                    break;
                case 8:
                    dis = 2 * d;
                    break;
                case 9:
                    dis = 3 * d;
                    break;
            }
            return dis;

        }


        public void MakeSymbol()
        {
            foreach (var cell in Setting._dataBag.m_cells)
            {
                cell.DrawSymbol();
            }

        }
        /// <summary>
        /// 获取已经“配对”的Cell之间的距离
        /// </summary>
        public void GetCellsDis()
        {
            Database db = CadEnv.GetDataBase1();
            //遍历配对的Cell
            foreach (KeyValuePair<Cell, List<Cell>> kv in _pairCells)
            {
                Cell cell = kv.Key;
                Point3d center1 = GeomAlgo.GetCenter(cell.l1.StartPoint, cell.l1.EndPoint);
                center1 = center1.Add(cell.m_direction.MultiplyBy(cell.m_ep.GetAisleErrorValue()));
                Point3d center2 = new Point3d();
                //双向出口才存在l2
                if (cell.m_isTwoHead)
                {
                    center2 = GeomAlgo.GetCenter(cell.l2.StartPoint, cell.l2.EndPoint);
                    center2 = center2.Subtract(cell.m_direction.MultiplyBy(cell.m_ep.GetAisleErrorValue()));
                }
                //定义键对应Cell的车长
                double carLength = cell.m_ep.m_carLength;
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    //选择更长的车长
                    if (kv.Value[i].m_ep.m_carLength > carLength)
                    {
                        carLength = kv.Value[i].m_ep.m_carLength;
                    }
                    //沿着Cell方向做指定长度射线，判交
                    Point3d endPoint1 = center1.Add(cell.m_direction.MultiplyBy(carLength + 800));
                    Line line1 = new Line(center1, endPoint1);
                    //画出来
                    //line1.Layer = LayerEnum.ParkRegionArrow;
                    //EntityOp.AddEntity(line1);
                    //添加尺寸标注1 
                    Vector3d nor1 = cell.m_direction.GetPerpendicularVector().GetNormal();
                    if (nor1.CrossProduct(cell.m_direction).Z > 0)
                    {
                        nor1 = nor1.Negate();
                    }
                    //尺寸标注位置
                    Point3d dimPt1 = GeomAlgo.GetCenter(center1, endPoint1).Add(nor1.MultiplyBy(400));
                    string dimText1 = ((int)center1.DistanceTo(endPoint1)).ToString();
                    AlignedDimension dim1 = new AlignedDimension(center1, endPoint1, dimPt1, dimText1, db.Dimstyle);
                    dim1.Layer = LayerEnum.SymbolAndDim;
                    EntityOp.AddEntity(dim1);

                    List<Point2d> interPts = new List<Point2d>();
                    interPts.AddRange(GeomAlgo.IntersectLineLine(line1, kv.Value[i].l1));
                    Line line2 = null;
                    if (cell.m_isTwoHead)
                    {
                        Point3d endPoint2 = center2.Subtract(cell.m_direction.MultiplyBy(carLength + 800));
                        line2 = new Line(center2, endPoint2);
                        //画出来
                        //line2.Layer = LayerEnum.ParkRegionArrow;
                        //EntityOp.AddEntity(line2);
                        //添加尺寸标注2
                        Vector3d nor2 = cell.m_direction.GetPerpendicularVector().GetNormal();
                        if (nor2.CrossProduct(cell.m_direction).Z < 0)
                        {
                            nor2 = nor2.Negate();
                        }
                        Point3d dimPt2 = GeomAlgo.GetCenter(center2, endPoint2).Add(nor2.MultiplyBy(400));
                        string dimText2 = ((int)center2.DistanceTo(endPoint2)).ToString();
                        AlignedDimension dim2 = new AlignedDimension(center2, endPoint2, dimPt2, dimText2, db.Dimstyle);
                        dim2.Layer = LayerEnum.SymbolAndDim;
                        EntityOp.AddEntity(dim2);

                        interPts.AddRange(GeomAlgo.IntersectLineLine(line2, kv.Value[i].l1));

                    }
                    if (kv.Value[i].m_isTwoHead)
                    {
                        interPts.AddRange(GeomAlgo.IntersectLineLine(line1, kv.Value[i].l2));
                        if (line2 != null)
                        {
                            interPts.AddRange(GeomAlgo.IntersectLineLine(line2, kv.Value[i].l2));
                        }
                    }
                    //有交点则赋值为false
                    if (interPts.Count != 0)
                    {
                        cell.lengthIsOk = false;
                        kv.Value[i].lengthIsOk = false;
                    }
                    //无交点则赋值为true
                    if (interPts.Count == 0)
                    {
                        cell.lengthIsOk = true;
                        kv.Value[i].lengthIsOk = true;
                    }
                }
            }
        }
        /// <summary>
        /// 获取墙和Cell的距离
        /// </summary>
        public void GetWall2CellDis()
        {
            Database db = CadEnv.GetDataBase1();
            //获取所有直线形式的墙
            FindAdsRegion fr = new FindAdsRegion();
            fr.GetWallsLines();
            //遍历无“对”的Cell
            foreach (var cell in _noPairCells)
            {
                EquipParam ep = cell.m_ep;
                //检测与墙之间的间距，因此通道误差值要除以2
                double lineLength = ep.m_carLength + 800 + ep.GetAisleErrorValue() / 2;
                List<Line> rays = Pnts2Rays(cell.startPts, cell.m_direction, lineLength);
                //声明点集存储交点
                List<Point2d> p2ds = new List<Point2d>();
                for (int i = 0; i < rays.Count; i++)
                {
                    //Cell的射线和墙壁判交
                    p2ds.AddRange(GeomAlgo.IntersectLineLines(rays[i], fr.m_wallLines));
                }
                //存在交点
                if (p2ds.Count != 0)
                {
                    //车长不OK
                    cell.lengthIsOk = false;
                    //遍历交点集
                    for (int j = 0; j < p2ds.Count; j++)
                    {
                        //点1是射线起点，再沿出口方向平移一段距离
                        Point3d line1Point = rays[j].StartPoint.Add(cell.m_direction.MultiplyBy(ep.GetAisleErrorValue() / 2));
                        //点2是交点
                        Point3d line2Point = Converter.Point2d_to_Point3d(p2ds[j]);
                        Vector3d nor = cell.m_direction.GetPerpendicularVector().GetNormal();
                        if (nor.CrossProduct(cell.m_direction).Z < 0)
                        {
                            nor = nor.Negate();
                        }
                        //设定标准摆放基点
                        Point3d dimPoint = GeomAlgo.GetCenter(line1Point, line2Point).Add(nor.MultiplyBy(400));
                        //尺寸标注的文字
                        string dimText = ((int)line1Point.DistanceTo(line2Point)).ToString();
                        AlignedDimension dim = new AlignedDimension(line1Point, line2Point, dimPoint, dimText, db.Dimstyle);
                        //设定图层为dim
                        dim.Layer = LayerEnum.SymbolAndDim;
                        EntityOp.AddEntity(dim);
                    }

                }
                if (p2ds.Count == 0)
                {
                    cell.lengthIsOk = true;
                }
            }
        }
        /// <summary>
        /// 两个cell垂直
        /// </summary>
        public void GetVerCellsDis()
        {
            List<Cell> cells = Setting._dataBag.m_cells;
            List<Line> cellLines = new List<Line>();
            for (int i = 0; i < cells.Count; i++)
            {
                cellLines.Add(cells[i].m_frontLine);
                cellLines.Add(cells[i].m_backLine);
                Line l1 = new Line(cells[i].m_frontLine.StartPoint, cells[i].m_backLine.StartPoint);
                Line l2 = new Line(cells[i].m_frontLine.EndPoint, cells[i].m_backLine.EndPoint);
                cellLines.Add(l1);
                cellLines.Add(l2);
            }
            foreach (var cell in cells)
            {
                //移除当前Cell的线段
                cellLines.Remove(cell.m_frontLine);
                cellLines.Remove(cell.m_backLine);
                cellLines.Remove(new Line(cell.m_frontLine.StartPoint, cell.m_backLine.StartPoint));
                cellLines.Remove(new Line(cell.m_frontLine.EndPoint, cell.m_backLine.EndPoint));
                //声明点集存储交点
                List<Point2d> p2ds = new List<Point2d>();
                for (int i = 0; i < cell.rays.Count; i++)
                {
                    p2ds.AddRange(GeomAlgo.IntersectLineLines(cell.rays[i], cellLines));
                }
                if (p2ds.Count != 0)
                {
                    cell.lengthIsOk = false;
                }
                //再添加回去
                cellLines.Add(cell.m_frontLine);
                cellLines.Add(cell.m_backLine);
                cellLines.Add(new Line(cell.m_frontLine.StartPoint, cell.m_backLine.StartPoint));
                cellLines.Add(new Line(cell.m_frontLine.EndPoint, cell.m_backLine.EndPoint));
            }

        }

        //没有“对”的Cell
        public List<Cell> _noPairCells = new List<Cell>();
        //配对的Cell
        public Dictionary<Cell, List<Cell>> _pairCells = null;

        /// <summary>
        /// 找到Cell与之配对的Cell
        /// </summary>
        /// <returns>Cell和与之配对的Cells</returns>
        public void FindPairCell()
        {
            //声明一个字典存储配对的Cell
            Dictionary<Cell, List<Cell>> pairCells = new Dictionary<Cell, List<Cell>>();
            //画射线，将Cell中属性赋值
            DrawRays();
            //Cells为图纸中已画出Equip处的Cell集合
            List<Cell> cells = Setting._dataBag.m_cells;
            for (int i = 0; i < cells.Count; i++)
            {
                //声明Cell链表，存储与Cell[i]配对的所有Cell
                List<Cell> pairCell = new List<Cell>();
                //再次遍历所有Cell，寻找配对Cell
                for (int j = 0; j < cells.Count; j++)
                {
                    //如果两个Cell相同，则跳过
                    if (j == i)
                    {
                        continue;
                    }
                    //声明二维点链表存储所有可能的交点
                    List<Point2d> intersectPts = new List<Point2d>();
                    intersectPts.AddRange(GeomAlgo.IntersectLineLines(cells[j].l1, cells[i].rays));
                    //如果存在l2
                    if (cells[j].l2 != null)
                    {
                        intersectPts.AddRange(GeomAlgo.IntersectLineLines(cells[j].l2, cells[i].rays));
                    }
                    //只要存在交点，则匹配成功！
                    if (intersectPts.Count != 0)
                    {
                        pairCell.Add(cells[j]);
                    }
                }
                //如果PairCell中没值，则此Cell无“对”
                if (pairCell.Count == 0)
                {
                    _noPairCells.Add(cells[i]);
                }
                //否则
                else
                {
                    //加入字典中
                    pairCells.Add(cells[i], pairCell);
                }
            }
            _pairCells = pairCells;
        }

        /// <summary>
        /// 遍历每个存在的Cell绘出对应的“射线”
        /// </summary>
        public void DrawRays()
        {
            foreach (var cell in Setting._dataBag.m_cells)
            {
                //如果cell未产生射线
                if (cell.rays.Count == 0)
                {
                    Vector3d dir = cell.m_direction;
                    //保证nor在dir左边
                    Vector3d nor = dir.GetPerpendicularVector().GetNormal();
                    if (dir.CrossProduct(nor).Z < 0)
                    {
                        nor = nor.Negate();
                    }
                    EquipParam ep = cell.m_ep;
                    //双出口Cell
                    if (cell.m_isTwoHead)
                    {
                        Point3d center1 = new Point3d();
                        Point3d center2 = new Point3d();
                        //摆放“01”系列车型时
                        if (ep.m_number == "01")
                        {
                            center1 = cell.GetCenter().Add(dir.MultiplyBy(ep.m_deep + ep.GetEquipToEquipDis() / 2));
                            center2 = cell.GetCenter().Subtract(dir.MultiplyBy(ep.m_deep + ep.GetEquipToEquipDis() / 2));
                        }
                        //摆放“04”系列车型时
                        if (ep.m_number == "04")
                        {
                            center1 = cell.GetCenter().Add(dir.MultiplyBy(ep.m_deep / 2));
                            center2 = cell.GetCenter().Subtract(dir.MultiplyBy(ep.m_deep / 2));
                        }
                        //定义Cell的两条直线
                        Point3d left1 = center1.Add(nor.MultiplyBy(ep.m_width / 2));
                        Point3d right1 = center1.Subtract(nor.MultiplyBy(ep.m_width / 2));
                        cell.l1 = new Line(left1, right1);
                        Point3d left2 = center2.Add(nor.MultiplyBy(ep.m_width / 2));
                        Point3d right2 = center2.Subtract(nor.MultiplyBy(ep.m_width / 2));
                        //此时l2存在
                        cell.l2 = new Line(left2, right2);
                        //沿dir方向做射线
                        cell.startPts.Add(center1);
                        cell.startPts.Add(left1);
                        cell.startPts.Add(right1);
                        //沿dir反向做射线
                        cell.startPts.Add(center2);
                        cell.startPts.Add(left2);
                        cell.startPts.Add(right2);
                    }
                    //不是双出口车位
                    else
                    {
                        //靠墙的Cell
                        Point3d center = new Point3d();
                        Point3d backLineCenter = GeomAlgo.GetCenter(cell.m_backLine.StartPoint, cell.m_backLine.EndPoint);
                        center = backLineCenter.Add(dir.MultiplyBy(ep.m_deep + ep.GetEquipToWallDis()));
                        //不靠墙的Cell
                        if (!cell.isContainWall)
                        {
                            center = cell.GetCenter().Add(dir.MultiplyBy(ep.m_deep / 2));
                        }
                        Point3d left = center.Add(nor.MultiplyBy(ep.m_width / 2));
                        Point3d right = center.Subtract(nor.MultiplyBy(ep.m_width / 2));
                        cell.l1 = new Line(left, right);
                        cell.startPts.Add(center);
                        cell.startPts.Add(left);
                        cell.startPts.Add(right);
                    }
                    //6000是过道最大长度，200是修正距离（暂定！）
                    double length = 6200;
                    //将射线列表赋给Cell
                    cell.rays = Pnts2Rays(cell.startPts, dir, length);
                }
            }
        }

        /// <summary>
        /// 给定点集和方向、长度后做"射线"
        /// </summary>
        /// <param name="pnts">点集</param>
        /// <param name="vector">方向</param>
        /// <returns>与点个数对应数量的直线</returns>
        public List<Line> Pnts2Rays(List<Point3d> pnts, Vector3d vector, double length)
        {
            List<Line> rays = new List<Line>();
            //遍历每个射线起点
            for (int i = 0; i < pnts.Count; i++)
            {
                //定义射线终点
                Point3d endPoint = pnts[i].Add(vector.MultiplyBy(length));
                if (i > 2)
                {
                    endPoint = pnts[i].Subtract(vector.MultiplyBy(length));
                }
                Line ray = new Line(pnts[i], endPoint);
                //ray.Layer = LayerEnum.ParkRegionArrow;
                //EntityOp.AddEntity(ray);
                rays.Add(ray);
            }
            return rays;
        }






    }
}
