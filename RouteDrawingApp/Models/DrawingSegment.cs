using System.Windows;

namespace RouteDrawingApp.Models
{
    public enum SegmentType
    {
        Line,
        Arc
    }

    public class DrawingSegment
    {
        public Point Start { get; set; }
        public Point End { get; set; }
        public SegmentType Type { get; set; }

        public bool IsClockwise { get; set; } = true;

        public Vector CenterOffset { get; set; } = new Vector();
    }
}