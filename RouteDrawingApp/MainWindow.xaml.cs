// MainWindow.xaml.cs - Arc, Fillet ve Nokta/Çizgi çizim destekli WPF grafik arayüzü
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using IO = System.IO;
using RouteDrawingApp.Models;

namespace RouteDrawingApp
{
    public enum DrawMode
    {
        None,
        DrawLine,
        DrawArc,
        Fillet
    }

    public partial class MainWindow : Window
    {
        private List<DrawingSegment> segments = new List<DrawingSegment>(); // Her segmentin tipiyle birlikte tutulduğu liste
        private bool isDrawing = false;
        private bool isFilletMode = false;
        private DrawMode currentMode = DrawMode.None;

        private Path arcPreviewPath = null;
        private Point? lastPoint = null; // Son sabitlenen nokta bilgisi
        private double arcRadius = 20; // Yay çizimi için yarıçap değeri

        public MainWindow()
        {
            InitializeComponent();
            DrawGridLines();
            DrawCanvas.MouseMove += DrawCanvas_MouseMove;
            DrawCanvas.MouseLeftButtonDown += DrawCanvas_MouseLeftButtonDown;


            // Klavye kısayolları için olay dinleyicisi ekle
            this.KeyDown += MainWindow_KeyDown;
        }

        // Grid çizgilerini çizen yardımcı metot
        private void DrawGridLines()
        {
            DrawingHelper.DrawGridLines(DrawCanvas);
        }

        private void ExportToGCode(string filePath)
        {
            if (segments.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak çizim bulunamadı.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            GCodeExporter.Export(segments, filePath);
        }

        private void ClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            DrawCanvas.Children.Clear();
            segments.Clear();
            lastPoint = null;

            // Grid çizgilerini yeniden çiz
            DrawGridLines();

            if (arcPreviewPath != null)
            {
                DrawCanvas.Children.Remove(arcPreviewPath);
                arcPreviewPath = null;
            }
        }

        private void ExportGCode_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "G-Code Files (*.gcode)|*.gcode|All files (*.*)|*.*",
                FileName = "rota"
            };

            if (dlg.ShowDialog() == true)
            {
                ExportToGCode(dlg.FileName);
                MessageBox.Show("G-code dosyası kaydedildi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ToggleDrawing_Click(object sender, RoutedEventArgs e)
        {
            isDrawing = !isDrawing;
            isFilletMode = false;
            currentMode = isDrawing ? DrawMode.DrawLine : DrawMode.None;
            ToggleDrawButton.Content = isDrawing ? "Çizimi Bitir" : "Çizime Başla";

            if (arcPreviewPath != null)
            {
                DrawCanvas.Children.Remove(arcPreviewPath);
                arcPreviewPath = null;
            }
        }

        private void ToggleDashed_Click(object sender, RoutedEventArgs e)
        {
            DrawingHelper.ToggleDashedLines(DrawCanvas);
        }

        private void EnableFilletMode_Click(object sender, RoutedEventArgs e)
        {
            isFilletMode = true;
            isDrawing = false;
            currentMode = DrawMode.Fillet;
            ToggleDrawButton.Content = "Çizime Başla";
            MessageBox.Show("Fillet modu aktif. Köşe noktaya tıklayın.", "Fillet", MessageBoxButton.OK, MessageBoxImage.Information);

            if (arcPreviewPath != null)
            {
                DrawCanvas.Children.Remove(arcPreviewPath);
                arcPreviewPath = null;
            }
        }

        private void StartArcMode_Click(object sender, RoutedEventArgs e)
        {
            currentMode = DrawMode.DrawArc;
            isDrawing = false;
            isFilletMode = false;
            ToggleDrawButton.Content = "Çizime Başla";
            MessageBox.Show("Arc modu aktif. Son noktadan imlece yay çizilecek, tıklayınca sabitlenecek.", "Arc Modu", MessageBoxButton.OK, MessageBoxImage.Information);

            if (arcPreviewPath != null)
            {
                DrawCanvas.Children.Remove(arcPreviewPath);
                arcPreviewPath = null;
            }
        }

        private void DrawCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (currentMode != DrawMode.DrawArc || lastPoint == null)
                return;

            Point start = lastPoint.Value;
            Point end = e.GetPosition(DrawCanvas);

            // Başlangıç ve bitiş noktaları aynıysa yay çizilemez
            if (GeometryHelper.Distance(start, end) < 0.1)
                return;

            Vector v = end - start;
            v.Normalize();

            Point arcStart = start;
            Point arcEnd = end;

            // Saat yönü hesaplaması düzeltildi
            SweepDirection sweep = Vector.CrossProduct(new Vector(1, 0), v) < 0 ?
                SweepDirection.Counterclockwise : SweepDirection.Clockwise;

            PathFigure figure = new PathFigure
            {
                StartPoint = arcStart,
                Segments = {
                    new ArcSegment
                    {
                        Point = arcEnd,
                        Size = new Size(arcRadius, arcRadius),
                        SweepDirection = sweep,
                        IsLargeArc = false
                    }
                }
            };

            PathGeometry geometry = new PathGeometry();
            geometry.Figures.Add(figure);

            if (arcPreviewPath == null)
            {
                arcPreviewPath = new Path { Stroke = Brushes.Orange, StrokeThickness = 2, Data = geometry };
                DrawCanvas.Children.Add(arcPreviewPath);
            }
            else
            {
                arcPreviewPath.Data = geometry;
            }
        }

        private void DrawCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPoint = e.GetPosition(DrawCanvas);

            if (currentMode == DrawMode.DrawArc && lastPoint != null)
            {
                // Başlangıç ve bitiş noktaları aynıysa işlemi yapma
                if (GeometryHelper.Distance(lastPoint.Value, clickPoint) < 0.1)
                    return;

                // Saat yönü hesaplaması
                Vector v = clickPoint - lastPoint.Value;
                v.Normalize();
                bool isClockwise = Vector.CrossProduct(new Vector(1, 0), v) >= 0;

                // Yayın merkez noktası hesaplaması
                Vector centerOffset = new Vector((clickPoint.X - lastPoint.Value.X) / 2, (clickPoint.Y - lastPoint.Value.Y) / 2);

                // Arc sabitleme
                if (arcPreviewPath != null)
                {
                    arcPreviewPath.Stroke = Brushes.Orange;
                    arcPreviewPath.StrokeThickness = 2;
                    DrawCanvas.Children.Remove(arcPreviewPath);
                    arcPreviewPath = null;
                }

                // Sabit yay çizgisi ekle
                Path arcPath = new Path();
                PathFigure figure = new PathFigure
                {
                    StartPoint = lastPoint.Value,
                    Segments = {
                        new ArcSegment
                        {
                            Point = clickPoint,
                            Size = new Size(arcRadius, arcRadius),
                            SweepDirection = isClockwise ? SweepDirection.Clockwise : SweepDirection.Counterclockwise,
                            IsLargeArc = false
                        }
                    }
                };

                PathGeometry geometry = new PathGeometry();
                geometry.Figures.Add(figure);
                arcPath.Data = geometry;
                arcPath.Stroke = Brushes.DarkRed;
                arcPath.StrokeThickness = 2;
                arcPath.Tag = false; // Seçili değil
                arcPath.MouseLeftButtonDown += Arc_MouseLeftButtonDown;
                DrawCanvas.Children.Add(arcPath);

                DrawingHelper.DrawPoint(DrawCanvas, clickPoint);
                DrawingSegment arcSegment = new DrawingSegment
                {
                    Start = lastPoint.Value,
                    End = clickPoint,
                    Type = SegmentType.Arc,
                    IsClockwise = isClockwise,
                    CenterOffset = centerOffset
                };

                segments.Add(arcSegment);
                lastPoint = clickPoint;
                return;
            }

            if (isFilletMode)
            {
                TryAddFilletAt(clickPoint);
                return;
            }

            if (!isDrawing) return;

            DrawingHelper.DrawPoint(DrawCanvas, clickPoint);

            if (lastPoint != null)
            {
                Line newLine = DrawingHelper.DrawLine(DrawCanvas, lastPoint.Value, clickPoint);

                // Çizgiye fare tıklama olayı ekle
                if (newLine != null)
                {
                    newLine.Tag = false; // Seçili değil
                    newLine.MouseLeftButtonDown += Line_MouseLeftButtonDown;
                }

                segments.Add(new DrawingSegment { Start = lastPoint.Value, End = clickPoint, Type = SegmentType.Line });
            }

            lastPoint = clickPoint;
        }

