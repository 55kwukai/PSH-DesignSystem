using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZwSoft.ZwCAD.DatabaseServices;
using ZwSoft.ZwCAD.Geometry;

namespace XzPsh
{
    using Path = List<ClipperLib.IntPoint>;
    using Paths = List<List<ClipperLib.IntPoint>>;

    class ClipperAdaptor
    {
        public static double factor = 1.0e10;

        public static Path toPath(Polyline poly)
        {
            Path path = new Path();
            for (int i=0;i<poly.NumberOfVertices;i++)
            {
                Point2d pt = poly.GetPoint2dAt(i);
                double x = pt.X * factor;
                double y = pt.Y * factor;
                path.Add(new ClipperLib.IntPoint(x, y));
            }
            return path;
        }

        public static Paths toPaths(List<Polyline> polys)
        {
            Paths paths = new Paths();
            for (int i=0;i<polys.Count;i++)
            {
                paths.Add(toPath(polys[i]));
            }
            return paths;
        }

        public static Path toPath(Line line)
        {
            Path path = new Path();
            path.Add(new ClipperLib.IntPoint(line.StartPoint.X * factor, line.StartPoint.Y * factor));
            path.Add(new ClipperLib.IntPoint(line.EndPoint.X * factor, line.EndPoint.Y * factor));
            return path;
        }

        public static Paths toPaths(List<Line> lines)
        {
            Paths paths = new Paths();
            for (int i = 0; i< lines.Count; i++)
            {
                paths.Add(toPath(lines[i]));
            }
            return paths;
        }

        public static SPolyline toSPoly(Path path)
        {
            SPolyline poly = new SPolyline();
            for (int i=0;i<path.Count;i++)
            {
                ClipperLib.IntPoint ipt = path[i];
                double x = ipt.X / factor;
                double y = ipt.Y / factor;
                poly.Add(new Point3d(x, y, 0));
            }
            return poly;
        }

        public static List<SPolyline> toSPolys(Paths paths)
        {
            List<SPolyline> sPolys = new List<SPolyline>();
            for (int i=0;i<paths.Count;i++)
            {
                sPolys.Add(toSPoly(paths[i]));
            }
            return sPolys;
        }

        public static List<Line> Clip(List<Line> lines, Polyline wnd,  ClipperLib.ClipType ct = ClipperLib.ClipType.ctIntersection)
        {
            Path wndPath = toPath(wnd);
            Paths linePaths = toPaths(lines);

            ClipperLib.Clipper c = new ClipperLib.Clipper();
            ClipperLib.PolyTree tree = new ClipperLib.PolyTree();
            c.AddPath(wndPath, ClipperLib.PolyType.ptClip, true);
            c.AddPaths(linePaths, ClipperLib.PolyType.ptSubject, false);
            c.Execute(ct, tree);

            List<Line> retLines = new List<Line>();
            foreach (var child in tree.Childs)
            {
                if (child.Contour.Count > 0)
                {
                    SPolyline poly = toSPoly(child.Contour);
                    Line line = new Line(poly.StartPoint(), poly.EndPoint());
                    retLines.Add(line);
                }
            }
            return retLines;
        }

        public static List<Line> Intersect(List<Line> lines, Polyline wnd)
        {
            return Clip(lines, wnd, ClipperLib.ClipType.ctIntersection);
        }


    }
}
