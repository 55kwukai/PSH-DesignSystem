using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Colors;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    class OutdoorPsh
    {

        /// <summary>
        /// 用于存储块的名字和块的Id   
        /// </summary>
        public static Dictionary<string, ObjectId> NameIdDic = new Dictionary<string, ObjectId>();

        /// <summary>
        /// 判断矩形框是否已经绘制
        /// </summary>
        public bool IsDrawRec = false;


        /// <summary>
        /// 绘制矩形  用于比较
        /// </summary>
        public void DrawAreaRec()
        {
            if (Outdoor3.dir==new Vector3d(1,0,0))
            {
                LayerOp.AddLayer_safe(LayerEnum.OutdoorRight);
                IsDrawRec=Draw.DrawRecOutdoor(LayerEnum.OutdoorRight);
            }
            else if (Outdoor3.dir==new Vector3d(-1,0,0))
            {
                LayerOp.AddLayer_safe(LayerEnum.OutdoorLeft);
                IsDrawRec = Draw.DrawRecOutdoor(LayerEnum.OutdoorLeft);
            }
            else if (Outdoor3.dir==new Vector3d(0,1,0))
            {
                LayerOp.AddLayer_safe(LayerEnum.OutdoorUp);
                IsDrawRec = Draw.DrawRecOutdoor(LayerEnum.OutdoorUp);
            }
            else if (Outdoor3.dir==new Vector3d(0,-1,0))
            {
                LayerOp.AddLayer_safe(LayerEnum.OutdoorDown);
                IsDrawRec = Draw.DrawRecOutdoor(LayerEnum.OutdoorDown);
            }
            //else if ()
            //{
                
            //}

        }

        public void InsertAreas(double carLength,double carWidth)
        {
            //新建图层 存储车模块
            LayerOp.AddLayer_safe(LayerEnum.OutdoorCar);
            //存储块
            var blocks = new List<BlockReference>();
            //存储每个块对应的车型参数
            var eps = new List<EquipParam>();
            //定义第一个块的摆放位置
            var blockPos = Point3d.Origin;
            //筛选出可用设备  默认使用5200×1900尺寸
            var useableEps = Setting.OutdoorEps.FindAll(x => x.m_type == OutDoor1.EquipType
                                                        && x.m_carLength == carLength && x.m_carWidth == carWidth);
            var setDir = GetSetDirection(Outdoor3.dir);
            for (var i = 0; i < Outdoor2.AreaColumns.Count; i++)
            {
                var ep = useableEps.Find(x => x.m_columnCount == Outdoor2.AreaColumns[i]);
                var blockPath = Setting.OutdoorCsvDir + ep.m_type + "\\" + "Column" + ep.m_columnCount + "\\" + ep.m_name+".dwg";
                var blockId=ObjectId.Null;
                //判断字典中是否包含设备名字
                if (!NameIdDic.ContainsKey(ep.m_name))
                {
                    blockId = DatabaseOp.AddBlockIntoLibrary(blockPath, ep.m_name);
                    NameIdDic.Add(ep.m_name,blockId);
                }
                else
                {
                    blockId = NameIdDic[ep.m_name];
                }
                var block = new BlockReference(blockPos, blockId);
                block.Rotation = GetRotationAngle();
                block.Layer = LayerEnum.OutdoorCar;
                EntityOp.AddEntity(block);
                blocks.Add(block);
                eps.Add(ep);
                //最后一次循环不执行
                if (i<Outdoor2.AreaColumns.Count-1)
                {
                    var nextEp = useableEps.Find(x => x.m_columnCount == Outdoor2.AreaColumns[i + 1]);
                    blockPos = blockPos.Add(setDir.MultiplyBy(ep.m_width / 2 +nextEp.m_width/2+ ep.OutdoorAreaDis()));
                }
            }

            if (blocks.Count==0)
            {
                return;
            }
            //移动块的位置
            var basePt = GeomAlgo.GetCenter(blocks[0].Position, blocks[blocks.Count - 1].Position);
            Point3d targetPt=Point3d.Origin;
            var ens = EntityOp.GetEntitiesOnLayerLike("Exit");
            Polyline poly=null;
            foreach (var ent in ens.Where(x=>x is Polyline))
            {
                poly=ent as Polyline;
                if (poly.Color!=Color.FromColorIndex(ColorMethod.ByAci,3))
                {
                    targetPt = GeomAlgo.GetRecCenter(poly);
                    break;
                }
            }
            foreach (var car in blocks)
            {
                EntityOp.Move(car,basePt,targetPt);
            }
            //绘制每个块的串联关系
            for (int i = 0; i < blocks.Count; i++)
            {
                DrawConnect(blocks[i],eps[i],Outdoor3.dir);
            }
            //将外部矩形框颜色变为绿色  删掉所有箭头
            if (poly == null) return;
            EntityOp.ChangeEntColor(poly,Color.FromColorIndex(ColorMethod.ByAci,3));
            EntityOp.ClearEntitiesOnLayer(LayerEnum.ParkRegionArrow);


        }


        /// <summary>
        /// 绘制当前车位的串联关系
        /// </summary>
        /// <param name="br">车位</param>
        /// <param name="ep">车型参数</param>
        /// <param name="dir">车位出口方向</param>
        public static void DrawConnect(BlockReference br,EquipParam ep,Vector3d dir)
        {
            //添加图层并设为当前图层
            LayerOp.AddLayer_safe(LayerEnum.OutdoorConnect,255,255,255);
            LayerOp.SetAsCLayer(LayerEnum.OutdoorConnect);
            Vector3d nor = dir.GetPerpendicularVector().GetNormal();
            if (nor.CrossProduct(dir).Z > 0)
            {
                nor = nor.Negate();
            }
            Point3d conerPt1 = br.Position.Subtract(nor.MultiplyBy(ep.m_width / 2)).Subtract(dir.MultiplyBy(ep.m_deep / 2));
            Point3d conerPt2 = br.Position.Add(nor.MultiplyBy(ep.m_width / 2)).Add(dir.MultiplyBy(ep.m_deep / 2));
            Point3d conerPt3 = br.Position.Subtract(nor.MultiplyBy(ep.m_width / 2)).Add(dir.MultiplyBy(ep.m_deep / 2));
            Point3d conerPt4 = br.Position.Add(nor.MultiplyBy(ep.m_width / 2)).Subtract(dir.MultiplyBy(ep.m_deep / 2));
            Line conerLine1 = new Line(conerPt1, conerPt2);
            Line conerLine2 = new Line(conerPt3, conerPt4);
            //线宽加粗
            conerLine1.LineWeight = LineWeight.LineWeight030;
            conerLine2.LineWeight = LineWeight.LineWeight030;
            //获取区号和车位数
            var areaCode = GetAreaCode();
            var areaEquipCount = GetCarCount(ep);
            MText text = new MText
            {
                //定义多行文字的高度、宽度、位置等属性
                Contents = areaCode + "区 " + ep.m_type + "-" + areaEquipCount + "车位",
                TextHeight = 648,
                Width = 10000,
                Attachment = AttachmentPoint.MiddleCenter,
                LineWeight = LineWeight.LineWeight030,
                TextStyleId = Setting.BlackFont
            };
            text.Location = br.Position.Add(dir.MultiplyBy(ep.m_deep / 1.5 + 500));
            if (dir == new Vector3d(0, 1, 0))
            {
                text.Rotation = 0;
            }
            else
            {
                text.Rotation = GetRotationAngle();
            }

            DBObjectCollection objs = new DBObjectCollection();
            objs.Add(text);
            objs.Add(conerLine1);
            objs.Add(conerLine2);
            //将多行文字、两条对角线作为一个块插入到数据库中            ***块名代表区号
            BlockReference block = new BlockReference(GeomAlgo.GetCenter(conerPt1, conerPt2), EntityOp.AddBlock(objs, areaCode.ToString(), GeomAlgo.GetCenter(conerPt1, conerPt2)));
            EntityOp.AddEntity(block, LayerEnum.OutdoorConnect);
            LayerOp.SetAsCLayer("0");
        }


        public void StatisticsCars()
        {


        }


        /// <summary>
        /// 获取室外串联关系的区号
        /// </summary>
        /// <returns></returns>
        public static int GetAreaCode()
        {
            int areaCode = 0;
            List<Entity> connects = EntityOp.GetEntitiesOnLayer(LayerEnum.OutdoorConnect);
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
        /// 计算每个车串联后的车位数
        /// </summary>
        /// <param name="ep">车型参数</param>
        /// <returns></returns>
        public static int GetCarCount(EquipParam ep)
        {
            if (ep.m_type==EquipEnum._A3)
            {
                return ep.m_columnCount * 3 - 2;
            }
            else if (ep.m_type==EquipEnum._A4)
            {
                return ep.m_columnCount * 4 - 3;
            }
            else if (ep.m_type==EquipEnum._A5)
            {
                return ep.m_columnCount * 5 - 4;
            }
            else if (ep.m_type==EquipEnum._A6)
            {
                return ep.m_columnCount * 6 - 5;
            }
            else if (ep.m_type==EquipEnum._A7)
            {
                return ep.m_columnCount * 7 - 6;
            }
            else
            {
                return ep.m_columnCount * 8 - 7;
            }

        }

        /// <summary>
        /// 获取车的旋转角度   本方法参考Cell中GetRotationAngle方法
        /// </summary>
        /// <returns></returns>
        public static double GetRotationAngle()
        {
            double angle =Outdoor3.dir.GetAngleTo(new Vector3d(0, -1, 0));
            if (Outdoor3.dir.X < 0)
            {
                angle = Math.PI * 2 - angle;
            }
            return angle;
        }

        /// <summary>
        /// 获取车的摆放方向
        /// </summary>
        /// <param name="dir">车位出口方向</param>
        /// <returns></returns>
        public Vector3d GetSetDirection(Vector3d dir)
        {
            //车位摆放方向与出口方向垂直
            var vec = dir.GetPerpendicularVector();
            if (vec.X==0)
            {
                if (vec.Y>0)
                {
                    vec = vec.Negate();
                }
            }
            else
            {
                if (vec.X<0)
                {
                    vec = vec.Negate();
                }
            }
            return vec;

        }

    }
}
