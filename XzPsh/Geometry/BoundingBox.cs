using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    class BoundingBox
    {
        public double m_xMin = double.MaxValue;
        public double m_xMax = -double.MaxValue;
        public double m_yMin = double.MaxValue;
        public double m_yMax = -double.MaxValue;
        public double m_zMin = 0;
        public double m_zMax = 0;

        public Point3d Center()
        {
            return new Point3d((m_xMin + m_xMax) / 2.0, (m_yMin + m_yMax) / 2.0, (m_zMin + m_zMax) / 2.0);
        }

        public double GetLengthX()
        {
            return m_xMax - m_xMin;
        }

        public double GetLengthY()
        {
            return m_yMax - m_yMin;
        }

        // 对角线长度
        public double GetDiagLength()
        {
            double dx = GetLengthX();
            double dy = GetLengthY();
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
