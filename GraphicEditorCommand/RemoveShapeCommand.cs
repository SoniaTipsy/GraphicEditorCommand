using System.Collections.Generic;

namespace GraphicEditorCommand
{
    public class RemoveShapeCommand : IUndoable
    {
        private GraphicEditor editor;
        private List<Shape> removed;

        public RemoveShapeCommand(GraphicEditor editor, List<Shape> shapes)
        {
            this.editor = editor;
            removed = new List<Shape>(shapes);
        }

        public void Execute()
        {
            foreach (var s in removed)
                editor.Shapes.Remove(s);

            editor.SelectedShape = null;
        }

        public void UnExecute()
        {
            foreach (var s in removed)
                editor.Shapes.Add(s);
        }
    }
}