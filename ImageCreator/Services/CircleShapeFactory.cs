using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class CircleShapeFactory : FigureShapeFactory<Circle>
    {
        public override StringBuilder GetFlatFigure(Circle circle, FlyweightSymbol symbol)
        {
            int diameter = circle.Radius * 2;

            StringBuilder sb = new StringBuilder();

            int x = 0;
            int y = circle.Radius;
            int d = 3 - 2 * circle.Radius;

            char[,] canvas = new char[diameter + 1, diameter + 1];

            for (int i = 0; i <= diameter; i++)
            {
                for (int j = 0; j <= diameter; j++)
                {
                    canvas[i, j] = ' ';
                }
            }

            DrawCirclePoints(canvas, circle.Radius, x, y, symbol.Symbol);

            while (y >= x)
            {
                x++;
                if (d > 0)
                {
                    y--;
                    d = d + 4 * (x - y) + 10;
                }
                else
                {
                    d = d + 4 * x + 6;
                }
                DrawCirclePoints(canvas, circle.Radius, x, y,symbol.Symbol);
            }

            // Заполняем StringBuilder
            for (int yCoord = 0; yCoord <= diameter; yCoord++)
            {
                for (int xCoord = 0; xCoord <= diameter; xCoord++)
                {
                    sb.Append(canvas[yCoord, xCoord]);
                }
                sb.AppendLine();
            }

            return sb;

        }
        static void DrawCirclePoints(char[,] canvas, int center, int x, int y,char _symbol)
        {
            char symbol = _symbol;

            canvas[center + y, center + x] = symbol;
            canvas[center + y, center - x] = symbol;
            canvas[center - y, center + x] = symbol;
            canvas[center - y, center - x] = symbol;
            canvas[center + x, center + y] = symbol;
            canvas[center + x, center - y] = symbol;
            canvas[center - x, center + y] = symbol;
            canvas[center - x, center - y] = symbol;
        }

        public override StringBuilder GetVectorFigure(Circle circle, FlyweightSymbol symbol)
        {
            StringBuilder content = new StringBuilder("представим что это вектор\n" + GetFlatFigure(circle,symbol));
            return content;
        }

        public override StringBuilder GetVolumeFigure(Circle circle, FlyweightSymbol symbol)
        {
            StringBuilder content = new StringBuilder("представим что это 3d\n" + GetFlatFigure(circle,symbol));
            return content;
        }
    }
}
