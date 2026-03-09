using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// 设备参数类，存放设备长宽等信息
// Created on 20220220 By LZW

namespace XzPsh
{
    public class EquipParam
    {
        public double m_width = 0;
        public double m_deep = 0;
        public string m_name = null;
        public string m_number = null;
        public int m_columnCount = 0;
        public int m_tierCount = 0;
        public double m_carLength = 0;
        public double m_carWidth = 0;
        public string m_type = null;
        public bool m_isIndoor;


        /// <summary>
        /// 获取不同机型**摆放宽度**
        /// </summary>
        /// <returns></returns>
        public double GetEquipPutWidth()
        {
            double d = 0;
            if (m_type == EquipEnum._A2 || m_type == EquipEnum._H2)
            {
                if (m_columnCount == 1)
                {
                    d = m_width + 350;
                }
                else
                {
                    d = m_width + 200;
                }
            }
            else if (m_type == EquipEnum._AA || m_type == EquipEnum._AB)
            {
                if (m_columnCount == 1)
                {
                    d = m_width + 450;
                }
                else
                {
                    d = m_width + 300;
                }
            }
            else if (m_type == EquipEnum._A3)
            {
                if (m_columnCount == 1)
                {
                    d = m_width + 520;
                }
                else
                {
                    d = m_width + 370;
                }
            }
            else if (m_type==EquipEnum._AC)
            {
                d = m_width + 320;
            }
            else if (m_type==EquipEnum._AE)
            {
                d = m_width + 350;
            }

            return d;
        }

        /// <summary>
        /// 设定获取不同宽度下最优先的摆放车型
        /// </summary>
        /// <returns></returns>
        public EquipParam GetNormalEquip()
        {
            if (m_carWidth == 1900 || m_carWidth == 2000)
            {
                if (m_carLength == 5200)
                {
                    return this;
                }
            }
            if (m_carWidth == 1850)
            {
                if (m_carLength == 5000)
                {
                    return this;
                }
            }
            if (m_carWidth == 1800)
            {
                if (m_carLength == 4700)
                {
                    return this;
                }
            }
            return null;
        }
        /// <summary>
        /// 检测过道距离的修正值     ***最大差值为200mm
        /// </summary>
        /// <returns></returns>
        public double GetAisleErrorValue()
        {
            if (m_type == EquipEnum._AA)
            {
                return 100;
            }
            else if (m_type == EquipEnum._A3 || m_type == EquipEnum._A4 || m_type == EquipEnum._A5
                || m_type == EquipEnum._AC || m_type == EquipEnum._AE)
            {
                return 200;
            }
            else if (m_type == EquipEnum._A2 || m_type == EquipEnum._AB || m_type == EquipEnum._H2)
            {
                return 150;
            }
            else
            {
                return 0;
            }

        }

        /// <summary>
        /// 获取车型到墙的摆放距离
        /// </summary>
        /// <returns></returns>
        public double GetEquipToWallDis()
        {
            if (m_type == EquipEnum._A2)
            {
                return 250;
            }
            else if (m_type == EquipEnum._A3)
            {
                return 300;
            }
            else if (m_type == EquipEnum._AA || m_type == EquipEnum._AB)
            {
                return 200;
            }
            //待修改完善补充
            else
            {
                return 250;
            }
        }

        /// <summary>
        /// 获取不同机型，背靠背摆放时的间距
        /// </summary>
        /// <returns></returns>
        public double GetEquipToEquipDis()
        {
            if (m_type == EquipEnum._A2 || m_type == EquipEnum._H2)
            {
                return 300;
            }
            else if (m_type == EquipEnum._A3 || m_type == EquipEnum._AC || m_type == EquipEnum._AE || m_type == EquipEnum._A4)
            {
                return 350;
            }
            //待修改完善补充
            else if (m_type == EquipEnum._A7 || m_type == EquipEnum._A8)
            {
                return 450;
            }
            else
            {
                return 400;
            }
        }



        //TODO：室外PSH


        /// <summary>
        /// 获取室外PSH 区与与之间的间距
        /// </summary>
        /// <returns></returns>
        public double OutdoorAreaDis()
        {
            if (m_type==EquipEnum._A3||m_type==EquipEnum._A4)
            {
                return 350;
            }
            else
            {
                return 400;
            }

        }


    }
}
