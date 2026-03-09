using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;
using System.Windows.Forms;
using ZwSoft.ZwCAD.Colors;
using Application = ZwSoft.ZwCAD.ApplicationServices.Application;

[assembly: CommandClass(typeof(XzPsh.Commands))]

namespace XzPsh
{
    class Commands
    {

        [CommandMethod("HelloAmy")]
        static public void HelloAmy()
        {
            System.Windows.Forms.MessageBox.Show("hello Amy 00000");
        }
        [CommandMethod("Try")]
        static public void Try1()
        {

        }

        [CommandMethod("TestReportType")]
        static public void TestReportType()
        {
            Editor ed = CadEnv.GetEditor();
            Database db = CadEnv.GetDataBase();

            PromptEntityOptions options = new PromptEntityOptions("\n select entity");
            PromptEntityResult per = ed.GetEntity(options);

            using (Transaction tx = db.TransactionManager.StartTransaction())
            {
                Entity en = tx.GetObject(per.ObjectId, OpenMode.ForRead) as Entity;
                ed.WriteMessage(en.ToString());
                tx.Commit();
            }
        }

        [CommandMethod("TestTest")]
        static public void TestTest()
        {

            if (MessageBox.Show("", "确认车型信息", MessageBoxButtons.OKCancel, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                //var replaceForm2 = new ReplaceForm2();
                //replaceForm2.ShowDialog();
            }

        }


        [CommandMethod("TestCmd")]
        public static async void TestCmd()
        {
            await PlugInApplication.UpdateConfig();
            MessageBox.Show("模块已完成更新！");


        }


        [CommandMethod("ClearParkRegion")]
        static public void ClearParkRegion()
        {
            EntityOp.ClearEntitiesOnLayerLike(LayerEnum.ParkRegion);
        }

        [CommandMethod("GenerateParkRegion")]
        static public void GenerateParkRegion()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            FindAdsRegion fr = FindAdsRegion.GetSingle();
            fr.GetColumnsLines();
            fr.GetWallsLines();
            fr.GetClipWnds();
            //如果机型未导入  
            if (!fr.IsExistEquip())
            {
                ModelSelection.GetSingle().ShowDialog();
            }

            fr.Run();
            //每次清空裁剪窗口
            fr.m_clipWnds.Clear();
            //删除所有箭头
            EntityOp.ClearEntitiesOnLayer(LayerEnum.ParkRegionArrow);
            LayerOp.SetAsCLayer("0");
            //打开对象捕捉     4133是对象捕捉的默认值  如需要调整则累加各个点对应的数值即可
            Application.SetSystemVariable("OSMODE", 16383);
            Application.DocumentManager.MdiActiveDocument.Editor.UpdateScreen();

        }

        /// <summary>
        /// 室外机型绘制
        /// </summary>
        [CommandMethod("OutdoorPSH")]
        public static void OutdoorPsh()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //清空链表
            Outdoor2.AreaColumns.Clear();
            using (var outForm1 = new OutDoor1())
            {
                outForm1.ShowDialog();
                if (outForm1.ManualClose) return;
                using (var outForm2 = new Outdoor2())
                {
                    outForm2.ShowDialog();
                    if (outForm2.ManualClose) return;
                    using (var outForm3 = new Outdoor3())
                    {
                        outForm3.ShowDialog();
                        if (outForm3.ManualClose) return;
                        if (DataBag.OutdoorCarL == 0 && DataBag.OutdoorCarW == 0)
                        {
                            using (var outForm5 = new Outdoor5())
                            {
                                outForm5.ShowDialog();
                                DataBag.OutdoorCarL = outForm5.CarLength;
                                DataBag.OutdoorCarW = outForm5.CarWidth;
                                if (outForm5.ManualClose) return;
                            }
                        }
                    }
                }
            }

            var outPsh = new OutdoorPsh();
            outPsh.DrawAreaRec();
            if (outPsh.IsDrawRec)
            {
                outPsh.InsertAreas(DataBag.OutdoorCarL, DataBag.OutdoorCarW);
            }
        }


        [CommandMethod("StatisticalParking")]
        static public void StatisticalParking()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //获取当前数据库和文档
            var doc = CadEnv.GetDoc();
            var db = CadEnv.GetDataBase1();
            Statistics.CalParkCount();
            if (Statistics.TotalCarCount > 0)
            {
                MessageBox.Show("车位总数: " + Statistics.TotalCarCount.ToString());
            }

            //生成统计表
            EquipOp eo = new EquipOp();
            eo.AssignInitialValue();

            //室内
            if (LayerOp.ExistLayerLike("ParkArea"))
            {
                //修改参数界面
                var modifyParam = new ModifyParam(eo._connects.Count);
                modifyParam.ShowDialog();
                if (modifyParam.IsManualClose) return;     //窗口是手动关闭，直接返回！
            }

