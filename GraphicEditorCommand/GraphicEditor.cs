using System.Collections.Generic;

namespace GraphicEditorCommand
{
    public class GraphicEditor
    {
        public List<Shape> Shapes = new List<Shape>();
        public Shape SelectedShape;

        private Stack<IUndoable> undoStack = new Stack<IUndoable>();
        private Stack<IUndoable> redoStack = new Stack<IUndoable>();

        public void ExecuteCommand(IUndoable command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();
        }

        public void Undo()
        {
            if (undoStack.Count > 0)
            {
                var cmd = undoStack.Pop();
                cmd.UnExecute();
                redoStack.Push(cmd);
            }
        }

        public void Redo()
        {
            if (redoStack.Count > 0)
            {
                var cmd = redoStack.Pop();
                cmd.Execute();
                undoStack.Push(cmd);
            }
        }
    }

    public interface IUndoable
    {
        void Execute();
        void UnExecute();
    }
}