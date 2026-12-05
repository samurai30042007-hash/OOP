using System;
using System.Collections.Generic;
using System.Text;

namespace laba_3._1
{
    public class Deserelisator
    {
        private Rigestry _rigestry;
        private string[] _lines;
        private int _currentLineIndex = 1;

        public Deserelisator(string text, Rigestry registry)
        {
            _lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            _rigestry = registry;
        }

        public (List<Shape> Shapes, List<Arrow> Arrows) Deserialize()
        {
            Dictionary<int, Shape> shapesById = new();
            List<Shape> shapes = new();
            List<Arrow> arrows = new();
            int count = int.Parse(_lines[0]);

            for (int i = 0; i < count; i++)
            {
                shapes.Add(DeserializeShape(shapesById));
            }

            int arrowCount = int.Parse(_lines[_currentLineIndex++]);
            for (int i = 0; i < arrowCount; i++)
            {
                string[] line = _lines[_currentLineIndex++].Split(' ');
                Shape source = shapesById[int.Parse(line[1])];
                int targetCount = int.Parse(line[2]);
                Shape target = shapesById[int.Parse(line[3])];

                Arrow arrow = new(source, target);
                for (int j = 1; j < targetCount; j++)
                {
                    arrow.AddTargetGroup((Group)shapesById[int.Parse(line[j + 3])]);
                }
                arrows.Add(arrow);
            }

            return (shapes, arrows);
        }

        private Shape DeserializeShape(Dictionary<int, Shape> shapesById)
        {
            string[] line = _lines[_currentLineIndex++].Split(' ');
            int id = int.Parse(line[0]);
            line = line[1..];

            if (line[0] == "GROUP")
            {
                Group group = new();
                shapesById.Add(id, group);
                int count = int.Parse(line[1]);
                for (int i = 0; i < count; i++)
                {
                    group.AddShape(DeserializeShape(shapesById));
                }
                return group;
            }

            Shape shape = _rigestry.CreateShape(line)
                ?? throw new InvalidOperationException("Invalid shape type");
            shape.ShapeColor = Color.FromArgb(int.Parse(line[^1]));
            shapesById.Add(id, shape);
            return shape;
        }

        public static string Serialize(IReadOnlyList<Shape> shapes, IReadOnlyList<Arrow> arrows)
        {
            Dictionary<Shape, int> shapeIds = new();
            string serializedData = shapes.Count + "\r\n";

            foreach (var shape in shapes)
            {
                serializedData += shape.Serialize(shapeIds);
            }

            serializedData += arrows.Count + "\r\n";
            foreach (var arrow in arrows)
            {
                serializedData += arrow.Serialize(shapeIds);
            }

            return serializedData;
        }
    }
}
