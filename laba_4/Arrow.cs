using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Net;
using System.Text;

namespace laba_3._1
{
    public class Arrow : IDisposable
    {
        public Shape Source {  get; private set; }
        public Shape Target {  get; private set; }
        public Arrow(Shape source, Shape target)
        {
            Source = source;
            source.Moved += MoveTarget;
            Target = target;
        }
        private void MoveTarget(int dx, int dy, HashSet<Shape> movedShapes)
        {
            Target.Move(dx, dy, movedShapes);
        }
        public void Draw(Graphics g)
        {
            using (Pen arrowPen = new Pen(Color.Black, 2))
            {
                using AdjustableArrowCap bigArrow = new AdjustableArrowCap(5, 5, true);
                arrowPen.CustomEndCap = bigArrow;

                PointF sourceCenter = new PointF(Source.Bounds.Left + Source.Bounds.Width / 2, Source.Bounds.Top + Source.Bounds.Height / 2);
                PointF targetCenter = new PointF(Target.Bounds.Left + Target.Bounds.Width / 2, Target.Bounds.Top + Target.Bounds.Height / 2);
                g.DrawLine(arrowPen, sourceCenter, targetCenter);
            }
        }
        public void Dispose()
        {
            Source.Moved -= MoveTarget;
        }
    }
}