            List<System.Data.DataTable> dts = eo.EquipDataTable();
            try
            {
                Statistics.SaveToStati(dts, Path.ChangeExtension(doc.Name, null) + "区位对应表.xlsx");
            }
            catch
            {
                MessageBox.Show("当前文件被占用，请关闭后重试！", "Error", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error);
            }
            //插入表格到CAD中
            List<System.Data.DataTable> tables = eo.GetCadDataTable();
            Statistics.DrawTable(tables, Point3d.Origin);
            MessageBox.Show("区位对应表已生成");

        }


        [CommandMethod("AddToolBar")]
        static public void AddToolBar()
        {
            ZwSoft.ZwCAD.ApplicationServices.Application app = CadEnv.GetApp();

        }


        /// <summary>
        /// 关闭当前选中实体所在的层
        /// </summary>
        [CommandMethod("OffSelectEntitylayer")]
        static public void OffSelectEntityLayer()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            Editor ed = CadEnv.GetEditor();
            PromptSelectionResult res = ed.GetSelection();
            if (res.Status == PromptStatus.OK)
            {
                using (Transaction trans = HostApplicationServices.WorkingDatabase.TransactionManager.StartTransaction())
                {
                    SelectionSet ss = res.Value;
                    foreach (var id in ss.GetObjectIds())
                    {
                        DBObject dbObj = trans.GetObject(id, OpenMode.ForWrite);
                        if (dbObj is Entity)
                        {
                            Entity en = dbObj as Entity;
                            ObjectId layerId = en.LayerId;
                            LayerTableRecord ltr = trans.GetObject(layerId, OpenMode.ForWrite) as LayerTableRecord;
                            if (ltr.IsOff == false)
                            {
                                ltr.IsOff = true;
                            }
                            //针对实体是块
                            if (en is BlockReference br)
                            {
                                var blockEnts = Converter.Block_to_Entities(br);
                                //存储当前块中所有图层Id,随后进行遍历
                                var validLayerIds = blockEnts.Select(x => x.LayerId).ToList();
                                foreach (var validLayerId in validLayerIds)
                                {
                                    var ltr_ent = validLayerId.GetObject(OpenMode.ForWrite) as LayerTableRecord;
                                    if (ltr_ent.IsOff == false)
                                    {
                                        ltr_ent.IsOff = true;
                                    }
                                }
                            }
                        }
                    }
                    trans.Commit();
                }
            }
        }

        [CommandMethod("ShowSkeletonLayers")]
        static public void ShowSkeletonLayers()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            Database db = HostApplicationServices.WorkingDatabase;
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                var layers = LayerOp.GetLayers(db, trans, OpenMode.ForWrite);
                foreach (var item in layers)
                {
                    if (item.Name.Contains("WALL") || item.Name.Contains("COLUMN") || item.Name.Contains("DOTE"))
                    {
                        if (item.IsOff)
                        {
                            item.IsOff = false;
                        }
                    }
                    else
                    {
                        item.IsOff = !item.IsOff;
                    }
                }
                trans.Commit();
                ZwSoft.ZwCAD.ApplicationServices.Application.UpdateScreen();
            }
        }

        [CommandMethod("ShowAllLayers")]
        static public void ShowAllLayers()
        {
            Database db = HostApplicationServices.WorkingDatabase;
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                var layers = LayerOp.GetLayers(db, trans, OpenMode.ForWrite);
                foreach (var item in layers)
                {
                    item.IsOff = false;
                }

                trans.Commit();
                ZwSoft.ZwCAD.ApplicationServices.Application.UpdateScreen();
            }
        }


        static public void AddAndSetAsCLayer(string layerName)
        {
            if (!LayerOp.ExistLayer(layerName))
            {
                ObjectId id = LayerOp.AddLayer(layerName);
            }
            else
            {
                CadEnv.GetEditor().WriteMessage("指定图层已经存在!");
            }
            LayerOp.SetAsCLayer(layerName);
        }

        /// <summary>
        /// 添加用于标记车位位置的图层
        /// </summary>
        [CommandMethod("AddParkRegionMark")]
        static public void AddParkRegionMark()
        {
            AddAndSetAsCLayer(LayerEnum.ParkRegionMark);
        }

        [CommandMethod("AddParkRegionMark_up")]
        static public void AddParkRegionMark_up()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_up);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_up, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_down")]
        static public void AddParkRegionMark_down()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_down);
            AutoConnect acForm = AutoConnect.GetSingle();
            //如果窗口中未选择默认，则展示出来
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_down, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_left")]
        static public void AddParkRegionMark_left()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            //新建出口向左的车位图层
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_left);
            //询问是否自动串联
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            //自动串联方式
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_left, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_right")]
        static public void AddParkRegionMark_right()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_right);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_right, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_upDown")]
        static public void AddParkRegionMark_upDown()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_upDown);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_upDown, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_leftRight")]
        static public void AddParkRegionMark_leftRight()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_leftRight);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawRectWithArrow(LayerEnum.ParkRegionMark_leftRight, acForm.isAutoConnect,
                cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_slantUp")]
        static public void AddParkRegionMark_slantUp()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_slantUp);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawSlantRect(LayerEnum.ParkRegionMark_slantUp, acForm.isAutoConnect, cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }

        [CommandMethod("AddParkRegionMark_slantDown")]
        static public void AddParkRegionMark_slantDown()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //关闭对象捕捉
            Application.SetSystemVariable("OSMODE", 0);
            LayerOp.AddLayer_safe(LayerEnum.ParkRegionMark_slantDown);
            AutoConnect acForm = AutoConnect.GetSingle();
            if (!acForm.isDefault)
            {
                acForm.ShowDialog();
            }
            ConnectMode cmForm = ConnectMode.GetSingle();
            //如果用户选择自动串联且未设为默认
            if (acForm.isAutoConnect && !cmForm.isDefault)
            {
                //展示窗口
                cmForm.ShowDialog();
            }
            Draw.DrawSlantRect(LayerEnum.ParkRegionMark_slantDown, acForm.isAutoConnect, cmForm.isOne, cmForm.isTwo, cmForm.isThree, cmForm.repeatedColCon);
        }
        /// <summary>
        /// 此命令暂时未使用***
        /// </summary>
        [CommandMethod("AddCarPathMarkLayer")]
        static public void AddCarPathMarkLayer()
        {
            string layerName = LayerEnum.CarPathMark;
            if (!LayerOp.ExistLayer(layerName))
            {
                ObjectId id = LayerOp.AddLayer(layerName);
                LayerOp.SetAsCLayer(id);
            }
            else
            {
                CadEnv.GetEditor().WriteMessage("指定图层已经存在!");
            }
        }

        //手动串联命令
        [CommandMethod("EquipPartition")]
        static public void EquipPartition()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            EquipOp eo = new EquipOp();
            eo.Partition();
            LayerOp.SetAsCLayer("0");
        }

        /// <summary>
        /// 替换设备
        /// </summary>
        [CommandMethod("ReplaceEquip")]
        static public void ReplaceEquip()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            //选择实体
            SelectObject selectObject = new SelectObject();
            //过滤筛选
            TypedValue[] values =
            {
                new TypedValue((int)DxfCode.Operator,"<and"),
                //这里使用Insert替代BlockReference！！！
                new TypedValue((int)DxfCode.Start,"Insert"),
                new TypedValue((int)DxfCode.Operator,"<or"),
                new TypedValue((int)DxfCode.LayerName,LayerEnum.ParkRegion),
                new TypedValue((int)DxfCode.LayerName,LayerEnum.OutdoorCar),
                new TypedValue((int)DxfCode.Operator,"or>"),
                new TypedValue((int)DxfCode.Operator,"and>")
            };
            var equips = selectObject.GetSelection(values);
            if (equips.Count == 0) return;
            if (EquipOp.IsExistConflict(equips))
            {
                MessageBox.Show("当前已选车型存在冲突，请重新选择车型！");
                return;
            }
            var ep = EquipOp.GetEp(equips[0]);
            //室内车型替换
            if (ep.m_isIndoor)
            {
                var inReplace = new ReplaceForm2(ep.m_number);
                inReplace.ShowDialog();
                if (!EquipOp.IsExistCar(inReplace.CarType))
                {
                    MessageBox.Show("当前机型未添加，请添加后重试！");
                    return;
                }
                //执行替换操作
                EquipOp.ReplaceInEquip(equips, inReplace);
            }
            //室外车型替换
            else
            {
                var outReplace = new ReplaceForm3(ep.m_number);
                outReplace.ShowDialog();
                EquipOp.ReplaceOutEquip(equips, outReplace);
            }
        }

        /// <summary>
        /// 将区号重新排序且插入电源引入点
        /// </summary>
        [CommandMethod("SortAndInsertPower")]
        static public void PostProcessing()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            AreaOp ao = null;
            //室内
            if (LayerOp.ExistLayerLike("ParkArea"))
            {
                ao = new AreaOp("ParkArea");
            }
            //室外
            else if (LayerOp.ExistLayer(LayerEnum.OutdoorConnect))
            {
                ao = new AreaOp(LayerEnum.OutdoorConnect);
            }
            if (ao == null) return;
            try
            {
                ao.InsertPower2();
                //重新设置区号（先从左到右、再从上到下）
                ao.SetAreaCode2();

            }
            catch
            {

            }

        }

        [CommandMethod("CheckDistance")]
        static public void CheckDis()
        {
            //if (!PlugInApplication.VerifyPermission()) return;
            AreaOp ao = new AreaOp();
            //找出相互配对的Cell    ***这一步必须优先，有赋值的操作
            ao.FindPairCell();
            //新建一个白色图层
            LayerOp.AddLayer_safe(LayerEnum.SymbolAndDim, 255, 255, 255);
            //判断配对之间Cell的间距是否满足要求
            ao.GetCellsDis();
            //判断有墙的Cell与墙的距离
            ao.GetWall2CellDis();
            //不满足要求的Cell做标记
            ao.MakeSymbol();
        }
    }
}
