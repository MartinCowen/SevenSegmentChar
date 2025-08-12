// A user control for a 7 segment display
// Each segment is clickable, which toggles the segment color between on and off
// User can set ColorOn and ColorOff, default is firebrick red on and light gray off
// User can set the display with an array of bools corresponding to segments a to g
// User gets an event segs_changed when the display has been changed, read the current value with GetSegsOn
// segment shape drawing was taken from https://github.com/AleksandraTe/7_segment/blob/master/7_SEG/7_SEG/7segment.cs

using System.Drawing.Drawing2D;


namespace SevenSegmentChar
{
    public partial class _7segment : UserControl
    {
        private Color colorOff = Color.LightGray;

        public Color GetColOff()
        {
            return colorOff;
        }

        public void SetColOff(Color value)
        {
            colorOff = value;
        }
        private Color colorOn = Color.Firebrick;

        public Color GetColOn()
        {
            return colorOn;
        }

        public void SetColOn(Color value)
        {
            colorOn = value;
        }

        private int scale = 2;
        private const int seg_a = 0;
        private const int seg_b = 1;
        private const int seg_c = 2;
        private const int seg_d = 3;
        private const int seg_e = 4;
        private const int seg_f = 5;
        private const int seg_g = 6;

        
        private bool[] segs_on = new bool[7];
        public bool[] GetSegsOn()
        {
            return segs_on;
        }
        public void SetSegsOn(bool[] value)
        {
            segs_on = value;
            this.Invalidate();
        }
        public event EventHandler segs_changed;
 
        public struct Shape
        {
            public Point[] Points;  
            public Shape(Point[] points)
            {
                Points = points;
            }
        }

        public Shape[] segments = new Shape[7];


        public _7segment()
        {
            InitializeComponent();
            DoubleBuffered = true;
            segments[seg_a] = createHorSeg(10, 8);
            segments[seg_b] = createVertSeg(70, 10);
            segments[seg_c] = createVertSeg(70, 74);
            segments[seg_d] = createHorSeg(10, 136);
            segments[seg_e] = createVertSeg(10, 74);
            segments[seg_f] = createVertSeg(10, 10);
            segments[seg_g] = createHorSeg(10, 72);
        }

        protected virtual void on_segs_changed()
        {
            segs_changed?.Invoke(this, EventArgs.Empty);
        }

        private Shape createVertSeg(int x, int y)
        {
            Point point1 = new Point((x - 5) * scale, (y + 5) * scale);
            Point point2 = new Point(x * scale, y * scale);
            Point point3 = new Point((x + 5) * scale, (y + 5) * scale);
            Point point4 = new Point((x - 5) * scale, (y + 55) * scale);
            Point point5 = new Point(x * scale, (y + 60) * scale);
            Point point6 = new Point((x + 5) * scale, (y + 55) * scale);
            Point[] points = { point1, point2, point3, point6, point5, point4 };
            Shape shape = new Shape(points);
            return shape;
        }

        private Shape createHorSeg(int x, int y)
        {
            Point point1 = new Point((x + 5) * scale, (y - 5) * scale);
            Point point2 = new Point(x * scale, y * scale);
            Point point3 = new Point((x + 5) * scale, (y + 5) * scale);
            Point point4 = new Point((x + 55) * scale, (y - 5) * scale);
            Point point5 = new Point((x + 60) * scale, y * scale);
            Point point6 = new Point((x + 55) * scale, (y + 5) * scale);
            Point[] points = { point1, point2, point3, point6, point5, point4 };
            Shape shape = new Shape(points);
            return shape;
        }
        private void _7segment_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                DrawSeg(segs_on[i] ? colorOn : colorOff, segments[i], e.Graphics);
            }
        }

        void DrawSeg(Color Col, Shape shape, Graphics g)
        {
            Brush brush = new SolidBrush(Col);
            g.FillPolygon(brush, shape.Points);
        }

        private bool IsPointInPolygon(Point testPoint, Shape shape)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(shape.Points);
                return path.IsVisible(testPoint);
            }
        }
        private void _7segment_MouseUp(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                if (IsPointInPolygon(e.Location, segments[i]))
                {
                    segs_on[i] = !segs_on[i];
                    this.Invalidate();
                    on_segs_changed();
                }
            }
        }
    }
}
