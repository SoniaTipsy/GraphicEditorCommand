namespace GraphicEditorCommand
{
    public class UngroupCommand : IUndoable
    {
        private GraphicEditor editor;
        private Shape group;

        public UngroupCommand(GraphicEditor editor, Shape group)
        {
            this.editor = editor;
            this.group = group;
        }

        public void Execute()
        {
            if (!group.IsGroup) return;

            editor.Shapes.Remove(group);
            foreach (var s in group.Children)
                editor.Shapes.Add(s);
        }

        public void UnExecute()
        {
            foreach (var s in group.Children)
                editor.Shapes.Remove(s);

            editor.Shapes.Add(group);
        }
    }
}