        private void TryAddFilletAt(Point clickPoint)
        {
            double threshold = 10;
            var lines = new List<Line>();

            foreach (var child in DrawCanvas.Children)
                if (child is Line line) lines.Add(line);

            if (lines.Count < 2) return; // En az 2 çizgi gerekli

            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = i + 1; j < lines.Count; j++)
                {
                    var line1 = lines[i];
                    var line2 = lines[j];
                    Point? common = GeometryHelper.GetCommonPoint(line1, line2);

                    if (common.HasValue && GeometryHelper.Distance(clickPoint, common.Value) < threshold)
                    {
                        GeometryHelper.ShortenLineAtCorner(line1, common.Value, 20);
                        GeometryHelper.ShortenLineAtCorner(line2, common.Value, 20);
                        DrawingHelper.AddFilletAt(DrawCanvas, segments, common.Value, line1, line2);
                        return;
                    }
                }
            }

            // Köşe bulunamadığında kullanıcıya bildir
            MessageBox.Show("Seçilen konumda köşe bulunamadı.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Line_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isDrawing) return;

            Line clickedLine = sender as Line;
            if (clickedLine == null) return;

            bool isSelected = (bool)(clickedLine.Tag ?? false);

            clickedLine.Stroke = isSelected ? Brushes.DarkRed : Brushes.Green;
            clickedLine.Tag = !isSelected;

            e.Handled = true;
        }

        private void Arc_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isDrawing) return;

            Path clickedArc = sender as Path;
            if (clickedArc == null) return;

            bool isSelected = (bool)(clickedArc.Tag ?? false);

            clickedArc.Stroke = isSelected ? Brushes.DarkRed : Brushes.Green;
            clickedArc.Tag = !isSelected;

            e.Handled = true;
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            // Escape tuşu ile çizim modlarından çıkma
            if (e.Key == Key.Escape)
            {
                isDrawing = false;
                isFilletMode = false;
                currentMode = DrawMode.None;
                ToggleDrawButton.Content = "Çizime Başla";

                if (arcPreviewPath != null)
                {
                    DrawCanvas.Children.Remove(arcPreviewPath);
                    arcPreviewPath = null;
                }

                MessageBox.Show("Çizim modu kapatıldı.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }
    }
}