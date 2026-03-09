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
using System.Data;
using System.IO;
using System.Text.RegularExpressions;

namespace XzPsh
{
    class EquipOp
    {
        //存储由于不同类型车型生成的剩余串联关系
        public List<BlockReference> _remanentConnects = new List<BlockReference>();

        //获取所有设备和串联块
        public List<Entity> _connects = new List<Entity>();
        public List<Entity> _equips;

        //是否为三个设备串联
        public bool isThreeConnect = false;
        //Equip统计表的表头部分
        public System.Data.DataTable _dt = new System.Data.DataTable();
        //Equip统计表集合（每个dt对应一个sheet）
        public List<System.Data.DataTable> _equipDts = null;


        /// <summary>
        /// 赋初始值 
        /// </summary>
        public void AssignInitialValue()
        {
            var ens = EntityOp.GetEntitiesOnLayer(LayerEnum.StaTable);
            foreach (var item in ens)
            {
                if (item is Table)
                {
                    var oldT = item as Table;
                    EntityOp.DelEntity(oldT.ObjectId);  //删掉旧的统计表
                }
                else if (item is BlockReference)
                {
                    var oldPower = item as BlockReference;
                    EntityOp.DelEntity(oldPower.ObjectId);  //删掉旧的电源引入点
                }
            }

            List<Entity> connects = new List<Entity>();

            //室内
            if (LayerOp.ExistLayerLike("ParkArea"))
            {
                _equips = EntityOp.GetEntitiesOnLayer(LayerEnum.ParkRegion);

                connects = EntityOp.GetEntitiesOnLayerLike("ParkArea");
            }
            //室外
            else if (LayerOp.ExistLayer(LayerEnum.OutdoorCar))
            {
                _equips = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorCar);

                connects = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorConnect);
            }

            foreach (var connect in connects)
            {
                if (connect is BlockReference || connect is MText)
                {
                    _connects.Add(connect);
                }
            }

