using System.Collections.Generic;
using System.Windows;
using System.Windows.Shapes;

namespace RouteDrawingApp
{
    // Geometri hesaplamaları için yardımcı sınıf
    public static class GeometryHelper
    {
        // İki çizgi arasında ortak bir nokta (kesişim) olup olmadığını kontrol eder
        public static Point? GetCommonPoint(Line a, Line b)
        {
            Point a1 = new Point(a.X1, a.Y1);
            Point a2 = new Point(a.X2, a.Y2);
            Point b1 = new Point(b.X1, b.Y1);
            Point b2 = new Point(b.X2, b.Y2);

            if (Distance(a1, b1) < 1) return a1;
            if (Distance(a1, b2) < 1) return a1;
            if (Distance(a2, b1) < 1) return a2;
            if (Distance(a2, b2) < 1) return a2;

            return null;
        }

        // Bir çizgiyi belirli bir köşeden itibaren belirtilen mesafe kadar kısaltır
        public static void ShortenLineAtCorner(Line line, Point corner, double distance)
        {
            Point p1 = new Point(line.X1, line.Y1);
            Point p2 = new Point(line.X2, line.Y2);

            // Köşeye göre yön vektörü hesapla
            Vector dir = (corner == p1) ? (p2 - p1) : (p1 - p2);
            dir.Normalize();

            // Yeni köşe noktası
            Point newCorner = corner + dir * distance;

            // Yeni köşe noktasını çizgiye uygula
            if (corner == p1)
            {
                line.X1 = newCorner.X;
                line.Y1 = newCorner.Y;
            }
            else
            {
                line.X2 = newCorner.X;
                line.Y2 = newCorner.Y;
            }
        }

        // İki nokta arasındaki uzaklığı hesaplar
        public static double Distance(Point a, Point b)
        {
            return (a - b).Length;
        }

        // Bir çizgi üzerindeki bir noktaya göre yön vektörü döner
        public static Vector GetDirectionVector(Line line, Point fromPoint)
        {
            Point other = (Distance(fromPoint, new Point(line.X1, line.Y1)) < 1)
                ? new Point(line.X2, line.Y2)
                : new Point(line.X1, line.Y1);

            return other - fromPoint;
        }
    }
}
