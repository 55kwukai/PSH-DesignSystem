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
    public class LineJig : EntityJig
    {
        Line myline;
        public Point3d startpoint;
        public Point3d endpoint;
        int count;
        public LineJig() : base(new Line())
        {
            myline = new Line();
            count = 0;
        }
        /// <summary>
        /// 即时绘图对信息进行显示            ****当执行ed.drag（）时调用
        /// </summary>
        /// <param name="prompts"></param>
        /// <returns></returns>
        protected override SamplerStatus Sampler(JigPrompts prompts)
        {
            JigPromptPointOptions pntops = new JigPromptPointOptions();
            pntops.UserInputControls = (UserInputControls.Accept3dCoordinates | UserInputControls.NoZeroResponseAccepted | UserInputControls.NoNegativeResponseAccepted);
            pntops.UseBasePoint = false;
            pntops.DefaultValue = new Point3d();
            if (count == 0)
            {
                pntops.Message = "\n选择第一个角点";
                PromptPointResult pntres = prompts.AcquirePoint(pntops);
                PromptStatus ss = pntres.Status;
                if (ss == PromptStatus.OK)
                {
                    startpoint = pntres.Value;
                    endpoint = pntres.Value;     //此时实际应该只更新startpoint，但为了便于Update，所以对endpoint也进行了赋值
                    return SamplerStatus.OK;
                }
            }
            if (count == 1)
            {
                pntops.Message = "\n选择第二个角点";
                PromptPointResult pntres = prompts.AcquirePoint(pntops);
                if (pntres.Status == PromptStatus.OK)
                {
                    endpoint = pntres.Value;
                    return SamplerStatus.OK;
                }
            }
            return SamplerStatus.Cancel;
        }
        /// <summary>
        /// 数据更新                  ****当执行ed.drag（）时调用
        /// </summary>
        /// <returns></returns>
        protected override bool Update()
        {
            ((Line)Entity).StartPoint = startpoint;
            ((Line)Entity).EndPoint = endpoint;
            return true;
        }
        public void SetCounter(int i)
        {
            this.count = i;
        }
        public Entity Entity
        {
            get
            {
                return base.Entity;
            }
        }
    }
}

