namespace laba_3._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            кРУГToolStripMenuItem = new ToolStripMenuItem();
            пРЯМОУГОЛЬНИКToolStripMenuItem = new ToolStripMenuItem();
            тРЕУГОЛЬНИКToolStripMenuItem = new ToolStripMenuItem();
            загрузитьToolStripMenuItem = new ToolStripMenuItem();
            treeView1 = new TreeView();
            загрузитьToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { кРУГToolStripMenuItem, пРЯМОУГОЛЬНИКToolStripMenuItem, тРЕУГОЛЬНИКToolStripMenuItem, загрузитьToolStripMenuItem, загрузитьToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // кРУГToolStripMenuItem
            // 
            кРУГToolStripMenuItem.Name = "кРУГToolStripMenuItem";
            кРУГToolStripMenuItem.Size = new Size(56, 24);
            кРУГToolStripMenuItem.Text = "КРУГ";
            кРУГToolStripMenuItem.Click += кРУГToolStripMenuItem_Click;
            // 
            // пРЯМОУГОЛЬНИКToolStripMenuItem
            // 
            пРЯМОУГОЛЬНИКToolStripMenuItem.Name = "пРЯМОУГОЛЬНИКToolStripMenuItem";
            пРЯМОУГОЛЬНИКToolStripMenuItem.Size = new Size(152, 24);
            пРЯМОУГОЛЬНИКToolStripMenuItem.Text = "ПРЯМОУГОЛЬНИК";
            пРЯМОУГОЛЬНИКToolStripMenuItem.Click += пРЯМОУГОЛЬНИКToolStripMenuItem_Click;
            // 
            // тРЕУГОЛЬНИКToolStripMenuItem
            // 
            тРЕУГОЛЬНИКToolStripMenuItem.Name = "тРЕУГОЛЬНИКToolStripMenuItem";
            тРЕУГОЛЬНИКToolStripMenuItem.Size = new Size(124, 24);
            тРЕУГОЛЬНИКToolStripMenuItem.Text = "ТРЕУГОЛЬНИК";
            тРЕУГОЛЬНИКToolStripMenuItem.Click += тРЕУГОЛЬНИКToolStripMenuItem_Click;
            // 
            // загрузитьToolStripMenuItem
            // 
            загрузитьToolStripMenuItem.Name = "загрузитьToolStripMenuItem";
            загрузитьToolStripMenuItem.Size = new Size(97, 24);
            загрузитьToolStripMenuItem.Text = "Сохранить";
            загрузитьToolStripMenuItem.Click += CToolStripMenuItem_Click;
            // 
            // treeView1
            // 
            treeView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            treeView1.Location = new Point(0, 31);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(136, 420);
            treeView1.TabIndex = 1;
            treeView1.NodeMouseClick += treeView1_NodeMouseClick;
            // 
            // загрузитьToolStripMenuItem1
            // 
            загрузитьToolStripMenuItem1.Name = "загрузитьToolStripMenuItem1";
            загрузитьToolStripMenuItem1.Size = new Size(91, 24);
            загрузитьToolStripMenuItem1.Text = "Загрузить";
            загрузитьToolStripMenuItem1.Click += загрузитьToolStripMenuItem1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(treeView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
            MouseDown += Form1_MouseDown;
            Resize += Form1_Resize;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem кРУГToolStripMenuItem;
        private ToolStripMenuItem пРЯМОУГОЛЬНИКToolStripMenuItem;
        private ToolStripMenuItem тРЕУГОЛЬНИКToolStripMenuItem;
        private TreeView treeView1;
        private ToolStripMenuItem загрузитьToolStripMenuItem;
        private ToolStripMenuItem загрузитьToolStripMenuItem1;
    }
}
