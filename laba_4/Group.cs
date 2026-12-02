using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace laba_3._1
{
    public class Group : Shape
    {
        public Group()
        {
            _shapes = new();
        }
        public override Color ShapeColor
        {
            get { return base.ShapeColor; }
            set
            {
                foreach (var shape in _shapes)
                {
                    shape.ShapeColor = value;
                }
                base.ShapeColor = value;

            }
        }
        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }
        public void RemoveShape(Shape shape)
        {
            _shapes.Remove(shape);
        }
        public override RectangleF Bounds
        {
            get
            {
                if (_shapes.Count == 0)
                    return RectangleF.Empty;
                float minX = float.MaxValue;
                float minY = float.MaxValue;
                float maxX = float.MinValue;
                float maxY = float.MinValue;
                foreach (var shape in _shapes)
                {
                    var bounds = shape.Bounds;
                    minX = Math.Min(minX, bounds.Left);
                    minY = Math.Min(minY, bounds.Top);
                    maxX = Math.Max(maxX, bounds.Right);
                    maxY = Math.Max(maxY, bounds.Bottom);
                }
                return new RectangleF(minX, minY, maxX - minX, maxY - minY);
            }
        }
        public override void Move(int dx, int dy)
        {
            foreach (var shape in _shapes)
            {
                shape.Move(dx, dy);
            }
        }
        public override void Resize(int delta)
        {
            foreach (var shape in _shapes)
            {
                shape.Resize(delta);
            }
        }
        public override bool IsInside(int x, int y)
        {
            foreach (var shape in _shapes)
            {
                if (shape.IsInside(x, y))
                {
                    return true;
                }
            }
            return false;
        }
        public override void Draw(Graphics graphics)
        {
            foreach (var shape in _shapes)
            {
                shape.Draw(graphics);
            }
            if (this.IsSelect)
            {
                RectangleF bounds = this.Bounds;
                using (var pen = new Pen(Color.Black, 1))
                {
                    pen.DashStyle = DashStyle.Dash;
                    graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                }
            }
        }
        public override void ChangeSelect(bool isSelect)
        {
            base.ChangeSelect(isSelect);
            foreach (var shape in _shapes)
            {
                shape.ChangeSelect(isSelect);
            }
        }
        public override void ChangeSelect()
        {
            base.ChangeSelect();
            foreach (var shape in _shapes)
            {
                shape.ChangeSelect();
            }
        }
        public override object Clone()
        {
            Group cloneGroup = new();
            foreach (var shape in _shapes)
            {
                cloneGroup.AddShape((Shape)shape.Clone());
            }
            cloneGroup.ShapeColor = this.ShapeColor;
            cloneGroup.IsSelect = this.IsSelect;    
            return cloneGroup;
        }
        public List<Shape> Shapes
        {
            get { return _shapes; }
        }

        public override string Serialize()
        {
            string serializedGroup = $"GROUP {_shapes.Count}" + "\r\n";
            foreach (var shape in _shapes)
            {
                serializedGroup += shape.Serialize();
            }
            return serializedGroup;
        }
        public override void WriteToTreeView(TreeNode parent)
        {
            TreeNode groupNode = new("GROUP");
            parent.Nodes.Add(groupNode);
            groupNode.Tag = this;
            foreach (var shape in _shapes)
            {
                shape.WriteToTreeView(groupNode);
            }
        }
        public override bool HaveI(Shape shape)
        {
            if (this == shape)
            {
                return true;
            }
            foreach (var s in _shapes)
            {
                if (s.HaveI(shape))
                {
                    return true;
                }
            }
            return false;
        }
        public override void ChangeColorTreeView(TreeNode node)
        {
            if (node.Tag == this)
            {
                node.BackColor = IsSelect ? Color.LightBlue : Color.White;
            }
            foreach (var shape in _shapes)
            {
                foreach (TreeNode childNode in node.Nodes)
                {
                    shape.ChangeColorTreeView(childNode);
                }
            }
        }

        private List<Shape> _shapes;
    }
}
