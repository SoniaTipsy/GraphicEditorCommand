using System.Collections.Generic;
using System.Drawing;

namespace GraphicEditorCommand
{
    public class GroupCommand : IUndoable
    {
        private GraphicEditor editor;
        private List<Shape> selected;
        private Shape group;

        public GroupCommand(GraphicEditor editor, List<Shape> selected)
        {
            this.editor = editor;
            this.selected = new List<Shape>(selected);
        }

        public void Execute()
        {
            if (selected.Count < 2) return;

            Rectangle bounds = selected[0].Bounds;
            foreach (var s in selected)
                bounds = Rectangle.Union(bounds, s.Bounds);

            group = new Shape(bounds, Color.Transparent, ShapeType.Rectangle);
            group.IsGroup = true;
            group.Children.AddRange(selected);

            foreach (var s in selected)
                editor.Shapes.Remove(s);

            editor.Shapes.Add(group);
            editor.SelectedShape = group;
        }

        public void UnExecute()
        {
            editor.Shapes.Remove(group);
            foreach (var s in selected)
                editor.Shapes.Add(s);
        }
    }
}