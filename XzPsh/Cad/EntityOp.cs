using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;
using ZwSoft.ZwCAD.Colors;
using System.Windows.Forms;
using ZwSoft.ZwCAD.GraphicsInterface;
using Polyline = ZwSoft.ZwCAD.DatabaseServices.Polyline;

namespace XzPsh
{
    class EntityOp
    {
        /// <summary>
        /// 往数据库添加实体
        /// </summary>
        /// <param name="en"></param>
        /// <returns></returns>
        static public ObjectId AddEntity(Entity en)
        {
            ObjectId resId = ObjectId.Null;
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForWrite) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                resId = btr.AppendEntity(en);
                trans.AddNewlyCreatedDBObject(en, true);
                trans.Commit();
            }
            return resId;
        }

        /// <summary>
        /// 向指定图层中添加实体
        /// </summary>
        /// <param name="en">实体</param>
        /// <param name="layerName">图层名</param>
        /// <returns></returns>
        public static ObjectId AddEntity(Entity en, string layerName)
        {
            en.Layer = layerName;
            return AddEntity(en);
        }

        static public List<ObjectId> AddEntites(List<Entity> ens)
        {
            List<ObjectId> ids = new List<ObjectId>();
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForWrite) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                foreach (var en in ens)
                {
                    ObjectId resId = btr.AppendEntity(en);
                    trans.AddNewlyCreatedDBObject(en, true);
                    ids.Add(resId);
                }

                trans.Commit();
            }
            return ids;
        }

        /// <summary>
        /// 从其他数据库向当前数据库的 modelSpace 添加块参照。
        /// 【注意】当 explode 为 false 时，CAD软件会奔溃
        /// * 
        /// * 问题记录：
        /// *
        /// * 1. 在将实体加入数据库显示之前，需要指定实体 Layer，否则CAD软件即便能显示，但会奔溃；
        /// *
        /// * 2. 实体务必需要新产生的，不能直接把外部数据库中的entity直接放到当前database中，可以通过 explode 或 GetTransformedCopy 获取新实体；
        /// *
        /// * 3. 如果从外部数据库添加 blockreference，需要在当前数据库中建立对应的块，否则CAD软件会崩溃；
        /// *
        /// * 4. 外部的 database 不能调用 dispose，否则CAD软件中图形将无法显示
        /// *
        /// </summary>
        /// <param name="db"></param>
        /// <param name="pos"></param>
        /// <param name="blockName"></param>
        static public List<ObjectId> AddBrefFromDb(Database fromDb, Point3d pos, string blockName, string layerName = "0", bool explode = true)
        {
            List<ObjectId> ids = new List<ObjectId>();
            using (Transaction ts = fromDb.TransactionManager.StartTransaction())
            {
                BlockTable bt = ts.GetObject(fromDb.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = ts.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                BlockReference brf = new BlockReference(pos, bt[blockName]);

                // 当前数据库操作
                Database db1 = CadEnv.GetDataBase();
                using (Transaction ts1 = db1.TransactionManager.StartTransaction())
                {
                    BlockTable bt1 = ts1.GetObject(db1.BlockTableId, OpenMode.ForRead) as BlockTable;
                    BlockTableRecord btr1 = ts1.GetObject(bt1[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                    if (explode)
                    {
                        DBObjectCollection objs = new DBObjectCollection();
                        brf.Explode(objs);
                        for (int i = 0; i < objs.Count; i++)
                        {
                            if (objs[i] is Entity)
                            {
                                Entity en = objs[i] as Entity;
                                en.Layer = layerName;
                                ObjectId resId = btr1.AppendEntity(en);
                                ts1.AddNewlyCreatedDBObject(en, true);
                                ids.Add(resId);
                            }
                        }
                    }
                    else  // 如果不展开，会有无法保存的风险。
                    {
                        Entity brfCopy = brf.GetTransformedCopy(Matrix3d.Identity);
                        brfCopy.Layer = layerName;
                        ObjectId resId = btr1.AppendEntity(brfCopy);
                        ts1.AddNewlyCreatedDBObject(brfCopy, true);
                        ids.Add(resId);
                    }

                    ts1.Commit();
                }

                ts.Commit();
            }
            return ids;
        }

        static public List<ObjectId> AddBrefFromFile(string dwgFileName, Point3d pos, string blockName, string layerName = "", bool explode = true)
        {
            Database db = new Database(false, true);
            db.ReadDwgFile(dwgFileName, FileOpenMode.OpenForReadAndAllShare, false, null);
            return AddBrefFromDb(db, pos, blockName, layerName, explode);
        }
        /// <summary>
        /// 数据库中的块表记录插入块（普通块）
        /// </summary>
        /// <param name="objs">块的基本图形</param>
        /// <param name="p3d">块基点</param>
        public static ObjectId AddBlock(DBObjectCollection objs, string blockName, Point3d p3d)
        {
            Database db = CadEnv.GetDataBase();
            Editor ed = CadEnv.GetEditor();
            ObjectId blkid;
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForWrite) as BlockTable;
                BlockTableRecord blk = new BlockTableRecord();
                //如果块表里有这个块名，则把该块删掉
                if (bt.Has(blockName))
                {
                    blkid = bt[blockName];
                    BlockTableRecord btr = trans.GetObject(blkid, OpenMode.ForWrite) as BlockTableRecord;
                    btr.Erase(true);
                }
                //创建新块
                blk.Name = blockName;
                blk.Origin = p3d;
                foreach (var obj in objs)
                {
                    if (obj is Entity)
                    {
                        blk.AppendEntity(obj as Entity);
                    }
                }
                blkid = bt.Add(blk);
                trans.AddNewlyCreatedDBObject(blk, true);
                trans.Commit();
            }
            return blkid;
        }

        static public List<ObjectId> AddEntitiesFromDb(Database fromDb, Point3d pos, string layerName = "0")
        {
            List<Entity> ens = GetEntities(fromDb);
            List<Entity> transEns = new List<Entity>();
            Matrix3d m = Matrix3d.Displacement(new Vector3d(pos.X, pos.Y, pos.Z));
            for (int i = 0; i < ens.Count; i++)
            {
                Entity transEn = ens[i].GetTransformedCopy(m);
                transEn.Layer = layerName;
                transEns.Add(transEn);
            }

            return AddEntites(transEns);
        }

        static public List<ObjectId> AddEntitiesFromDb(string dwgFileName, Point3d pos, string layerName = "0")
        {
            Database db = new Database(false, true);        // 不能 dispose，否则无法显示
            db.ReadDwgFile(dwgFileName, FileOpenMode.OpenForReadAndAllShare, false, null);
            return AddEntitiesFromDb(db, pos, layerName);
        }

        static public List<Entity> GetEntities(Database db)
        {
            List<Entity> ens = new List<Entity>();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var item in btr)
                {
                    DBObject obj = item.GetObject(OpenMode.ForRead);
                    if (obj is Entity)
                    {
                        Entity en = obj as Entity;
                        ens.Add(en);
                    }
                }
                trans.Commit();
            }
            return ens;
        }

        static public List<Entity> GetEntities()
        {
            Database db = CadEnv.GetDataBase();
            return GetEntities(db);
        }

        /// <summary>
        /// 获取指定图层上的所有实体
        /// </summary>
        /// <param name="layerName"></param>
        /// <returns>实体列表</returns>
        static public List<Entity> GetEntitiesOnLayer(string layerName)
        {
            List<Entity> ens = new List<Entity>();
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var item in btr)
                {
                    DBObject obj = item.GetObject(OpenMode.ForRead);
                    if (obj is Entity)
                    {
                        Entity en = obj as Entity;
                        if (en.Layer == layerName)
                        {
                            ens.Add(en);
                        }
                    }
                }
                trans.Commit();
            }
            return ens;
        }

        /// <summary>
        /// 获取层名中包含指定字段的所有实体
        /// </summary>
        /// <param name="nameField"></param>
        /// <returns></returns>
        static public List<Entity> GetEntitiesOnLayerLike(string nameField)
        {
            List<Entity> ens = new List<Entity>();
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var item in btr)
                {
                    DBObject obj = item.GetObject(OpenMode.ForRead);
                    if (obj is Entity)
                    {
                        Entity en = obj as Entity;
                        if (en.Layer.Contains(nameField))
                        {
                            ens.Add(en);
                        }
                    }
                }
                trans.Commit();
            }
            return ens;
        }
        static public void ClearEntitiesOnLayer(string layerName)
        {
            List<Entity> ens = new List<Entity>();
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var item in btr)
                {
                    //强制打开锁定图层中实体
                    DBObject obj = item.GetObject(OpenMode.ForWrite,true,true);
                    if (obj is Entity)
                    {
                        Entity en = obj as Entity;
                        if (en.Layer == layerName)
                        {
                            en.Erase();
                        }
                    }
                }
                trans.Commit();
            }
        }
        static public void ClearEntitiesOnLayerLike(string nameField)
        {
            List<Entity> ens = new List<Entity>();
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = trans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                BlockTableRecord btr = trans.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var item in btr)
                {
                    DBObject obj = item.GetObject(OpenMode.ForWrite,true,true);
                    if (obj is Entity)
                    {
                        Entity en = obj as Entity;
                        if (en.Layer.Contains(nameField))
                        {
                            en.Erase();
                        }
                    }
                }
                trans.Commit();
            }
        }
        /// <summary>
        /// id转实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        static public Entity GetEntityFromId(ObjectId id)
        {
            Database db = CadEnv.GetDataBase();
            Entity ent = null;
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                ent = trans.GetObject(id, OpenMode.ForRead) as Entity;
                trans.Commit();
            }
            return ent;
        }


        public static Vector3d GetLineDirection()
        {
            Editor ed = CadEnv.GetEditor();
            double exitAngle = 0.0;
            try
            {
                PromptEntityOptions option = new PromptEntityOptions("指定与出口方向一致的中心线");
                PromptEntityResult result = ed.GetEntity(option);
                Entity ent = EntityOp.GetEntityFromId(result.ObjectId);
                if (ent is Line)
                {
                    Line exitLine = ent as Line;
                    exitAngle = exitLine.Angle;
                }
            }
            catch
            {
                ed.WriteMessage("选择实体有误！请重新选择实体！");
            }
            //不是直线，写捕捉语句
            Point3d vecPnt1 = Point3d.Origin;
            Point3d vecPnt2 = new Point3d(vecPnt1.X + Math.Cos(exitAngle), vecPnt1.Y + Math.Sin(exitAngle), 0);
            //定义斜向上与斜向下的单位方向向量
            Vector3d downDir = vecPnt2.GetVectorTo(vecPnt1);
            if (downDir.DotProduct(Vector3d.YAxis)>0)
            {
                downDir = downDir.Negate();
            }
            return downDir;
        }
        /// <summary>
        /// 通过对角线画、方向向量一个倾斜的矩形
        /// 通过Jig绘制一条直线，提示用户框选的区域
        /// </summary>
        public static Polyline CreateRectByJig(Vector3d dir)
        {
            LineJig lineJig = new LineJig();
            Editor ed = CadEnv.GetEditor();
            PromptResult res = ed.Drag(lineJig);
            if (res.Status == PromptStatus.OK)
            {
                lineJig.SetCounter(1);
                res = ed.Drag(lineJig);
            }
            Point3d basePnt = lineJig.startpoint;
            Point3d targetPt = lineJig.endpoint;
            Vector3d vec = basePnt.GetVectorTo(targetPt);
            double d = basePnt.DistanceTo(targetPt);
            //矩形的长、宽
            //double w = d * Math.Sin(vec.GetAngleTo(dir));
            double length = d * Math.Cos(vec.GetAngleTo(dir));
            Point3dCollection pointCol = new Point3dCollection();
            pointCol.Add(new Point3d(basePnt.X, basePnt.Y, 0));
            pointCol.Add(basePnt.Add(dir.MultiplyBy(length)));
            pointCol.Add(new Point3d(targetPt.X, targetPt.Y, 0));
            pointCol.Add(targetPt.Subtract(dir.MultiplyBy(length)));
            GeomBase gb = new GeomBase();
            Polyline poly = gb.CreatePolyline(pointCol);
            poly.Closed = true;
            return poly;
        }

        /// <summary>
        /// 将实体复制到指定位置
        /// </summary>
        /// <param name="ent">实体</param>
        /// <param name="sourcePt">基点</param>
        /// <param name="targetPt">目标点</param>
        /// <returns></returns>
        public static Entity CopyTo(Entity ent, Point3d sourcePt, Point3d targetPt)
        {
            Matrix3d mt = Matrix3d.Displacement(targetPt - sourcePt);
            Entity entcopy = ent.GetTransformedCopy(mt);
            return entcopy;
        }
        /// <summary>
        /// 删除实体
        /// </summary>
        /// <param name="id">实体id</param>
        /// <returns>删除是否成功 true：成功 false：失败 </returns>
        public static bool DelEntity(ObjectId id)
        {
            Database db = CadEnv.GetDataBase();
            try
            {
                if (id != null)
                {
                    using (Transaction trans = db.TransactionManager.StartTransaction())
                    {
                        Entity ent = trans.GetObject(id, OpenMode.ForWrite, true) as Entity;
                        ent.Erase(true);
                        trans.Commit();
                    }
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 删除多个实体
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static bool DelEntity(ObjectIdCollection ids)
        {
            Database db = CadEnv.GetDataBase();
            try
            {
                using (Transaction trans = db.TransactionManager.StartTransaction())
                {
                    BlockTableRecord btr = trans.GetObject(db.CurrentSpaceId, OpenMode.ForWrite) as BlockTableRecord;
                    foreach (ObjectId id in ids)
                    {
                        Entity ent = trans.GetObject(id, OpenMode.ForWrite, true) as Entity;
                        if (ent == null || ent is ProxyEntity || ent.IsErased == true)
                        {
                            continue;
                        }
                        ent.Erase(true);
                    }
                    trans.Commit();
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 为实体填加扩展属性
        /// </summary>
        /// <param name="ent">实体</param>
        public static void SetXdata(Entity ent, bool b, string name)
        {
            //定义变量n=0为false,n=1为true
            int n = 0;
            if (b)
            {
                n = 1;
            }
            Database db = CadEnv.GetDataBase1();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                //需要添加的扩展属性名注册到图形数据库
                RegAppTable appTbl = trans.GetObject(db.RegAppTableId, OpenMode.ForWrite) as RegAppTable;
                //判断注册表中是否存在该扩展属性名
                if (!appTbl.Has(name))
                {
                    RegAppTableRecord appTblRcd = new RegAppTableRecord();
                    appTblRcd.Name = name;
                    appTbl.Add(appTblRcd);
                    trans.AddNewlyCreatedDBObject(appTblRcd, true);
                }
                //生成扩展属性序列
                ResultBuffer xData = new ResultBuffer(new TypedValue[]
                    {
                        //扩展应用程序名
                        new TypedValue((int)DxfCode.ExtendedDataRegAppName,name),
                        //扩展属性
                        new TypedValue((int)DxfCode.ExtendedDataInteger16,n)
                    });
                //将扩展属性写入到图形实体中
                ent.XData = xData;
                appTbl.DowngradeOpen();
                trans.Commit();
            }

        }
        /// <summary>
        /// 连接外部EXCEL表格数据，生成表格
        /// </summary>
        /// <param name="fileName">EXCEL文件名</param>
        /// <param name="basePoint">表格插入电</param>
        /// <returns></returns>
        public static Table GetTable(string fileName, Point3d basePoint)
        {
            string dlName = "EXCEL";
            Database db = CadEnv.GetDataBase();
            DataLinkManager dlm = null;
            ObjectId dlId = dlm.GetDataLink(dlName);
            if (dlId != ObjectId.Null)
            {
                dlm.RemoveDataLink(dlId);
            }
            DataLink dl = new DataLink();
            dl.DataAdapterId = "AcExcel";
            dl.Name = dlName;
            dl.Description = "车位统计表格";
            dl.ConnectionString = fileName;
            dl.DataLinkOption = DataLinkOption.PersistCache;
            dlId = dlm.AddDataLink(dl);
            Transaction tr = db.TransactionManager.StartTransaction();
            Table tb = new Table();
            using (tr)
            {
                tr.AddNewlyCreatedDBObject(dl, true);
                BlockTable bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                tb.TableStyle = db.Tablestyle;
                tb.Position = basePoint;
                tb.Layer = LayerEnum.StaTable;
                tb.Cells.SetDataLink(dlId, true);
                tb.GenerateLayout();
                tr.Commit();
            }
            dl.Dispose();
            return tb;
        }
        /// <summary>
        /// 更改实体颜色
        /// </summary>
        /// <param name="ent">实体</param>
        /// <param name="targetColor">目标颜色</param>
        public static void ChangeEntColor(Entity ent, Color targetColor)
        {
            var db = CadEnv.GetDataBase();
            using (var tr=db.TransactionManager.StartTransaction())
            {
                var entity = tr.GetObject(ent.ObjectId, OpenMode.ForWrite) as Entity;
                entity.Color= targetColor;
                tr.Commit();
            }
        }

        /// <summary>
        /// 移动数据库中的实体
        /// </summary>
        /// <param name="ent">数据库中实体</param>
        /// <param name="basePt">原始点</param>
        /// <param name="targetPt">目标点</param>
        public static void Move(Entity ent, Point3d basePt, Point3d targetPt)
        {
            var db = CadEnv.GetDataBase1();
            using (var tr=db.TransactionManager.StartTransaction())
            {
                var en= tr.GetObject(ent.ObjectId, OpenMode.ForWrite) as Entity;
                var vec = targetPt - basePt;
                var mt = Matrix3d.Displacement(vec);
                en.TransformBy(mt);
                tr.Commit();
            }
        }
        /// <summary>
        /// 添加文字样式    
        /// </summary>
        /// <param name="styleName">样式名称</param>
        /// <returns></returns>
        public static ObjectId AddTextStyle(string styleName,string fontName)
        {
            var db = CadEnv.GetDataBase1();
            using (var tr=db.TransactionManager.StartTransaction())
            {
                var st = db.TextStyleTableId.GetObject(OpenMode.ForRead) as TextStyleTable;
                if (!st.Has(styleName))
                {
                    var str = new TextStyleTableRecord();
                    str.Name = styleName;
                    str.Font = new FontDescriptor(fontName, false, false, 0, 0);
                    st.UpgradeOpen();
                    st.Add(str);
                    tr.AddNewlyCreatedDBObject(str, true);
                    st.DowngradeOpen();
                }
                tr.Commit();
                return st[styleName];
            }
        }



    }
}
