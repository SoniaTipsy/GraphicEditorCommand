using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GraphicEditorCommand
{
    public partial class Form1 : Form
    {
        private GraphicEditor editor = new GraphicEditor();
        private List<Shape> multiSelect = new List<Shape>();

        private bool dragging = false;
        private Point dragOffset;
        private Point startPosition;

        public Form1()
        {
            InitializeComponent();
            InitMenu();

        }
        private void InitMenu()
        {
            MenuStrip menu = new MenuStrip();
            this.Controls.Add(menu);


            undo.Click += (s, e) => { editor.Undo(); canvasPanel.Invalidate(); };
            redo.Click += (s, e) => { editor.Redo(); canvasPanel.Invalidate(); };

        
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            foreach (var shape in editor.Shapes)
                shape.Draw(e.Graphics, shape == editor.SelectedShape);
        }

        private void canvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            bool found = false;

            foreach (var shape in editor.Shapes)
            {
                if (shape.Contains(e.Location))
                {
                    found = true;

                    editor.SelectedShape = shape;

                    if (ModifierKeys == Keys.Control)
                    {
                        if (!multiSelect.Contains(shape))
                            multiSelect.Add(shape);
                    }
                    else
                    {
                        multiSelect.Clear();
                        editor.SelectedShape = shape;
                    }

                    dragOffset = new Point(
                        e.X - shape.Bounds.X,
                        e.Y - shape.Bounds.Y);

                    startPosition = shape.Bounds.Location;

                    dragging = true;

                    break;
                }
            }

            if (!found && ModifierKeys != Keys.Control)
            {
                multiSelect.Clear();
                editor.SelectedShape = null;
            }
        }

        private void canvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging || editor.SelectedShape == null)
                return;

            var shape = editor.SelectedShape;

            int dx = e.X - dragOffset.X - shape.Bounds.X;
            int dy = e.Y - dragOffset.Y - shape.Bounds.Y;

            if (shape.IsGroup)
            {
                foreach (var child in shape.Children)
                {
                    child.Bounds = new Rectangle(
                        child.Bounds.X + dx,
                        child.Bounds.Y + dy,
                        child.Bounds.Width,
                        child.Bounds.Height);
                }
            }

            shape.Bounds = new Rectangle(
                e.X - dragOffset.X,
                e.Y - dragOffset.Y,
                shape.Bounds.Width,
                shape.Bounds.Height);

            canvasPanel.Invalidate();
        }

        private void canvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;

            if (editor.SelectedShape == null)
                return;

            var endPosition = editor.SelectedShape.Bounds.Location;

            if (startPosition != endPosition)
            {
                editor.ExecuteCommand(
                    new MoveCommand(editor.SelectedShape, endPosition));
            }
        }

        private void rect_Click(object sender, EventArgs e)
        {
            editor.ExecuteCommand(new AddShapeCommand(editor, ShapeType.Rectangle));
            canvasPanel.Invalidate();
        }

        private void ellipse_Click(object sender, EventArgs e)
        {
            editor.ExecuteCommand(new AddShapeCommand(editor, ShapeType.Ellipse));
            canvasPanel.Invalidate();
        }

        private void scale_Click(object sender, EventArgs e)
        {
            if (editor.SelectedShape != null)
            {
                editor.ExecuteCommand(new ScaleCommand(editor.SelectedShape, 1.2f));
                canvasPanel.Invalidate();
            }
        }

        private void color_Click(object sender, EventArgs e)
        {
            if (editor.SelectedShape != null)
            {
                ColorDialog dlg = new ColorDialog();
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    editor.ExecuteCommand(
                        new ChangeColorCommand(editor.SelectedShape, dlg.Color));
                    canvasPanel.Invalidate();
                }
            }
        }

        private void group_Click(object sender, EventArgs e)
        {
            if (multiSelect.Count > 1)
            {
                editor.ExecuteCommand(
                    new GroupCommand(editor, multiSelect));

                multiSelect.Clear();
                canvasPanel.Invalidate();
            }
        }

        private void ungroup_Click(object sender, EventArgs e)
        {
            if (editor.SelectedShape != null && editor.SelectedShape.IsGroup)
            {
                editor.ExecuteCommand(
                    new UngroupCommand(editor, editor.SelectedShape));

                canvasPanel.Invalidate();
            }
        }

        private void remove_Click(object sender, EventArgs e)
        {
            List<Shape> toRemove = new List<Shape>();

            if (multiSelect.Count > 0)
                toRemove.AddRange(multiSelect);
            else if (editor.SelectedShape != null)
                toRemove.Add(editor.SelectedShape);

            if (toRemove.Count > 0)
            {
                editor.ExecuteCommand(
                    new RemoveShapeCommand(editor, toRemove));

                multiSelect.Clear();
                canvasPanel.Invalidate();
            }
        }

        private void scaleMinus_Click(object sender, EventArgs e)
        {
            if (editor.SelectedShape != null)
            {
                editor.ExecuteCommand(
                    new ScaleCommand(editor.SelectedShape, 0.8f));
                canvasPanel.Invalidate();
            }
        }

        private void undo_Click(object sender, EventArgs e)
        {

        }

        private void redo_Click(object sender, EventArgs e)
        {

        }
    }
}
