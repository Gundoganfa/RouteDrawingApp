using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using RouteDrawingApp.Models;

namespace RouteDrawingApp
{
    // Çizimle ilgili tüm işlemleri yöneten yardımcı sınıf
    public static class DrawingHelper
    {
        // Canvas üzerine küçük kırmızı bir nokta çizer
        public static void DrawPoint(Canvas canvas, Point point)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = 5,
                Height = 5,
                Fill = Brushes.Red
            };
            Canvas.SetLeft(ellipse, point.X - 2.5);
            Canvas.SetTop(ellipse, point.Y - 2.5);
            canvas.Children.Add(ellipse);
        }

        // İki nokta arasında düz çizgi çizer ve tıklanabilir hale getirir
        // İki nokta arasında düz çizgi çizer ve tıklanabilir hale getirir
        public static Line DrawLine(Canvas canvas, Point from, Point to)
        {
            Line line = new Line
            {
                X1 = from.X,
                Y1 = from.Y,
                X2 = to.X,
                Y2 = to.Y,
                Stroke = Brushes.DarkRed,
                StrokeThickness = 2,
                Tag = false // Başlangıçta seçilmemiş
            };

            canvas.Children.Add(line);
            return line; // Oluşturulan Line nesnesini geri döndür
        }

        // İki çizgi arasındaki köşeye yay (fillet) çizer ve segment listesine ekler
        public static void AddFilletAt(Canvas canvas, List<DrawingSegment> segments, Point corner, Line l1, Line l2)
        {
            double radius = 20;

            // Her çizginin köşeye göre yönünü al
            Vector v1 = GeometryHelper.GetDirectionVector(l1, corner);
            Vector v2 = GeometryHelper.GetDirectionVector(l2, corner);
            v1.Normalize();
            v2.Normalize();

            // Yayın başlangıç ve bitiş noktalarını hesapla
            Point arcStart = corner + v1 * radius;
            Point arcEnd = corner + v2 * radius;

            // Yayın dönüş yönünü belirle (saat yönü / tersine)
            double cross = Vector.CrossProduct(v1, v2);
            SweepDirection sweep = (cross < 0) ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;
            bool isClockwise = (sweep == SweepDirection.Clockwise);

            // PathGeometry ile yay çizimi hazırla
            PathFigure figure = new PathFigure
            {
                StartPoint = arcStart,
                Segments = {
                    new ArcSegment
                    {
                        Point = arcEnd,
                        Size = new Size(radius, radius),
                        SweepDirection = sweep,
                        IsLargeArc = false
                    }
                }
            };

            PathGeometry geometry = new PathGeometry();
            geometry.Figures.Add(figure);

            Path arcPath = new Path
            {
                Stroke = Brushes.Orange,
                StrokeThickness = 2,
                Data = geometry,
                Tag = false // seçilmedi
            };

            arcPath.MouseLeftButtonDown += (s, e) =>
            {
                bool isSelected = (bool)(arcPath.Tag ?? false);
                arcPath.Stroke = isSelected ? Brushes.Orange : Brushes.LimeGreen;
                arcPath.Tag = !isSelected;
                e.Handled = true;
            };

            canvas.Children.Add(arcPath);

            // Segment listesine yay olarak kaydet (G-code için)
            segments.Add(new DrawingSegment
            {
                Start = arcStart,
                End = arcEnd,
                Type = SegmentType.Arc,
                IsClockwise = isClockwise,
                CenterOffset = new Vector(corner.X - arcStart.X, corner.Y - arcStart.Y)
            });
        }

        // Seçili çizgileri kesikli hale getir veya normale döndür
        public static void ToggleDashedLines(Canvas canvas)
        {
            foreach (var child in canvas.Children)
            {
                if (child is Line line && (bool)(line.Tag ?? false))
                {
                    if (line.StrokeDashArray.Count > 0)
                        line.StrokeDashArray.Clear();
                    else
                        line.StrokeDashArray = new DoubleCollection() { 4, 2 };
                }
                else if (child is Path arc && (bool)(arc.Tag ?? false))
                {
                    if (arc.StrokeDashArray.Count > 0)
                        arc.StrokeDashArray.Clear();
                    else
                        arc.StrokeDashArray = new DoubleCollection() { 4, 2 };
                }
            }
        }

        // Canvas üzerine arka plan ızgara çizgileri çizer
        public static void DrawGridLines(Canvas canvas)
        {
            double gridSize = 20;

            // Dikey çizgiler
            for (double x = 0; x < canvas.Width; x += gridSize)
            {
                Line line = new Line
                {
                    X1 = x,
                    Y1 = 0,
                    X2 = x,
                    Y2 = canvas.Height,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                canvas.Children.Add(line);
            }

            // Yatay çizgiler
            for (double y = 0; y < canvas.Height; y += gridSize)
            {
                Line line = new Line
                {
                    X1 = 0,
                    Y1 = y,
                    X2 = canvas.Width,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                canvas.Children.Add(line);
            }
        }
    }
}