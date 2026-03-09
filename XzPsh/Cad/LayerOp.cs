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

namespace XzPsh
{
    class LayerOp
    {
        static public List<LayerTableRecord> GetLayers(Database db, Transaction trans, OpenMode mode = OpenMode.ForWrite)
        {
            List<LayerTableRecord> layers = new List<LayerTableRecord>();
            LayerTable lt = trans.GetObject(db.LayerTableId, mode) as LayerTable;
            foreach (var item in lt)
            {
                LayerTableRecord ltr = trans.GetObject(item, mode) as LayerTableRecord;
                layers.Add(ltr);
            }
            return layers;
        }

        static public List<LayerTableRecord> GetLayers(OpenMode mode = OpenMode.ForRead)
        {
            Database db = CadEnv.GetDataBase();
            List<LayerTableRecord> ltrs = new List<LayerTableRecord>();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                ltrs = GetLayers(db, trans, mode);
                trans.Commit();
            }
            return ltrs;
        }

        static public bool ExistLayer(string layerName)
        {
            List<LayerTableRecord> ltrs = GetLayers();
            foreach (var ltr in ltrs)
            {
                if (ltr.Name == layerName)
                {
                    return true;
                }
            }
            return false;
        }


        /// <summary>
        /// 判断是否存在：包含特定名字的图层
        /// </summary>
        /// <param name="namefield">特定名字</param>
        /// <returns></returns>
        static public bool ExistLayerLike(string namefield)
        {
            List<LayerTableRecord> ltrs = GetLayers();
            foreach (var ltr in ltrs)
            {
                if (ltr.Name.Contains(namefield))
                {
                    return true;
                }
            }
            return false;
        }



        /// <summary>
        /// 新增一个图层
        /// </summary>
        /// <param name="layerName"></param>
        /// <param name="r"></param>
        /// <param name="g"></param>
        /// <param name="b"></param>
        static public ObjectId AddLayer(string layerName, byte r = 255, byte g = 0, byte b = 0)
        {
            ObjectId resId = ObjectId.Null;
            Database db = CadEnv.GetDataBase();
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = trans.GetObject(db.LayerTableId, OpenMode.ForWrite) as LayerTable;
                LayerTableRecord ltr = new LayerTableRecord();
                ltr.Name = layerName;
                ltr.Color = ZwSoft.ZwCAD.Colors.Color.FromRgb(r, g, b);
                ltr.IsOff = false;
                resId = lt.Add(ltr);
                trans.AddNewlyCreatedDBObject(ltr, true);
                trans.Commit();
            }
            return resId;
        }

        static public void AddLayer_safe(string layerName, byte r = 255, byte g = 0, byte b = 0)
        {
            if (!ExistLayer(layerName))
            {
                AddLayer(layerName, r, g, b);
            }
        }

        static public void SetAsCLayer(ObjectId layerId)
        {
            CadEnv.GetDataBase().Clayer = layerId;
        }

        static public bool SetAsCLayer(string layerName)
        {
            // name to id ?
            List<LayerTableRecord> ltrs = GetLayers();
            foreach (var ltr in ltrs)
            {
                if (ltr.Name == layerName)
                {
                    SetAsCLayer(ltr.ObjectId);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取图层颜色
        /// </summary>
        /// <param name="layerName"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public static Color GetLayerColor(string layerName,Database db)
        {
            Color c = new Color();           
            using (Transaction trans = db.TransactionManager.StartTransaction())
            {
                LayerTable lt = trans.GetObject(db.LayerTableId, OpenMode.ForRead) as LayerTable;              
                LayerTableRecord ltr = trans.GetObject(lt[layerName], OpenMode.ForRead) as LayerTableRecord;
                c = ltr.Color;
                trans.Commit();
            }
            return c;

        }
    }
}
