namespace GraphicEditorCommand
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.rect = new System.Windows.Forms.ToolStripMenuItem();
            this.canvasPanel = new System.Windows.Forms.Panel();
            this.ellipse = new System.Windows.Forms.ToolStripMenuItem();
            this.scale = new System.Windows.Forms.ToolStripMenuItem();
            this.scaleMinus = new System.Windows.Forms.ToolStripMenuItem();
            this.color = new System.Windows.Forms.ToolStripMenuItem();
            this.group = new System.Windows.Forms.ToolStripMenuItem();
            this.ungroup = new System.Windows.Forms.ToolStripMenuItem();
            this.remove = new System.Windows.Forms.ToolStripMenuItem();
            this.undo = new System.Windows.Forms.ToolStripMenuItem();
            this.redo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rect,
            this.ellipse,
            this.scale,
            this.scaleMinus,
            this.color,
            this.group,
            this.ungroup,
            this.remove,
            this.undo,
            this.redo});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // rect
            // 
            this.rect.Name = "rect";
            this.rect.Size = new System.Drawing.Size(116, 24);
            this.rect.Text = "Прямокутник";
            this.rect.Click += new System.EventHandler(this.rect_Click);
            // 
            // canvasPanel
            // 
            this.canvasPanel.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.Location = new System.Drawing.Point(0, 28);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Size = new System.Drawing.Size(800, 422);
            this.canvasPanel.TabIndex = 1;
            this.canvasPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.canvasPanel_Paint);
            this.canvasPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseDown);
            this.canvasPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseMove);
            this.canvasPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseUp);
            // 
            // ellipse
            // 
            this.ellipse.Name = "ellipse";
            this.ellipse.Size = new System.Drawing.Size(59, 24);
            this.ellipse.Text = "Еліпс";
            this.ellipse.Click += new System.EventHandler(this.ellipse_Click);
            // 
            // scale
            // 
            this.scale.Name = "scale";
            this.scale.Size = new System.Drawing.Size(33, 24);
            this.scale.Text = "+";
            this.scale.Click += new System.EventHandler(this.scale_Click);
            // 
            // scaleMinus
            // 
            this.scaleMinus.Name = "scaleMinus";
            this.scaleMinus.Size = new System.Drawing.Size(29, 24);
            this.scaleMinus.Text = "-";
            this.scaleMinus.Click += new System.EventHandler(this.scaleMinus_Click);
            // 
            // color
            // 
            this.color.Name = "color";
            this.color.Size = new System.Drawing.Size(62, 24);
            this.color.Text = "Колір";
            this.color.Click += new System.EventHandler(this.color_Click);
            // 
            // group
            // 
            this.group.Name = "group";
            this.group.Size = new System.Drawing.Size(93, 24);
            this.group.Text = "Групувати";
            this.group.Click += new System.EventHandler(this.group_Click);
            // 
            // ungroup
            // 
            this.ungroup.Name = "ungroup";
            this.ungroup.Size = new System.Drawing.Size(116, 24);
            this.ungroup.Text = "Розгрупувати";
            this.ungroup.Click += new System.EventHandler(this.ungroup_Click);
            // 
            // remove
            // 
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(89, 24);
            this.remove.Text = "Видалити";
            this.remove.Click += new System.EventHandler(this.remove_Click);
            // 
            // undo
            // 
            this.undo.Name = "undo";
            this.undo.Size = new System.Drawing.Size(57, 24);
            this.undo.Text = "undo";
            this.undo.Click += new System.EventHandler(this.undo_Click);
            // 
            // redo
            // 
            this.redo.Name = "redo";
            this.redo.Size = new System.Drawing.Size(54, 24);
            this.redo.Text = "redo";
            this.redo.Click += new System.EventHandler(this.redo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.canvasPanel);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Graphic Editor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel canvasPanel;
        private System.Windows.Forms.ToolStripMenuItem rect;
        private System.Windows.Forms.ToolStripMenuItem ellipse;
        private System.Windows.Forms.ToolStripMenuItem scale;
        private System.Windows.Forms.ToolStripMenuItem scaleMinus;
        private System.Windows.Forms.ToolStripMenuItem color;
        private System.Windows.Forms.ToolStripMenuItem group;
        private System.Windows.Forms.ToolStripMenuItem ungroup;
        private System.Windows.Forms.ToolStripMenuItem remove;
        private System.Windows.Forms.ToolStripMenuItem undo;
        private System.Windows.Forms.ToolStripMenuItem redo;
    }
}

