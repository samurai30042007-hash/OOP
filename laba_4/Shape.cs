using System;
using System.Collections.Generic;
using System.Text;

namespace laba_3._1
{
    public abstract class Shape
    {
        public bool IsSelect { get; protected set; }
        public abstract RectangleF Bounds { get; }
        protected int PosX;
        public virtual Color ShapeColor { get; set; } = Color.Black;
        protected int PosY;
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
        virtual public void Move (int dx, int dy)
        {
            PosX += dx;
            PosY += dy;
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
        public abstract string Serialize();
        public abstract void WriteToTreeView(TreeNode parent);
        public virtual bool HaveI(Shape shape)
        {
            return this == shape;
        }
        virtual public void ChangeColorTreeView(TreeNode node)
        {
            if (node.Tag == this)
            {
                node.BackColor = IsSelect ? Color.LightBlue : Color.White;
            }
        }
    }
}
