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
    class SelectObject
    {
        /// <summary>
        /// 选择单个实体
        /// </summary>
        /// <param name="message">提示信息</param>
        /// <returns>实体</returns>
        public Entity SelectEntity(string message)
        {
            Editor ed = CadEnv.GetEditor();
            PromptEntityOptions option1 = new PromptEntityOptions(message);
            PromptEntityResult res1 = ed.GetEntity(option1);
            Entity ent = null;
            if (res1.Status == PromptStatus.OK)
            {
                ent= EntityOp.GetEntityFromId(res1.ObjectId);
            }
            return ent;
        }
        /// <summary>
        /// 选择满足过滤条件的实体集合
        /// </summary>
        /// <param name="typeValue">过滤条件</param>
        /// <returns>实体集合</returns>
        public DBObjectCollection GetSelection(TypedValue[] typeValue)
        {
            Database db = CadEnv.GetDataBase();
            Editor ed = CadEnv.GetEditor();
            Entity ent = null;
            DBObjectCollection entityCollection = new DBObjectCollection();
            PromptSelectionOptions selops = new PromptSelectionOptions();
            //建立过滤器
            SelectionFilter filter = new SelectionFilter(typeValue);
            //按照过滤器进行选择
            PromptSelectionResult ents = ed.GetSelection(selops, filter);
            if (ents.Status == PromptStatus.OK)
            {
                SelectionSet ss = ents.Value;
                foreach (ObjectId id in ss.GetObjectIds())
                {
                    ent = EntityOp.GetEntityFromId(id);
                    if (ent != null)
                    {
                        entityCollection.Add(ent);
                    }
                }
            }
            return entityCollection;
        }


    }
}
