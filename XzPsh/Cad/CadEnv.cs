/* 2021-8-18
 * 注意：不在这里写异常捕捉语句
 * 
 * 
 * 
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

namespace XzPsh
{
    class CadEnv
    {
        static public Application GetApp()
        {
            return (ZwSoft.ZwCAD.ApplicationServices.Application.ZcadApplication as Application);
        }

        static public void UpdateScreen()
        {
            ZwSoft.ZwCAD.ApplicationServices.Application.UpdateScreen();
        }

        static public Document GetDoc()
        {
            return ZwSoft.ZwCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
        }

        static public DocumentLock DocLock()
        {
            return GetDoc().LockDocument();
        }

        static public Database GetDataBase()
        {
            return GetDoc().Database;
        }

        static public Database GetDataBase1()
        {
            return HostApplicationServices.WorkingDatabase;
        }

        static public Editor GetEditor()
        {
            return GetDoc().Editor;
        }

        static public void WriteMessage(string str)
        {
            GetEditor().WriteMessage(str + "\n");
        }

        static public BlockTable GetBlockTable(OpenMode mode)
        {
            Database db = GetDataBase();
            BlockTable bt = null;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                bt = tr.GetObject(db.BlockTableId, mode) as BlockTable;
                tr.Commit();
            }
            return bt;
        }

        static public DBObject GetObject(ObjectId id, OpenMode mode, Database db)
        {
            DBObject obj = null;
            using (Transaction trans =  db.TransactionManager.StartTransaction())
            {
                obj = trans.GetObject(id, mode);
                trans.Commit();
            }
            return obj;
        }


 

        /// <summary>
        /// 往指定图层添加实体
        /// </summary>
        /// <param name="en"></param>
        /// <param name="layerName"></param>
        static public void AddEnties(Entity en, string layerName)
        {

        }




    }
}
