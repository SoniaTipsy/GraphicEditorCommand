using System.Drawing;

namespace GraphicEditorCommand
{
    public class AddShapeCommand : IUndoable
    {
        private GraphicEditor editor;
        private Shape shape;
        private ShapeType type;

        public AddShapeCommand(GraphicEditor editor, ShapeType type)
        {
            this.editor = editor;
            this.type = type;
        }

        public void Execute()
        {
            shape = new Shape(
                new Rectangle(100, 100, 120, 80),
                Color.SteelBlue,
                type);

            editor.Shapes.Add(shape);
        }

        public void UnExecute()
        {
            editor.Shapes.Remove(shape);
        }
    }
}