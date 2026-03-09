using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XzPsh
{
    class EquipComparer : IComparer<EquipParam>
    {
        public int Compare(EquipParam ep1,EquipParam ep2)
        {
            //最先排序列数，列数大的放在前面
            if (ep1.m_columnCount.CompareTo(ep2.m_columnCount) != 0)
            {
                return -ep1.m_columnCount.CompareTo(ep2.m_columnCount);
            }
            //其次排列车宽，车宽长的放在前面
            else if (ep1.m_carWidth.CompareTo(ep2.m_carWidth) != 0)
            {
                return -ep1.m_carWidth.CompareTo(ep2.m_carWidth);
            }
            //都相同则保持位置不变
            else
            {
                return 0;
            }
        }


    }
}
