using System.Collections.Generic;
using System.Drawing;

namespace GraphicEditorCommand
{
    public enum ShapeType
    {
        Rectangle,
        Ellipse
    }

    public class Shape
    {
        public Rectangle Bounds;
        public Color Color;
        public ShapeType Type;

        public bool IsGroup = false;
        public List<Shape> Children = new List<Shape>();

        public Shape(Rectangle rect, Color color, ShapeType type)
        {
            Bounds = rect;
            Color = color;
            Type = type;
        }

        public void Draw(Graphics g, bool selected)
        {
            using (SolidBrush brush = new SolidBrush(Color))
            {
                if (!IsGroup)
                {
                    if (Type == ShapeType.Rectangle)
                        g.FillRectangle(brush, Bounds);
                    else
                        g.FillEllipse(brush, Bounds);
                }
            }

            if (IsGroup)
            {
                foreach (var child in Children)
                    child.Draw(g, false);
            }

            if (selected)
            {
                using (Pen pen = new Pen(Color.Black, 2))
                    g.DrawRectangle(pen, Bounds);
            }
        }

        public bool Contains(Point p)
        {
            if (IsGroup)
            {
                foreach (var child in Children)
                    if (child.Contains(p)) return true;
            }

            return Bounds.Contains(p);
        }

        public void Scale(float factor)
        {
            Bounds = new Rectangle(
                Bounds.X,
                Bounds.Y,
                (int)(Bounds.Width * factor),
                (int)(Bounds.Height * factor));
        }
    }
}