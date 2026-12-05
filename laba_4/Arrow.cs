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
        private List<Shape> _targets = new();

        public Shape Target => _targets[0];

        public Shape EffectiveTarget => _targets[^1];

        public void AddTargetGroup(Group group)
        {
            _targets.Add(group);
        }
        public void RemoveLast()
        {
            if (_targets.Count > 1)
                _targets.RemoveAt(_targets.Count - 1);
        }
        public Arrow(Shape source, Shape target)
        {
            Source = source;
            source.Moved += MoveTarget;
            _targets.Add(target);
        }
        private void MoveTarget(int dx, int dy, HashSet<Shape> movedShapes)
        {
            _targets[^1].Move(dx, dy, movedShapes);
        }
        public void Draw(Graphics g)
        {
            using (Pen arrowPen = new Pen(Color.Black, 2))
            {
                using AdjustableArrowCap bigArrow = new AdjustableArrowCap(5, 5, true);
                arrowPen.CustomEndCap = bigArrow;

                PointF sourceCenter = new PointF(Source.Bounds.Left + Source.Bounds.Width / 2, Source.Bounds.Top + Source.Bounds.Height / 2);
                PointF targetCenter = new PointF(_targets[0].Bounds.Left + _targets[0].Bounds.Width / 2, _targets[0].Bounds.Top + _targets[0].Bounds.Height / 2);
                g.DrawLine(arrowPen, sourceCenter, targetCenter);
            }
        }
        public string Serialize(Dictionary<Shape, int> shapeIds)
        {
            string targetIds = string.Join(" ", _targets.Select(target => shapeIds[target]));
            return $"ARROW {shapeIds[Source]} {_targets.Count} {targetIds}" + "\r\n";
        }
        public void Dispose()
        {
            Source.Moved -= MoveTarget;
        }
    }
}
