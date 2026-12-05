namespace laba_3._1
{
    public abstract class Shape
    {
        public bool IsSelect { get; protected set; }
        public abstract RectangleF Bounds { get; }
        protected int PosX;
        public virtual Color ShapeColor { get; set; } = Color.Black;
        protected int PosY;
        public event Action<int, int, HashSet<Shape>>? Moved;
        virtual public void ChangeSelect(bool isSelect)
        {
            IsSelect = isSelect;
        }
        virtual public void ChangeSelect()
        {
            IsSelect = !IsSelect;
        }
        abstract public bool IsInside(int x, int y);
        abstract public void Draw(Graphics graphics);
        virtual public void Move(int dx, int dy, HashSet<Shape> movedShapes)
        {
            if (!movedShapes.Add(this))
                return;

            PosX += dx;
            PosY += dy;
            Moved?.Invoke(dx, dy, movedShapes);
        }
        public bool CanMove(int dx, int dy, RectangleF workArea)
        {
            RectangleF futureBounds = this.Bounds;
            futureBounds.Offset(dx, dy);
            return workArea.Contains(futureBounds);
        }
        public abstract void Resize(int delta);
        public bool CanResize(int delta, RectangleF workArea)
        {
            try
            {
                var clone = (Shape)this.Clone();
                clone.Resize(delta);
                RectangleF futureBounds = clone.Bounds;
                return workArea.Contains(futureBounds);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public virtual object Clone()
        {
            return this.MemberwiseClone();
        }
        public abstract string Serialize(Dictionary<Shape, int> shapeIds);
        public abstract void WriteToTreeView(TreeNode parent);
        public virtual bool HaveI(Shape shape)
        {
            return this == shape;
        }
        protected void OnMoved(int dx, int dy, HashSet<Shape> movedShapes   )
        {
            Moved?.Invoke(dx, dy, movedShapes);
        }
    }
}
