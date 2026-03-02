using System.Collections.Generic;
using System.Drawing;

namespace GraphicEditorCommand
{
    public class MoveCommand : IUndoable
    {
        private Shape shape;
        private Point oldPos;
        private Point newPos;

        private Dictionary<Shape, Point> childOldPositions = new Dictionary<Shape, Point>();

        public MoveCommand(Shape shape, Point newPos)
        {
            this.shape = shape;
            this.oldPos = shape.Bounds.Location;
            this.newPos = newPos;

            // Если группа — сохраняем позиции детей
            if (shape.IsGroup)
            {
                foreach (var child in shape.Children)
                {
                    childOldPositions[child] = child.Bounds.Location;
                }
            }
        }

        public void Execute()
        {
            if (shape.IsGroup)
            {
                int dx = newPos.X - oldPos.X;
                int dy = newPos.Y - oldPos.Y;

                foreach (var child in shape.Children)
                {
                    child.Bounds = new Rectangle(
                        child.Bounds.X + dx,
                        child.Bounds.Y + dy,
                        child.Bounds.Width,
                        child.Bounds.Height);
                }

                shape.Bounds = new Rectangle(newPos, shape.Bounds.Size);
            }
            else
            {
                shape.Bounds = new Rectangle(newPos, shape.Bounds.Size);
            }
        }

        public void UnExecute()
        {
            if (shape.IsGroup)
            {
                foreach (var kv in childOldPositions)
                {
                    kv.Key.Bounds = new Rectangle(
                        kv.Value,
                        kv.Key.Bounds.Size);
                }

                shape.Bounds = new Rectangle(oldPos, shape.Bounds.Size);
            }
            else
            {
                shape.Bounds = new Rectangle(oldPos, shape.Bounds.Size);
            }
        }
    }
}