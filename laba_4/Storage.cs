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

            if (shape is not null && workArea.Contains(shape!.Bounds))
                _shapes.Add(shape);
            IsUpdateStorage?.Invoke();
        }
        public bool SelectShape(int x, int y, bool isPressCtrl)
        {
            return SelectShape(_shapes.FindLast(shape => shape.IsInside(x, y)), isPressCtrl);
        }
        public void RemoveSelectedShapes()
        {
            RemoveArrows(arrow => arrow.Source.IsSelect || arrow.Target.IsSelect);
            _shapes.RemoveAll(shape => shape.IsSelect);
            _orderSelectedShapes.Clear();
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
            HashSet<Shape> movedShape = new();
            HashSet<Shape> connectedShape = new();
            foreach (var shape in _shapes)
            
            {
                if (shape.IsSelect)
                {
                    FindConnectedShapes(shape, connectedShape);
                }
            }
            foreach (var shape in connectedShape)
            {
                if (!shape.CanMove(dx, dy, workArea))
                {
                    return;
                }

            }

            foreach (var shape in _shapes)
            {
                if (shape.IsSelect)
                {
                    shape.Move(dx, dy, movedShape);
                }
            }
        }
        private void FindConnectedShapes(Shape shape, HashSet<Shape> connectedShapes)
        {
            if (!connectedShapes.Add(shape))
                return;
            if (shape is Group group)
            {
                foreach (var child in group.Shapes)
                {
                    FindConnectedShapes(child, connectedShapes);
                }
            }
            foreach (var arrow in _arrows)
            {
                if (arrow.Source == shape)
                {
                    FindConnectedShapes(arrow.EffectiveTarget, connectedShapes);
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
                    _arrows.FindAll(a => {
                        if (a.EffectiveTarget == shape)
                        {
                            a.AddTargetGroup(group);
                            return true;
                        }
                        return false;
                    }); 
                    group.AddShape(shape);
                }
                group.ChangeSelect(true);
                _shapes.RemoveAll(shape => shape.IsSelect);
                _orderSelectedShapes.Clear();
                _orderSelectedShapes.Add(group);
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
                _orderSelectedShapes.Remove(group);
                foreach (var shape in group.Shapes)
                {
                    _shapes.Add(shape);
                }
                RemoveArrows(arrow => arrow.Source == group || arrow.Target == group);
                foreach (var a in _arrows)
                {
                    if (a.EffectiveTarget == group)
                    {
                        a.RemoveLast();
                    }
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

        public bool SelectShape(Shape? shape1, bool isPressCtrl)
        {
            if (!isPressCtrl)
            {
                foreach (var shape in _shapes)
                {
                    shape.ChangeSelect(false);
                    _orderSelectedShapes.Remove(shape);
                }
            }
            if (shape1 is not null)
            {
                Shape isShapeFound = MyContain(shape1) ?? throw new InvalidOperationException("Shape not found in storage.");
                isShapeFound.ChangeSelect();
                if (isShapeFound.IsSelect)
                {
                    _orderSelectedShapes.Add(isShapeFound);
                }
                else
                {
                    _orderSelectedShapes.Remove(isShapeFound);
                }

                IsSelectChange?.Invoke();
                return true;
            }
            IsSelectChange?.Invoke();
            return false;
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
            if (_orderSelectedShapes.Count == 2 && !_arrows.Any(a => a.Source == _orderSelectedShapes[0] && a.Target == _orderSelectedShapes[1]))
            {
                Arrow arrow = new Arrow(_orderSelectedShapes[0], _orderSelectedShapes[1]);
                _arrows.Add(arrow);
            }
        }
        public void DeleteArrow()
        {
            if (_orderSelectedShapes.Count == 2)
            {
                var find_arrows = RemoveArrows(a => a.Source == _orderSelectedShapes[0] && a.Target == _orderSelectedShapes[1]);

                if (find_arrows == 0)
                {
                    RemoveArrows(a => a.Source == _orderSelectedShapes[1] && a.Target == _orderSelectedShapes[0]);
                }

            }
        }
        private int RemoveArrows(Predicate<Arrow> predicate)
        {
            return _arrows.RemoveAll(arrow =>
            {
                if (!predicate(arrow))
                    return false;

                arrow.Dispose();
                return true;
            });
        }
        private List<Shape> _orderSelectedShapes = new();
        private List<Arrow> _arrows;
        private List<Shape> _shapes;
    }
}