            //对串联块按照区号进行排序
            _connects = _connects.OrderBy(entity =>
           {
               //按照区号排序
               int areaCode = 0;
               if (entity is MText mtext)
               {
                   string pattern = @"(\d+)区";
                   Match match = Regex.Match(mtext.Contents, pattern);
                   int.TryParse(match.Groups[1].Value, out areaCode);
               }
               else if (entity is BlockReference blockRef)
               {
                   int.TryParse(blockRef.Name, out areaCode);
               }
               return areaCode;
           }).ToList();
        }


        /// <summary>
        /// 手动串联操作
        /// </summary>
        public void Partition()
        {
            //选择对象,即设备
            SelectObject selectObject = new SelectObject();
            Entity ent1 = selectObject.SelectEntity("请选择第一个串联对象");
            Entity ent2 = selectObject.SelectEntity("请选择第二个串联对象");
            GeomBase gb = new GeomBase();
            if (ent1 is BlockReference && ent2 is BlockReference)
            {
                //单个设备串联
                if (ent1 == ent2)
                {
                    LayerOp.AddLayer_safe(LayerEnum.ParkArea1, 255, 255, 255);
                    BlockReference br = ent1 as BlockReference;
                    ConnectEquip(br);
                }
                //两个设备或三个
                else
                {
                    BlockReference br1 = ent1 as BlockReference;
                    BlockReference br2 = ent2 as BlockReference;
                    //设备宽度
                    double width = gb.EquipFindCell(br1).m_ep.m_width;
                    double dis = br1.Position.DistanceTo(br2.Position);
                    //如果两个块之间距离大于两个设备宽，则为三个串联
                    if (dis > 2 * width)
                    {
                        isThreeConnect = true;
                        LayerOp.AddLayer_safe(LayerEnum.ParkArea3, 255, 255, 255);
                        LayerOp.AddLayer_safe(LayerEnum.ParkArea3Add, 255, 255, 255);
                    }
                    else
                    {
                        LayerOp.AddLayer_safe(LayerEnum.ParkArea2, 255, 255, 255);
                        LayerOp.AddLayer_safe(LayerEnum.ParkArea2Add, 255, 255, 255);
                    }
                    ConnectEquip(br1, br2);
                }
            }
        }


        public List<System.Data.DataTable> EquipDataTable()
        {
            _dt.TableName = "区位对照表";
            //加入若干列         ***列名不能重复
            _dt.Columns.Add("系统区号", typeof(int));
            _dt.Columns.Add("方案图区号", typeof(string));
            _dt.Columns.Add("车长", typeof(int));
            _dt.Columns.Add("车宽", typeof(int));
            _dt.Columns.Add("车高", typeof(double));
            _dt.Columns.Add("载重", typeof(double));
            _dt.Columns.Add("车位数", typeof(int));
            _dt.Columns.Add("边梁宽度", typeof(double));
            _dt.Columns.Add("车板内径", typeof(double));
            //用于存储用过的机型编号
            Setting._dataBag._assembleEquip = new List<string>();
            //遍历设备集合，将设备编号加进去
            for (int i = 0; i < _equips.Count; i++)
            {
                BlockReference equip = null;
                if (_equips[i] is BlockReference)
                {
                    equip = _equips[i] as BlockReference;
                    if (!Setting._dataBag._assembleEquip.Contains(equip.Name))
                    {
                        //如果不包含，则把该机型的编号加进去
                        Setting._dataBag._assembleEquip.Add(equip.Name);
                    }
                }
            }
            //声明数据表集合
            List<System.Data.DataTable> dts = new List<System.Data.DataTable>();
            for (int i = 0; i < 15; i++)
            {
                if (_connects.Count != 0)
                {
                    System.Data.DataTable table1 = _dt.Copy();
                    System.Data.DataTable table = null;
                    //室内
                    if (LayerOp.ExistLayerLike("ParkArea"))
                    {
                        table = GetDataTableContent1(table1);
                    }
                    else if (LayerOp.ExistLayerLike(LayerEnum.OutdoorCar))
                    {
                        table = GetDataTableContent2(table1);
                    }
                    if (table != null) dts.Add(table);
                }
                else
                {
                    break;
                }
            }
            //将此时的值赋给该字段
            _equipDts = dts;
            return dts;
        }

        /// <summary>
        /// 获取Excel表中数据表的内容   室内
        /// </summary>
        /// <param name="dt">数据表</param>
        /// <param name="connects">串联块</param>
        /// <returns></returns>
        public System.Data.DataTable GetDataTableContent1(System.Data.DataTable table1)
        {
            List<Entity> ens = new List<Entity>();
            GeomBase gb = new GeomBase();
            string carType = null;
            int carCount = 0;

            //定义五个数组
            var areaNums = ModifyParam.AreaNumsStack.ToArray().ToList();
            var heightNums = ModifyParam.HeightStack.ToArray().ToList();
            var weightNums = ModifyParam.WeightStack.ToArray().ToList();
            var widthNums = ModifyParam.WidthStack.ToArray().ToList();
            var radiusNums = ModifyParam.RadiusStack.ToArray().ToList();

            //从后向前遍历
            for (int i = _connects.Count - 1; i >= 0; i--)
            {
                //每次循环创建新的一行
                DataRow dr = table1.NewRow();
                var connect = _connects[i];
                var areaCode = GetAreacodeFromConnect(connect);

                //操作上述四个参数数组
                while (true)
                {
                    if (areaCode >= areaNums[1] && areaCode <= areaNums[0])
                    {
                        break;
                    }
                    //移除元素
                    areaNums.RemoveAt(0);
                    areaNums.RemoveAt(0);
                    heightNums.RemoveAt(0);
                    weightNums.RemoveAt(0);
                    widthNums.RemoveAt(0);
                    radiusNums.RemoveAt(0);
                }

                Cell cell = gb.ConnectFindCell(connect, _equips);
                if (cell != null)
                {
                    //获取第一个车型种类
                    carType ??= cell.m_ep.m_type;
                    //将不同车型分类
                    if (cell.m_ep.m_type == carType)
                    {
                        //依次为各列赋值  
                        dr[1] = areaCode;
                        dr[2] = cell.m_ep.m_carLength;
                        dr[3] = cell.m_ep.m_carWidth;
                        dr[4] = heightNums[0];
                        dr[5] = weightNums[0];
                        dr[6] = Statistics.GetCarFromConnect(connect);
                        //把该车型所有提供的车位数加到一起
                        carCount += (int)dr[6];
                        dr[7] = widthNums[0];
                        dr[8] = radiusNums[0];

                        table1.Rows.Add(dr);
                        ens.Add(connect);
                    }
                    //不同车型则把串联块放到剩余串联块集合中
                }
            }

            //单独为系统区号赋值
            int systemCode = table1.Rows.Count;
            for (int i = 0; i < table1.Rows.Count; i++)
            {
                table1.Rows[i][0] = systemCode--;
            }

            //移除链表中元素
            for (int i = 0; i < ens.Count; i++)
            {
                _connects.Remove(ens[i]);
            }
            //当字典中不包含此键时，才能加进去
            if (!Setting._dataBag._carTypeCount.ContainsKey(carType))
            {
                Setting._dataBag._carTypeCount.Add(carType, carCount);
            }
            //根据第二列将所有行进行排序
            // table1.Select(null, table1.Columns[1].ColumnName);
            return table1;
        }

        /// <summary>
        /// 获取Excel表中数据表的内容   室外
        /// </summary>
        /// <param name="table1"></param>
        /// <returns></returns>
        public System.Data.DataTable GetDataTableContent2(System.Data.DataTable table1)
        {
            List<Entity> ens = new List<Entity>();
            GeomBase gb = new GeomBase();
            string carType = null;
            int carCount = 0;
            //从后向前遍历
            for (int i = _connects.Count - 1; i >= 0; i--)
            {
                //每次循环创建新的一行
                DataRow dr = table1.NewRow();
                var connect = _connects[i];
                var areaCode = GetAreacodeFromConnect(connect);

                var ep = gb.ConnectFindEp(connect, _equips);
                if (ep.m_name != null)
                {
                    //获取第一个车型种类
                    carType ??= ep.m_type;
                    //将不同车型分类
                    if (ep.m_type == carType)
                    {
                        //依次为各列赋值  
                        dr[1] = areaCode;
                        dr[2] = ep.m_carLength;
                        dr[3] = ep.m_carWidth;
                        dr[4] = DataBag.CarHeight;
                        dr[5] = DataBag.CarWeight;
                        dr[6] = Statistics.GetCarFromConnect(connect);
                        //把该车型所有提供的车位数加到一起
                        carCount += (int)dr[6];
                        dr[7] = DataBag.BeamWidth;
                        dr[8] = DataBag.Radius;

                        table1.Rows.Add(dr);
                        ens.Add(connect);
                    }
                }
            }

            //单独为系统区号赋值
            int systemCode = table1.Rows.Count;
            for (int i = 0; i < table1.Rows.Count; i++)
            {
                table1.Rows[i][0] = systemCode--;
            }

            for (int i = 0; i < ens.Count; i++)
            {
                _connects.Remove(ens[i]);
            }
            //当字典中不包含此键时，才能加进去
            if (!Setting._dataBag._carTypeCount.ContainsKey(carType))
            {
                Setting._dataBag._carTypeCount.Add(carType, carCount);
            }
            return table1;
        }

        /// <summary>
        /// 从串联块获取区号
        /// </summary>
        /// <param name="connect"></param>
        /// <returns></returns>
        public int GetAreacodeFromConnect(Entity connect)
        {
            string name = null;
            int areaCode;
            if (connect is BlockReference br)
            {
                //串联块的名字是区号
                name = br.Name;
            }
            //串联块是多行文字
            else
            {
                string input = (connect as MText).Text;
                string pattern = @"(\d+)区";
                Match match = Regex.Match(input, pattern);
                name = match.Groups[1].Value;
            }
            //将区号转为int类型，便于排序
            int.TryParse(name, out areaCode);
            return areaCode;
        }

        /// <summary>
        /// 设备串联执行函数
        /// </summary>
        public void ConnectEquip(BlockReference br1, BlockReference br2)
        {
            int areaEquipCount = 0;
            Point3d centerPt = GeomAlgo.GetCenter(br1.Position, br2.Position);
            GeomBase gb = new GeomBase();
            if (br1 != null && br2 != null)
            {
                //找到两个Equip对应的cell
                Cell cell1 = gb.EquipFindCell(br1);
                Cell cell2 = gb.EquipFindCell(br2);
                //获取两个Equip的参数
                EquipParam ep1 = cell1.m_ep;
                EquipParam ep2 = cell2.m_ep;
                string putLayer = null;
                //两个块可以被串联才执行
                if (CanBeConnected(br1, br2))
                {
                    //可以串联时，将中心不在一条直线上的模块更新位置
                    UpdateEquipLoc(isThreeConnect, br1, br2);
                    //判断两个块串联能否增加车位
                    if (CanAddCar(br1, br2))
                    {
                        areaEquipCount = Statistics.CalCarCount(ep1) + Statistics.CalCarCount(ep2) + Statistics.CalConAddCount(ep1);
                        LayerOp.SetAsCLayer(LayerEnum.ParkArea2Add);
                        putLayer = LayerEnum.ParkArea2Add;
                        //如果是3个串联，车位数需要重新计算
                        if (isThreeConnect)
                        {
                            //中间的Cell
                            Cell cell3 = gb.FindMiddleCell(br1, br2);
                            areaEquipCount = Statistics.CalCarCount(ep1) + Statistics.CalCarCount(ep2) + Statistics.CalCarCount(cell3.m_ep) + Statistics.CalConAddCount2(ep1);
                            isThreeConnect = false;
                            LayerOp.SetAsCLayer(LayerEnum.ParkArea3Add);
                            putLayer = LayerEnum.ParkArea3Add;
                        }
                    }
                    //串联后车位数不增加
                    else
                    {
                        areaEquipCount = Statistics.CalCarCount(ep1) + Statistics.CalCarCount(ep2);
                        LayerOp.SetAsCLayer(LayerEnum.ParkArea2);
                        putLayer = LayerEnum.ParkArea2;
                        //如果是3个串联，车位数需要重新计算
                        if (isThreeConnect)
                        {
                            //中间的Cell
                            Cell cell3 = gb.FindMiddleCell(br1, br2);
                            areaEquipCount = Statistics.CalCarCount(ep1) + Statistics.CalCarCount(ep2) + Statistics.CalCarCount(cell3.m_ep);
                            isThreeConnect = false;
                            LayerOp.SetAsCLayer(LayerEnum.ParkArea3);
                            putLayer = LayerEnum.ParkArea3;
                        }
                    }
                    //两个Equip出口朝向相同才能串联
                    Vector3d dir = cell1.m_direction;
                    Vector3d vec = br1.Position.GetVectorTo(br2.Position).GetNormal();
                    //常规串联的两个Equip
                    Point3d cornerPt1 = br1.Position.Subtract(vec.MultiplyBy(ep1.m_width / 2)).Subtract(dir.MultiplyBy(ep1.m_deep / 2));
                    Point3d cornerPt2 = br2.Position.Add(vec.MultiplyBy(ep2.m_width / 2)).Add(dir.MultiplyBy(ep2.m_deep / 2));
                    Point3d cornerPt3 = br1.Position.Subtract(vec.MultiplyBy(ep1.m_width / 2)).Add(dir.MultiplyBy(ep1.m_deep / 2));
                    Point3d cornerPt4 = br2.Position.Add(vec.MultiplyBy(ep2.m_width / 2)).Subtract(dir.MultiplyBy(ep2.m_deep / 2));
                    //定义区号：现有串联关系个数+1
                    int areaCode = GetAreaCode();
                    if (ep1.m_number != "04")
                    {
                        Line cornerLine1 = new Line(cornerPt1, cornerPt2);
                        Line cornerLine2 = new Line(cornerPt3, cornerPt4);
                        //线宽加粗
                        cornerLine1.LineWeight = LineWeight.LineWeight030;
                        cornerLine2.LineWeight = LineWeight.LineWeight030;
                        //定义多行文字显示区域车型信息
                        var content = areaCode + "区 " + ep1.m_type + "-" + areaEquipCount;
                        var loc = centerPt.Add(dir.MultiplyBy(ep1.m_deep / 1.5));
                        var text = CreateText(loc, content, cell1);

                        //对于双出口复制的块，更换摆放位置
                        if (cell1._copyBlock == br1 || cell2._copyBlock == br2)
                        {
                            text.Location = centerPt.Subtract(dir.MultiplyBy(ep1.m_deep / 1.5));
                        }
                        DrawConnect(cornerLine1, cornerLine2, text, areaCode.ToString(), putLayer);
                    }
                    else
                    {
                        Point3d cornerPt5 = br1.Position.Subtract(vec.MultiplyBy(ep1.m_width / 2));
                        Point3d cornerPt6 = br2.Position.Add(vec.MultiplyBy(ep1.m_width / 2));
                        Line cornerLine1 = new Line(cornerPt2, cornerPt5);
                        Line cornerLine2 = new Line(cornerPt3, cornerPt6);
                        Line cornerLine3 = new Line(cornerPt4, cornerPt5);
                        Line cornerLine4 = new Line(cornerPt1, cornerPt6);
                        //线宽加粗
                        cornerLine1.LineWeight = LineWeight.LineWeight030;
                        cornerLine2.LineWeight = LineWeight.LineWeight030;
                        cornerLine3.LineWeight = LineWeight.LineWeight030;
                        cornerLine4.LineWeight = LineWeight.LineWeight030;
                        //content中车位数/2
                        var content1 = areaCode + "区 " + ep1.m_type + "-" + areaEquipCount / 2;
                        var loc1 = centerPt.Add(dir.MultiplyBy(ep1.m_deep / 1.5));
                        var text1 = CreateText(loc1, content1, cell1);
                        DrawConnect(cornerLine1, cornerLine2, text1, areaCode.ToString(), putLayer);
                        areaCode = GetAreaCode();
                        var content2 = areaCode + "区 " + ep1.m_type + "-" + areaEquipCount / 2;
                        var loc2 = centerPt.Subtract(dir.MultiplyBy(ep1.m_deep / 1.5));
                        var text2 = CreateText(loc2, content2, cell1);
                        DrawConnect(cornerLine3, cornerLine4, text2, areaCode.ToString(), putLayer);
                    }
                }
                else
                {
                    MessageBox.Show("当前选择的设备不能串联！请重试");
                }
            }
        }

        /// <summary>
        /// 串联车位的重载方法：针对单独Equip
        /// </summary>
        /// <param name="br"></param>
        public void ConnectEquip(BlockReference br)
        {
            int areaEquipCount = 0;
            LayerOp.SetAsCLayer(LayerEnum.ParkArea1);
            GeomBase gb = new GeomBase();
            if (br != null)
            {
                string putLayer = LayerEnum.ParkArea1;
                Cell cell = gb.EquipFindCell(br);
                EquipParam ep = cell.m_ep;
                Vector3d dir = cell.m_direction;
                Vector3d nor = dir.GetPerpendicularVector().GetNormal();
                if (nor.CrossProduct(dir).Z > 0)
                {
                    nor = nor.Negate();
                }
                Point3d cornerPt1 = br.Position.Subtract(nor.MultiplyBy(ep.m_width / 2)).Subtract(dir.MultiplyBy(ep.m_deep / 2));
                Point3d cornerPt2 = br.Position.Add(nor.MultiplyBy(ep.m_width / 2)).Add(dir.MultiplyBy(ep.m_deep / 2));
                Point3d cornerPt3 = br.Position.Subtract(nor.MultiplyBy(ep.m_width / 2)).Add(dir.MultiplyBy(ep.m_deep / 2));
                Point3d cornerPt4 = br.Position.Add(nor.MultiplyBy(ep.m_width / 2)).Subtract(dir.MultiplyBy(ep.m_deep / 2));
                //定义区号：现有串联关系个数+1
                int areaCode = GetAreaCode();
                areaEquipCount = Statistics.CalCarCount(ep);
                if (ep.m_number != "04")
                {
                    Line conerLine1 = new Line(cornerPt1, cornerPt2);
                    Line conerLine2 = new Line(cornerPt3, cornerPt4);
                    //线宽加粗
                    conerLine1.LineWeight = LineWeight.LineWeight030;
                    conerLine2.LineWeight = LineWeight.LineWeight030;

                    var loc = br.Position.Add(dir.MultiplyBy(ep.m_deep / 1.5 + 500));
                    var content = areaCode + "区 " + ep.m_type + "-" + areaEquipCount;
                    var text = CreateText(loc, content, cell);

                    if (cell._copyBlock != null)
                    {
                        //对于复制的块，重新调整位置
                        if (cell._copyBlock.Position == br.Position)
                        {
                            text.Location = br.Position.Subtract(dir.MultiplyBy(ep.m_deep / 1.5 + 500));
                        }
                    }
                    DrawConnect(conerLine1, conerLine2, text, areaCode.ToString(), putLayer);
                }
                else
                {
                    var cornerPt5 = br.Position.Subtract(nor.MultiplyBy(ep.m_width / 2));
                    var cornerPt6 = br.Position.Add(nor.MultiplyBy(ep.m_width / 2));
                    Line cornerLine1 = new Line(cornerPt2, cornerPt5);
                    Line cornerLine2 = new Line(cornerPt3, cornerPt6);
                    Line cornerLine3 = new Line(cornerPt4, cornerPt5);
                    Line cornerLine4 = new Line(cornerPt1, cornerPt6);
                    //线宽加粗
                    cornerLine1.LineWeight = LineWeight.LineWeight030;
                    cornerLine2.LineWeight = LineWeight.LineWeight030;
                    cornerLine3.LineWeight = LineWeight.LineWeight030;
                    cornerLine4.LineWeight = LineWeight.LineWeight030;
                    //content中车位数/2
                    var content1 = areaCode + "区 " + ep.m_type + "-" + areaEquipCount / 2;
                    var loc1 = br.Position.Add(dir.MultiplyBy(ep.m_deep / 1.5 + 500));
                    var text1 = CreateText(loc1, content1, cell);
                    DrawConnect(cornerLine1, cornerLine2, text1, areaCode.ToString(), putLayer);
                    areaCode = GetAreaCode();
                    var content2 = areaCode + "区 " + ep.m_type + "-" + areaEquipCount / 2;
                    var loc2 = br.Position.Subtract(dir.MultiplyBy(ep.m_deep / 1.5 + 500));
                    var text2 = CreateText(loc2, content2, cell);
                    DrawConnect(cornerLine3, cornerLine4, text2, areaCode.ToString(), putLayer);
                }
            }
        }

        /// <summary>
        /// 创建串联块的多行文字
        /// </summary>
        /// <param name="loc">位置</param>
        /// <param name="content">内容</param>
        /// <returns></returns>
        private MText CreateText(Point3d loc, string content, Cell cell)
        {
            var text = new MText
            {
                //定义多行文字的高度、宽度、位置等属性
                Location = loc,
                Contents = content + "车位",
                TextHeight = 648,
                Width = 10000,
                Attachment = AttachmentPoint.MiddleCenter,
                LineWeight = LineWeight.LineWeight030,
                TextStyleId = Setting.BlackFont
            };
            //PJS2机型单独适配
            if (cell.m_ep.m_type == EquipEnum._H2)
            {
                text.Contents = content + "组";
            }
            //修正文字摆放角度
            if (cell.m_direction == Vector3d.YAxis || cell.m_direction == Vector3d.YAxis.Negate())
            {
                text.Rotation = 0;
            }
            else
            {
                text.Rotation = cell.GetRotationAngle() - Math.PI;
            }
            return text;
        }

        /// <summary>
        /// 绘制串联块
        /// </summary>
        /// <param name="cornerL1">对角线1</param>
        /// <param name="cornerL2">对角线2</param>
        /// <param name="text">文本</param>
        /// <param name="areaCode">区号</param>
        private void DrawConnect(Line cornerL1, Line cornerL2, MText text, string areaCode, string putLayer)
        {
            DBObjectCollection objs = new DBObjectCollection();
            objs.Add(text);
            objs.Add(cornerL1);
            objs.Add(cornerL2);
            Point3d position = GeomAlgo.GetCenter(cornerL1.StartPoint, cornerL1.EndPoint);
            //将多行文字、两条对角线作为一个块插入到数据库中      ***块名代表区号
            BlockReference block = new BlockReference(position, EntityOp.AddBlock(objs, areaCode.ToString(), position));
            EntityOp.AddEntity(block, putLayer);
        }

        /// <summary>
        /// 根据机型种类获取对应的串联条件的设定值
        /// </summary>
        /// <param name="ep">设备参数</param>
        /// <returns></returns>
        public double ConnectValue(EquipParam ep)
        {
            double distance = 0;
            if (ep.m_type == EquipEnum._A2)
            {
                distance = ep.m_carLength + 300;
            }
            if (ep.m_type == EquipEnum._A3)
            {
                distance = ep.m_carLength + 800;
            }
            return distance;
        }

        /// <summary>
        /// 获取串联时的区号
        /// </summary>
        /// <returns></returns>
        public int GetAreaCode()
        {
            int areaCode = 0;
            List<Entity> connects = EntityOp.GetEntitiesOnLayerLike("_ParkArea");
            List<string> names = new List<string>();
            for (int i = 0; i < connects.Count(); i++)
            {
                if (connects[i] is BlockReference == false)
                {
                    continue;
                }
                BlockReference block1 = connects[i] as BlockReference;
                names.Add(block1.Name);
            }
            for (int i = 1; i < connects.Where(x => x is BlockReference).Count() + 1; i++)
            {
                //判断names链表中是否包含各个区号
                if (!names.Contains(i.ToString()))
                {
                    areaCode = i;
                    break;
                }
            }
            //如果area==0，则证明上方if语句未执行
            if (areaCode == 0)
            {
                areaCode = connects.Where(x => x is BlockReference).Count() + 1;
            }
            return areaCode;
        }
        /// <summary>
        /// 摆放完车位进行自动串联
        /// </summary>
        /// <param name="wnd">裁剪窗口</param>
        public void AutoConnect(ClipWnd wnd)
        {
            //找出裁剪窗口内所有“已画出车位”的cell
            List<Cell> cells = wnd._cellsInWnd.FindAll(x => x.isDraw == true);
            if (cells.Count != 0)
            {
                //获取当前裁剪窗口设备的序号（01、02、03、04）
                string epNumber = cells[0].m_ep.m_number;
                //存储Cell对应的Block
                List<BlockReference> _blocks = new List<BlockReference>();
                //存储背靠背车型（单列情况）复制的Block
                List<BlockReference> _copyBlocks = new List<BlockReference>();
                for (int i = 0; i < cells.Count; i++)
                {
                    _blocks.Add(cells[i]._block);
                    if (cells[i]._copyBlock != null)
                    {
                        _copyBlocks.Add(cells[i]._copyBlock);
                    }
                }
                //判断是否存在复制的块
                bool isNull = _copyBlocks.Count == 0;
                //3组串联
                if (wnd._isThreeConnect)
                {
                    //单列
                    if (epNumber == "01")
                    {
                        ThreeAutoConnect(_blocks);
                        //复制块串联
                        if (!isNull)
                        {
                            ThreeAutoConnect(_copyBlocks);
                        }
                    }
                    //重列
                    if (epNumber == "02" || epNumber == "03")
                    {
                        if (wnd._repeatedColCon)
                        {
                            TwoAutoConnect(_blocks);
                        }
                        else
                        {
                            OneAutoConnect(_blocks);
                        }
                    }

                    if (epNumber == "04")
                    {
                        ThreeAutoConnect(_blocks);
                    }
                }
                //2组串联
                else if (wnd._isTwoConnect)
                {
                    if (epNumber == "01")
                    {
                        TwoAutoConnect(_blocks);
                        if (!isNull)
                        {
                            TwoAutoConnect(_copyBlocks);
                        }
                    }
                    if (epNumber == "02" || epNumber == "03")
                    {
                        if (wnd._repeatedColCon)
                        {
                            TwoAutoConnect(_blocks);
                        }
                        else
                        {
                            OneAutoConnect(_blocks);
                        }
                    }

                    if (epNumber == "04")
                    {
                        TwoAutoConnect(_blocks);
                    }
                }
                //单独串联
                else if (wnd._isOneConnect)
                {
                    if (epNumber == "01")
                    {
                        OneAutoConnect(_blocks);
                        if (!isNull)
                        {
                            OneAutoConnect(_copyBlocks);
                        }
                    }
                    if (epNumber == "02" || epNumber == "03")
                    {
                        if (wnd._repeatedColCon)
                        {
                            TwoAutoConnect(_blocks);
                        }
                        else
                        {
                            OneAutoConnect(_blocks);
                        }
                    }

                    if (epNumber == "04")
                    {
                        OneAutoConnect(_blocks);
                    }
                }
            }
        }
        /// <summary>
        /// 3组自动串联
        /// </summary>
        /// <param name="wndCells"></param>
        public void ThreeAutoConnect(List<BlockReference> blocks)
        {
            var blockCount = blocks.Count;
            //一个块
            if (blockCount == 1)
            {
                ConnectEquip(blocks[0]);
                return;
            }
            //两个块
            else if (blockCount == 2)
            {
                //如果两个块可以串联，则两两串联
                if (CanBeConnected(blocks[0], blocks[1]))
                {
                    ConnectEquip(blocks[0], blocks[1]);
                }
                else
                {
                    ConnectEquip(blocks[0]);
                    ConnectEquip(blocks[1]);
                }
                return;
            }
            //多个块
            else
            {
                while (blocks.Count != 0)
                {
                    //表中块的数量为1，直接串联
                    if (blocks.Count == 1)
                    {
                        ConnectEquip(blocks[0]);
                        blocks.RemoveAt(0);
                    }
                    //表中块的数量为2
                    else if (blocks.Count == 2)
                    {
                        //如果两个块可以串联，则两两串联
                        if (CanBeConnected(blocks[0], blocks[1]))
                        {
                            ConnectEquip(blocks[0], blocks[1]);
                        }
                        else
                        {
                            ConnectEquip(blocks[0]);
                            ConnectEquip(blocks[1]);
                        }
                        blocks.RemoveAt(1);
                        blocks.RemoveAt(0);
                    }
                    else
                    {
                        var b1 = CanBeConnected(blocks[0], blocks[1]);
                        var b2 = CanBeConnected(blocks[1], blocks[2]);
                        if (b1 && b2)
                        {
                            //三个串联
                            isThreeConnect = true;
                            LayerOp.AddLayer_safe(LayerEnum.ParkArea3, 255, 255, 255);
                            LayerOp.AddLayer_safe(LayerEnum.ParkArea3Add, 255, 255, 255);
                            ConnectEquip(blocks[0], blocks[2]);
                            blocks.RemoveAt(2);
                            blocks.RemoveAt(1);
                            blocks.RemoveAt(0);
                        }
                        //b1是假，b2是真
                        else if (!b1 && b2)
                        {
                            ConnectEquip(blocks[0]);
                            blocks.RemoveAt(0);
                        }
                        else if (!b1 && !b2)
                        {
                            ConnectEquip(blocks[0]);
                            ConnectEquip(blocks[1]);
                            blocks.RemoveAt(1);
                            blocks.RemoveAt(0);
                        }
                        else
                        {
                            ConnectEquip(blocks[0], blocks[1]);
                            blocks.RemoveAt(1);
                            blocks.RemoveAt(0);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 2组自动串联
        /// </summary>
        /// <param name="wndCells"></param>
        public void TwoAutoConnect(List<BlockReference> blocks)
        {
            for (int i = 0; i < blocks.Count; i++)
            {

                //如果这两个可以串联
                if (i + 1 < blocks.Count)
                {
                    if (CanBeConnected(blocks[i], blocks[i + 1]))
                    {
                        ConnectEquip(blocks[i], blocks[i + 1]);
                        i++;
                    }
                    else
                    {
                        ConnectEquip(blocks[i]);
                    }
                }
                else
                {
                    ConnectEquip(blocks[i]);
                }
            }
        }
        /// <summary>
        /// 单独串联
        /// </summary>
        /// <param name="wndCells"></param>
        public void OneAutoConnect(List<BlockReference> blocks)
        {
            for (int i = 0; i < blocks.Count; i++)
            {
                ConnectEquip(blocks[i]);
            }

        }

        /// <summary>
        /// 判断两个Equip块能否被串联起来
        /// </summary>
        /// <param name="br1"></param>
        /// <param name="br2"></param>
        /// <returns>可串联为true，否则为false</returns>
        public bool CanBeConnected(BlockReference br1, BlockReference br2)
        {
            bool b = false;
            //两个块都不为空
            if (br1 != null && br2 != null)
            {
                GeomBase gb = new GeomBase();
                //寻找各自的Cell
                Cell c1 = gb.EquipFindCell(br1);
                Cell c2 = gb.EquipFindCell(br2);
                if (c1 == null || c2 == null)
                {
                    return b;
                }
                Line l = new Line(br1.Position, br2.Position);
                //此时获取已存在的fr对象
                FindAdsRegion fr = FindAdsRegion.GetSingle();
                //与墙是否相交
                bool isIntersWall = GeomAlgo.IsLineLinesIntersect(l, fr.m_wallLines);
                //设备编号是否相同
                string name1 = c1.m_ep.m_name;
                string name2 = c2.m_ep.m_name;
                string num1 = string.Concat(name1.Substring(0, 2), name1.Substring(4));
                string num2 = string.Concat(name2.Substring(0, 2), name2.Substring(4));
                bool isSameNum = num1 == num2;
                //出口方向相同
                bool isSameDir = c1.m_direction == c2.m_direction;
                if (!isIntersWall && isSameNum && isSameDir)
                {
                    b = true;
                }
            }
            return b;
        }
        /// <summary>
        /// 判断两个可串联车位，串联后车位是否增加
        /// </summary>
        /// <param name="br1"></param>
        /// <param name="br2"></param>
        /// <returns></returns>
        public bool CanAddCar(BlockReference br1, BlockReference br2)
        {
            bool b = false;
            GeomBase gb = new GeomBase();
            //找到块1对应的Cell，找两个块其中之一即可
            Cell cell1 = gb.EquipFindCell(br1);
            EquipParam ep1 = cell1.m_ep;
            //只有(车长小于等于5200且车位不是双出口)才能增加车位       ***后续看看5200会不会变
            if (ep1.m_carLength <= 5200 && !cell1.m_isTwoHead)
            {
                Point3d centerPt = GeomAlgo.GetCenter(br1.Position, br2.Position);
                //连接块1和块2
                Vector3d v1to2 = br1.Position.GetVectorTo(br2.Position);
                Vector3d v = v1to2.GetPerpendicularVector();
                //过两个Equip块的中点分别做两条直线，长度为5000(自定义长度)
                Line l1 = new Line(centerPt, centerPt.Add(v.MultiplyBy(5000)));
                Line l2 = new Line(centerPt, centerPt.Subtract(v.MultiplyBy(5000)));
                //获取直线形式的所有立柱
                FindAdsRegion fr = new FindAdsRegion();
                fr.GetColumnsLines();
                //创建两个链表接收两条直线与立柱的交点
                List<Point2d> p2ds1 = GeomAlgo.IntersectLineLines(l1, fr.m_columnLines);
                List<Point2d> p2ds2 = GeomAlgo.IntersectLineLines(l2, fr.m_columnLines);
                //两个交点分别接收距离centerPt最近的两个点
                Point2d intersectPt1 = GeomAlgo.GetNearPoint(p2ds1, centerPt);
                Point2d intersectPt2 = GeomAlgo.GetNearPoint(p2ds2, centerPt);
                //两交点间距即为串联设备之间立柱的距离！
                Line line = new Line(Converter.Point2d_to_Point3d(intersectPt1), Converter.Point2d_to_Point3d(intersectPt2));
                //line.Layer = LayerEnum.ParkRegion;
                //EntityOp.AddEntity(line);
                //判断长度是否满足要求
                if (line.Length >= ConnectValue(ep1))
                {
                    b = true;
                }
            }
            return b;
        }


        /// <summary>
        /// 获得插入CAD中的数据表集合
        /// </summary>
        /// <returns>List<System.Data.DataTable></returns>
        public List<System.Data.DataTable> GetCadDataTable()
        {
            //定义表中序号一列
            int serialNum = 1;
            //声明数据表集合
            List<System.Data.DataTable> dts = new List<System.Data.DataTable>();
            DataRow dr;
            foreach (var item in _equipDts)
            {
                //创建一个新的数据表，并为该表创建8列
                System.Data.DataTable dt = new System.Data.DataTable();
                for (int i = 0; i < 8; i++)
                {
                    //第7列是string类型
                    if (i == 6)
                    {
                        dt.Columns.Add(i.ToString(), typeof(string));
                    }
                    //其余列是double类型
                    else
                    {
                        dt.Columns.Add(i.ToString(), typeof(double));
                    }
                }
                //克隆数据表，防止原始表数据发生改变
                System.Data.DataTable cloneTable = item.Copy();
                while (cloneTable.Rows.Count != 0)
                {
                    //每个车长、车宽对应的集合
                    List<DataRow> rows = FilterDataRow(cloneTable);
                    //表格中的车位数
                    int carCount = 0;
                    //收集区号
                    List<string> areaCodes = new List<string>();
                    //每次循环创建新的一行
                    dr = dt.NewRow();
                    dr[0] = serialNum;
                    serialNum++;
                    dr[1] = rows[0][2];
                    dr[2] = rows[0][3];
                    dr[3] = rows[0][4];
                    dr[4] = rows[0][5];
                    for (int i = rows.Count - 1; i >= 0; i--)
                    {
                        //车位数
                        carCount += (int)rows[i][6];
                        //区号集合
                        areaCodes.Add(rows[i][1].ToString());
                    }
                    dr[5] = carCount;
                    //通过逗号连接每个区号
                    string str = string.Join(",", areaCodes);
                    dr[6] = str;
                    dr[7] = rows.Count;
                    dt.Rows.Add(dr);
                    foreach (var row in rows)
                    {
                        cloneTable.Rows.Remove(row);
                    }
                }
                dts.Add(dt);
            }
            return dts;
        }

        /// <summary>
        /// 过滤表格中的每一行
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<DataRow> FilterDataRow(System.Data.DataTable dt)
        {
            List<DataRow> drs = new List<DataRow>();
            string lengWid = null;
            foreach (DataRow dr in dt.Rows)
            {
                lengWid ??= string.Concat(dr[2], dr[3], dr[4], dr[5]);
                //如果后面的行与第一行车长车宽相同，则把这一行加到集合中
                if (lengWid == string.Concat(dr[2], dr[3], dr[4], dr[5]))
                {
                    drs.Add(dr);
                }
            }
            return drs;
        }

        /// <summary>
        /// 更新串联时，车位模块的位置
        /// </summary>
        /// <param name="threeConnect">是否为三个串联</param>
        /// <param name="br1">块一</param>
        /// <param name="br2">块二</param>
        public void UpdateEquipLoc(bool threeConnect, BlockReference br1, BlockReference br2)
        {
            var gb = new GeomBase();
            var center = GeomAlgo.GetCenter(br1.Position, br2.Position);
            var cell = gb.EquipFindCell(center);
            var centerBr = cell._block;
            //如果存在复制块，判断一下
            if (cell._copyBlock != null)
            {
                if (cell._copyBlock.Position.DistanceTo(center) < cell._block.Position.DistanceTo(center))
                {
                    centerBr = cell._copyBlock;
                }
            }
            //三个串联
            if (threeConnect)
            {
                //定义两个向量和角度
                var v1 = br1.Position.GetVectorTo(centerBr.Position);
                var v2 = centerBr.Position.GetVectorTo(br2.Position);
                var rad1 = v1.GetAngleTo(cell.m_direction);
                var rad2 = v2.GetAngleTo(cell.m_direction);
                //角度大于5°      TODO:默认小于5°均不移动
                if (Math.Abs(Utility.Deg2Rad(rad1 - Math.PI / 2)) > 2)
                {
                    //锐角
                    if (Math.Cos(rad1) > 0)
                    {
                        //移动br1
                        EntityOp.Move(br1, br1.Position, br1.Position.Add(cell.m_direction.MultiplyBy((v1 * Math.Cos(rad1)).Length)));
                    }
                    else
                    {
                        EntityOp.Move(centerBr, centerBr.Position, centerBr.Position.Add(cell.m_direction.MultiplyBy((v1 * Math.Cos(rad1)).Length)));
                    }
                }
                //角度大于5°
                if (Math.Abs(Utility.Deg2Rad(rad1 - Math.PI / 2)) > 2)
                {
                    //锐角
                    if (Math.Cos(rad1) > 0)
                    {
                        EntityOp.Move(centerBr, centerBr.Position, centerBr.Position.Add(cell.m_direction.MultiplyBy((v1 * Math.Cos(rad2)).Length)));

                    }
                    else
                    {
                        EntityOp.Move(br2, br2.Position, br2.Position.Add(cell.m_direction.MultiplyBy((v1 * Math.Cos(rad2)).Length)));
                    }
                }
            }
            //两个串联
            else
            {
                var v3 = br1.Position.GetVectorTo(br2.Position);
                var rad3 = v3.GetAngleTo(cell.m_direction);
                //角度大于5°
                if (Math.Abs(Utility.Deg2Rad(rad3 - Math.PI / 2)) > 2)
                {
                    //锐角
                    if (Math.Cos(rad3) > 0)
                    {
                        EntityOp.Move(br1, br1.Position, br1.Position.Add(cell.m_direction.MultiplyBy((v3 * Math.Cos(rad3)).Length)));
                    }
                    else
                    {
                        EntityOp.Move(br2, br2.Position, br2.Position.Add(cell.m_direction.MultiplyBy((v3 * Math.Cos(rad3)).Length)));
                    }
                }
            }




        }

        /// <summary>
        /// 判断用户选择的车型是否存在冲突  即：既有室内又有室外或车型序号不一致
        /// </summary>
        /// <param name="equips">车型集合</param>
        /// <returns></returns>
        public static bool IsExistConflict(DBObjectCollection equips)
        {
            var gb = new GeomBase();
            var i = 0;
            var j = equips.Count - 1;
            //双指针法判断
            while (i != j)
            {
                if (equips[i] is not BlockReference equip1) continue;
                if (equips[j] is not BlockReference equip2) continue;
                // 室内机型寻找对应的设备参数
                var ep1 = gb.EquipFindCell(equip1).m_ep;
                var ep2 = gb.EquipFindCell(equip2).m_ep;
                //室内没找到则检测室外
                ep1 ??= Setting.OutdoorEps.Find(x => x.m_name == equip1.Name);
                ep2 ??= Setting.OutdoorEps.Find(x => x.m_name == equip2.Name);

                if (ep1.m_number != ep2.m_number || ep1.m_isIndoor != ep2.m_isIndoor)
                {
                    return true;
                }

                i += 1;
            }

            return false;

        }

        /// <summary>
        /// 获取待替换车型的参数
        /// </summary>
        /// <returns></returns>
        public static EquipParam GetEp(DBObject dbObject)
        {

            EquipParam ep = null;
            if (dbObject is BlockReference equip)
            {
                //优先查找室内
                ep ??= Setting._dataBag.m_equipParams.Find(x=>x.m_name==equip.Name);
                ep ??= Setting.OutdoorEps.Find(x => x.m_name == equip.Name);
            }
            return ep;
        }

        /// <summary>
        /// 判断用户选择的机型是否存在
        /// </summary>
        /// <param name="carType"></param>
        /// <returns></returns>
        public static bool IsExistCar(string carType)
        {
            foreach (var ep in Setting._dataBag.m_equipParams)
            {
                if (ep.m_type == carType)
                {
                    return true;
                }
            }

            return false;
        }


        /// <summary>
        /// 室内机型的替换操作
        /// </summary>
        /// <param name="equips">待替换车型集合</param>
        public static void ReplaceInEquip(DBObjectCollection equips, ReplaceForm2 form)
        {
            var gb = new GeomBase();
            //遍历每一个待替换车型
            foreach (var item in equips)
            {
                if (item is BlockReference equip)
                {
                    var cell = gb.EquipFindCell(equip);
                    var oldLength = cell.m_ep.m_carLength;
                    if (form.IsRightName)
                    {
                        //添加
                        if (!Setting._dataBag.m_blockDic.ContainsKey(form.CarName))
                        {
                            ObjectId id = DatabaseOp.ExistBlock(form.CarName);
                            if (id == ObjectId.Null)
                            {
                                var blockPath = Setting.DwgFileDir + form.CarType + "\\" + form.CarName + ".dwg";
                                if (!File.Exists(blockPath))
                                {
                                    MessageBox.Show("车型信息填写有误！请重试！");
                                    return;
                                }
                                id = DatabaseOp.AddBlockIntoLibrary(blockPath, form.CarName);
                            }
                            Setting._dataBag.m_blockDic.Add(form.CarName, id);
                        }
                        //遍历ep集合，根据name找到与之对应的ep，重新给cell赋值（为了统计）
                        foreach (var ep in Setting._dataBag.m_equipParams)
                        {
                            if (form.CarName == ep.m_name)
                            {
                                cell.m_ep = ep;
                                break;
                            }
                        }
                        //删掉对应的串联关系
                        BlockReference connect = gb.EquipFindConnect(equip);
                        if (connect != null)
                        {
                            EntityOp.DelEntity(connect.Id);
                        }
                        //删掉原来的Equip
                        EntityOp.DelEntity(equip.Id);

                        double newLength = cell.m_ep.m_carLength;
                        //定义平移距离为新车长减去旧车长的一半(可正可负)
                        double value = (newLength - oldLength) / 2;
                        Point3d pos = equip.Position.Add(cell.m_direction.MultiplyBy(value));
                        if (cell._copyBlock != null)
                        {
                            if (equip.Position == cell._copyBlock.Position)
                            {
                                pos = equip.Position.Subtract(cell.m_direction.MultiplyBy(value));
                            }
                        }
                        //添加替代Equip到图纸中
                        BlockReference br = new BlockReference(pos, Setting._dataBag.m_blockDic[form.CarName]);
                        br.Rotation = cell.GetRotationAngle();
                        //如果存在复制块
                        if (cell._copyBlock != null)
                        {
                            //如果当前选择的块是复制得来的
                            if (equip.Position == cell._copyBlock.Position)
                            {
                                //基于此再旋转180度
                                br.Rotation = cell.GetRotationAngle() + Math.PI;
                                //重新赋值
                                cell._copyBlock = br;
                            }
                        }
                        br.Layer = LayerEnum.ParkRegion;
                        EntityOp.AddEntity(br);
                    }

                }
            }
        }

        /// <summary>
        /// 室外机型的替换操作
        /// </summary>
        /// <param name="equips">待替换车型集合</param>
        public static void ReplaceOutEquip(DBObjectCollection equips, ReplaceForm3 form)
        {
            foreach (var item in equips)
            {
                if (item is BlockReference equip)
                {
                    var oldEpName = equip.Name;
                    var angle = equip.Rotation;
                    //车位出口方向
                    var dir = new Vector3d(Math.Sin(angle), -Math.Cos(angle), 0);
                    var ep = Setting.OutdoorEps.Find(x => x.m_name == form.CarName);
                    if (ep == null)
                    {
                        MessageBox.Show("替换失败！请输入正确的参数！");
                        return;
                    }

                    var blockPath = Setting.OutdoorCsvDir + ep.m_type + "\\" + "Column" + ep.m_columnCount + "\\" +
                                    ep.m_name + ".dwg";
                    var blockId = ObjectId.Null;
                    //判断字典中是否包含设备名字
                    if (!OutdoorPsh.NameIdDic.ContainsKey(ep.m_name))
                    {
                        blockId = DatabaseOp.AddBlockIntoLibrary(blockPath, ep.m_name);
                        OutdoorPsh.NameIdDic.Add(ep.m_name, blockId);
                    }
                    else
                    {
                        blockId = OutdoorPsh.NameIdDic[ep.m_name];
                    }

                    //
                    int oldLength = 0;
                    int.TryParse(oldEpName.Substring(6, 4), out oldLength);
                    double newLength = ep.m_carLength;
                    //定义平移距离为新车长减去旧车长的一半(可正可负)
                    double value = (newLength - oldLength) / 2;
                    Point3d pos = equip.Position.Add(dir.MultiplyBy(value));
                    var br = new BlockReference(pos, blockId);
                    br.Rotation = angle;
                    br.Layer = LayerEnum.OutdoorCar;
                    EntityOp.AddEntity(br);

                    //删掉原来的Equip
                    EntityOp.DelEntity(equip.Id);
                    //删掉旧的串联关系
                    var connects = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorConnect);
                    foreach (var ent in connects)
                    {
                        if (ent is not BlockReference connect) continue;
                        var dis = connect.Position.DistanceTo(equip.Position);
                        if (dis < 1000)
                        {
                            EntityOp.DelEntity(connect.Id);
                            break;
                        }
                    }
                    //增加新的串联关系
                    OutdoorPsh.DrawConnect(br, ep, dir);
                }
            }
        }


    }
}
