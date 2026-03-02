using System.Drawing;

namespace GraphicEditorCommand
{
    public class ChangeColorCommand : IUndoable
    {
        private Shape shape;
        private Color oldColor;
        private Color newColor;

        public ChangeColorCommand(Shape shape, Color newColor)
        {
            this.shape = shape;
            this.newColor = newColor;
            oldColor = shape.Color;
        }

        public void Execute()
        {
            if (shape.IsGroup)
            {
                foreach (var child in shape.Children)
                    child.Color = newColor;
            }
            else
            {
                shape.Color = newColor;
            }
        }

        public void UnExecute()
        {
            if (shape.IsGroup)
            {
                foreach (var child in shape.Children)
                    child.Color = oldColor;
            }
            else
            {
                shape.Color = oldColor;
            }
        }
    }
}