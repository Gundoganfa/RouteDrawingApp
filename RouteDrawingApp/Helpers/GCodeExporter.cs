using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using RouteDrawingApp.Models;

namespace RouteDrawingApp
{
    /// <summary>
    /// G-code çıktısı üreten sınıf: çizilen segmentlere göre komutlar üretir.
    /// </summary>
    public static class GCodeExporter
    {
        public static void Export(List<DrawingSegment> segments, string filePath)
        {
            if (segments == null || segments.Count == 0)
                return;

            List<string> gcodeLines = new List<string>
            {
                "G21 ; Set units to millimeters",
                "G90 ; Absolute positioning",
                $"G0 X{segments[0].Start.X.ToString("F2", CultureInfo.InvariantCulture)} Y{segments[0].Start.Y.ToString("F2", CultureInfo.InvariantCulture)} ; Move to start"
            };

            foreach (var segment in segments)
            {
                if (segment.Type == SegmentType.Line)
                {
                    gcodeLines.Add($"G1 X{segment.End.X.ToString("F2", CultureInfo.InvariantCulture)} Y{segment.End.Y.ToString("F2", CultureInfo.InvariantCulture)} F1000");
                }
                else if (segment.Type == SegmentType.Arc)
                {
                    string direction = segment.IsClockwise ? "G2" : "G3";
                    gcodeLines.Add($"{direction} X{segment.End.X.ToString("F2", CultureInfo.InvariantCulture)} Y{segment.End.Y.ToString("F2", CultureInfo.InvariantCulture)} I{segment.CenterOffset.X.ToString("F2", CultureInfo.InvariantCulture)} J{segment.CenterOffset.Y.ToString("F2", CultureInfo.InvariantCulture)}");
                }
            }

            gcodeLines.Add("M30 ; End of program");
            File.WriteAllLines(filePath, gcodeLines);
        }
    }
}