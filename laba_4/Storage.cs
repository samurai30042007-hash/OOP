using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;

namespace laba_3._1
{
    public class Storage
    {
        public event Action? IsSelectChange;
        public event Action? IsUpdateStorage;
        public IReadOnlyList<Shape> Shapes => _shapes.AsReadOnly();
        Rigestry _rigestry;
        public Storage(Rigestry rigestry)
        {
            _rigestry = rigestry;
            _shapes = new();
            _arrows = new();
        }
        public Storage(List<Shape> circles, Rigestry rigestry, List<Arrow> arrows)
        {
            _shapes = new(circles);
            _rigestry = rigestry;
            _arrows = new(arrows);

        }
        
        public void AddShape(string[] choosenShapeOptions, RectangleF workArea)
        {
            Shape? shape = _rigestry.CreateShape(choosenShapeOptions);
            
            if(shape is not null && workArea.Contains(shape!.Bounds))
                _shapes.Add(shape);
            IsUpdateStorage?.Invoke();
        }
        public bool SelectShape(int x, int y, bool isPressCtrl)
        {
            bool isShapeFound = false;
            if (!isPressCtrl)
            {
                foreach (var shape in _shapes)
                {
                    shape.ChangeSelect(false);
                    _orderSelectedShapes.Remove(shape);
                }
            }
            for (int i = _shapes.Count - 1; i >= 0; i--)
            {
                var shape = _shapes[i];

                if (shape.IsInside(x, y))
                {
                    isShapeFound = true;
                    shape.ChangeSelect();
                    if (shape.IsSelect)
                    {
                        _orderSelectedShapes.Add(shape);
                    }
                    else
                    {
                        _orderSelectedShapes.Remove(shape);
                    }
                    break;
                }
                
            }
            IsSelectChange?.Invoke();

            return isShapeFound;
        }
        public void RemoveSelectedShapes()
        {
            _shapes.RemoveAll(shape => shape.IsSelect);
            IsUpdateStorage?.Invoke();
        }
        public void DrawAll(Graphics graphics)
        {
            foreach (var shape in _shapes)
            {
                shape.Draw(graphics);
            }
            foreach (var arrow in _arrows)
            {
                arrow.Draw(graphics);
            }   
        }
        public void MoveSelectedShapes(int dx, int dy, RectangleF workArea)
        {
            bool canMove = true;
            foreach (var shape in _shapes)
            {
                if (shape.IsSelect && (shape.CanMove(dx, dy, workArea) == false))
                {
                    canMove = false;
                    break;
                }
                
            }
            if (canMove)
            {


                foreach (var shape in _shapes)
                {
                    if (shape.IsSelect)
                    {
                        shape.Move(dx, dy);
                    }
                }
            }
        }
        public void ResizeSelectedShapes(int delta, RectangleF workArea)
        {
            bool canResize = true;
            foreach (var shape in _shapes)
            {
                if (shape.IsSelect && (shape.CanResize(delta, workArea) == false))
                {
                    canResize = false;
                    break;
                }
            }
            if (canResize)
            {
                foreach (var shape in _shapes)
                {
                    if (shape.IsSelect)
                    {
                        shape.Resize(delta);
                    }
                }
            }
        }
        public void ChangeSelectedColor(Color color)
        {
            foreach (var shape in _shapes)
            {
                if (shape.IsSelect)
                {
                    shape.ShapeColor = color;
                }
            }
        }

        public void MakeGroup()
        {
            List<Shape> selectedShapes = _shapes.FindAll(shape => shape.IsSelect);
            if (selectedShapes.Count > 1)
            {
                Group group = new();
                foreach (var shape in selectedShapes)
                {
                    group.AddShape(shape);
                }
                group.ChangeSelect(true);
                _shapes.RemoveAll(shape => shape.IsSelect);
                _shapes.Add(group);
                IsUpdateStorage?.Invoke();
            }
        }

        public void UnGroupe()
        {
            List<Group> groups = _shapes.OfType<Group>().Where(g => g.IsSelect).ToList();
            foreach (var group in groups)
            {
                group.ChangeSelect(false);
                foreach (var shape in group.Shapes)
                {
                    _shapes.Add(shape);
                }
            }

            _shapes.RemoveAll(shape => groups.Contains(shape));
            IsUpdateStorage?.Invoke();
        }
        public string Serialize()
        {
            string serializedData = _shapes.Count.ToString() + "\r\n";

            foreach (var shape in _shapes)
            {
                serializedData += shape.Serialize();
            }

            return serializedData;
        }

        public bool SelectShape(Shape shape, bool isPressCtrl)
        {
            Shape isShapeFound = MyContain(shape) ?? throw new InvalidOperationException("Shape not found in storage.");
            return SelectShape((int)(isShapeFound.Bounds.Left + isShapeFound.Bounds.Width / 2), (int)(isShapeFound.Bounds.Top + isShapeFound.Bounds.Height / 2), isPressCtrl);
        }
        private Shape? MyContain(Shape shape)
        {
            foreach (var s in _shapes)
            {
                if (s.HaveI(shape))
                {
                    return s;
                }
            }
            return null;   
        }
        public void CreateArrow()
        {
            if (_orderSelectedShapes.Count == 2)
            {
                Arrow arrow = new Arrow(_orderSelectedShapes[0], _orderSelectedShapes[1]);
                _arrows.Add(arrow);
            }
        }
        private List<Shape> _orderSelectedShapes = new();
        private List<Arrow> _arrows;
        private List<Shape> _shapes;    
    }
}
