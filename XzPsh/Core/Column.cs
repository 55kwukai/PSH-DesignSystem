/* 2021-08-27 Created by Lin
 * 柱子类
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
    class Column
    {
        public Point2d m_center;    // Column center knot/point
        public Polyline m_contour;  // Contour of the column, boundary, rectangle

        public Point2d m_minPnt;    // Extends, left-down corner
        public Point2d m_maxPnt;    // Extends, Right-up corner

        public Column m_west;       // Column on the Left side of the current column
        public Column m_east;
        public Column m_north;
        public Column m_south;
    }
}
