using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Runtime;
using ZwSoft.ZwCAD.ApplicationServices;
using ZwSoft.ZwCAD.Geometry;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.EditorInput;
using System.Windows.Forms;
using ZwSoft.ZwCAD.Colors;
using Zapp = ZwSoft.ZwCAD.ApplicationServices.Application;

namespace XzPsh
{
    class DatabaseOp
    {
        
        static public ObjectId ExistBlock(string blockName, Database db = null)
        {
            if (db == null)
            {
                db = CadEnv.GetDataBase();
            }

            ObjectId id = ObjectId.Null;
            using (Transaction ts = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = ts.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                if (bt.Has(blockName))
                {
                    id = bt[blockName];
                }
                ts.Commit();
            }
            return id;
        }
        /// <summary>
        /// 向当前图纸插入外部文件的块
        /// </summary>
        /// <param name="dwgFileName">外部文件路径</param>
        /// <param name="blockName">块名</param>
        /// <param name="desDb">当前数据库</param>
        /// <returns></returns>
        public static ObjectId AddBlockIntoLibrary(string dwgFileName, string blockName, Database desDb = null)
        {
            ObjectId btrId = ObjectId.Null;
            //创建新的图形数据库
            using (Database sourceDb = new Database(false, true))
            {
                //为资源数据库赋值
                sourceDb.ReadDwgFile(dwgFileName, System.IO.FileShare.Read, true, "");
                //读取资源数据库中实体
                List<Entity> ens = EntityOp.GetEntities(sourceDb);
                var oids = new ObjectIdCollection();
                //遍历实体
                foreach (var item in ens)
                {
                    //如果颜色为随层或随块
                    if (item.Color.IsByBlock || item.Color.IsByLayer)
                    {
                        //获取当前图层颜色
                        Color c = LayerOp.GetLayerColor(item.Layer, sourceDb);
                        //更改实体颜色
                        using (Transaction ts = sourceDb.TransactionManager.StartTransaction())
                        {
                            Entity ent = ts.GetObject(item.ObjectId, OpenMode.ForWrite) as Entity;
                            ent.Color = c;
                            ts.Commit();
                        }
                    }
                    //收集实体的objectId
                    oids.Add(item.ObjectId);
                }
                //当前数据库
                desDb = CadEnv.GetDataBase();
                //向数据库中添加块
                using (Transaction tr = desDb.TransactionManager.StartTransaction())
                {
                    var bt = tr.GetObject(desDb.BlockTableId, OpenMode.ForWrite) as BlockTable;
                    var btr = new BlockTableRecord();
                    btr.Name = blockName;
                    btrId = bt.Add(btr);
                    tr.AddNewlyCreatedDBObject(btr, true);
                    tr.Commit();
                }
                //克隆实体到块中
                IdMapping im = new IdMapping();
                //此处MangleName不可修改为Ignore
                sourceDb.WblockCloneObjects(oids, btrId, im, DuplicateRecordCloning.MangleName, false);
            }
            return btrId;


        }


        internal static void SaveDwgFiles(Database db)
        {
            bool flag = true;
            //遍历前台打开的所有图纸
            foreach (Document doc in Zapp.DocumentManager)
            {
                // 前台开图,使用命令保存
                if (doc.Database.Filename == db.Filename)
                {
                    doc.SendStringToExecute("_qsave\n", false, true, true); //不需要切换文档
                    flag = false;
                    break;
                }
            }
            if (flag)
            {
                // 后台开图,用数据库保存
                db.SaveAs(db.Filename, db.SecurityParameters);
            }
        }



}
}
