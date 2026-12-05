namespace laba_3._1
{
    public partial class Form1 : Form
    {
        private Storage _storage;
        private const int MoveStep = 10;
        private const int ResizeStep = 10;
        RectangleF workArea;


        private string[] _choosenShape = ["CIRCLE", "25", "0", "0"];
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;

            workArea = new RectangleF(
               treeView1.Width,
               menuStrip1.Bottom,
               ClientSize.Width - treeView1.Right,
               ClientSize.Height - menuStrip1.Bottom
           );

            Rigestry _rigestry1 = new(new Dictionary<string, IFabric>{
            { "CIRCLE", new FabricCircle() },
            { "RECTANGLE", new FabricRectangle() },
            { "TRIANGLE", new FabricTriangle() }
            });
            _storage = new Storage(_rigestry1);
            _storage.IsSelectChange += ChangeSelectedStatus;
            _storage.IsUpdateStorage += UpdateTreeView;
            UpdateTreeView();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                bool isCircleFound = _storage.SelectShape(e.X, e.Y, Control.ModifierKeys == Keys.Control);
                if (!isCircleFound)
                {
                    _choosenShape[^2] = e.X.ToString();
                    _choosenShape[^1] = e.Y.ToString();
                    _storage.AddShape(_choosenShape, workArea);
                    Invalidate();


                }
            }


        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A:
                    _storage.MoveSelectedShapes(-MoveStep, 0, workArea);
                    break;
                case Keys.D:
                    _storage.MoveSelectedShapes(MoveStep, 0, workArea);
                    break;
                case Keys.W:
                    _storage.MoveSelectedShapes(0, -MoveStep, workArea);
                    break;
                case Keys.S:
                    _storage.MoveSelectedShapes(0, MoveStep, workArea);
                    break;
                case Keys.Delete:
                    _storage.RemoveSelectedShapes();
                    break;
                case Keys.Q:
                    try
                    {
                        _storage.ResizeSelectedShapes(-ResizeStep, workArea);
                    }
                    catch
                    {
                        MessageBox.Show("НЕльзя уменьшить число отрицательное");
                    }
                    break;
                case Keys.E:
                    try
                    {
                        _storage.ResizeSelectedShapes(ResizeStep, workArea);
                    }
                    catch
                    {
                        MessageBox.Show("НЕльзя уменьшить число отрицательное");
                    }
                    break;
                case Keys.NumPad1:
                    _choosenShape = ["CIRCLE", "25", "0", "0"];
                    break;
                case Keys.NumPad2:
                    _choosenShape = ["RECTANGLE", "25", "50", "0", "0"];
                    break;
                case Keys.NumPad3:
                    _choosenShape = ["TRIANGLE", "30", "0", "0"];
                    break;
                case Keys.C:
                    {
                        ColorDialog dialog = new();

                        if (dialog.ShowDialog() == DialogResult.OK)
                        {
                            _storage.ChangeSelectedColor(dialog.Color);
                            Invalidate();
                        }
                        break;
                    }
                case Keys.G:
                    {
                        _storage.MakeGroup();
                        Invalidate();
                        break;
                    }
                case Keys.U:
                    {
                        _storage.UnGroupe();
                        Invalidate();
                        break;
                    }
                case Keys.F:
                    {
                        _storage.CreateArrow();
                        Invalidate();
                        break;
                    }
                case Keys.R:
                    {
                        _storage.DeleteArrow();
                        Invalidate();
                        break;
                    }


            }
            Invalidate();

        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            _storage.DrawAll(e.Graphics);
        }

        private void кРУГToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _choosenShape = ["CIRCLE", "25", "0", "0"];
        }

        private void пРЯМОУГОЛЬНИКToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _choosenShape = ["RECTANGLE", "25", "50", "0", "0"];
        }

        private void тРЕУГОЛЬНИКToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _choosenShape = ["TRIANGLE", "30", "0", "0"];
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            workArea = new RectangleF(
               treeView1.Width,
               menuStrip1.Bottom,
               ClientSize.Width - treeView1.Right,
               ClientSize.Height - menuStrip1.Bottom
           );
        }

        private string? LoadShapesFromFile()
        {
            using OpenFileDialog dialog = new();

            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                return File.ReadAllText(dialog.FileName);
            }
            return null;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
        private void UpdateTreeView()
        {
            treeView1.Nodes.Clear();
            TreeNode rootNode = new TreeNode("Shapes");
            treeView1.Nodes.Add(rootNode);
            foreach (var shape in _storage.Shapes)
            {

                shape.WriteToTreeView(treeView1.Nodes[0]);
            }
            ChangeSelectedStatus();
        }
        private void ChangeSelectedStatus()
        {
            foreach (TreeNode node in treeView1.Nodes[0].Nodes)
            {
                if (node.Tag is Shape)
                {
                    UpdateNodeSelection(node);
                }
            }
            Invalidate();
        }
        private void UpdateNodeSelection(TreeNode node)
        {
            if (node.Tag is Shape shape)
            {
                node.BackColor = shape.IsSelect
                    ? Color.LightBlue
                    : treeView1.BackColor;
            }

            foreach (TreeNode child in node.Nodes)
            {
                UpdateNodeSelection(child);
            }
        }
        private void CToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new();

            dialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dialog.FileName, Deserelisator.Serialize(_storage.Shapes, _storage.Arrows));
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node?.Tag is Shape selectedShape)
            {
                _storage.SelectShape(selectedShape, Control.ModifierKeys == Keys.Control);
                Invalidate();
            }
        }

        private void загрузитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                string? shapesData = LoadShapesFromFile();
                if (shapesData == null)
                    return;

                Rigestry registry = new(new Dictionary<string, IFabric>
                {
                    { "CIRCLE", new FabricCircle() },
                    { "RECTANGLE", new FabricRectangle() },
                    { "TRIANGLE", new FabricTriangle() }
                });

                Deserelisator deserializer = new(shapesData, registry);
                var (shapes, arrows) = deserializer.Deserialize();
                Storage newStorage = new(shapes, registry, arrows);

                _storage.IsSelectChange -= ChangeSelectedStatus;
                _storage.IsUpdateStorage -= UpdateTreeView;
                foreach (var arrow in _storage.Arrows)
                    arrow.Dispose();

                _storage = newStorage;
                _storage.IsSelectChange += ChangeSelectedStatus;
                _storage.IsUpdateStorage += UpdateTreeView;
                UpdateTreeView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить файл: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
