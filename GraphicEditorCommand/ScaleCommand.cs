namespace GraphicEditorCommand
{
    public class ScaleCommand : IUndoable
    {
        private Shape shape;
        private float factor;

        public ScaleCommand(Shape shape, float factor)
        {
            this.shape = shape;
            this.factor = factor;
        }

        public void Execute()
        {
            shape.Scale(factor);
        }

        public void UnExecute()
        {
            shape.Scale(1 / factor);
        }
    }
}