using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class SquareShapeFactory : FigureShapeFactory<Square>
    {
        public override StringBuilder GetFlatFigure(Square square,FlyweightSymbol _symbol)
        {
            StringBuilder sb = new StringBuilder();
            var symbol = _symbol.Symbol;

            for (int y = 0; y < square.Side; y++)
            {
                for (int x = 0; x < square.Side; x++)
                {
                    if (y == 0 || y == square.Side - 1 || x == 0 || x == square.Side - 1)
                    {
                        sb.Append(symbol);
                    }
                    else
                    {
                        sb.Append(' ');
                    }
                }
                sb.AppendLine();
            }

            return sb;
        }

        public override StringBuilder GetVectorFigure(Square square, FlyweightSymbol _symbol)
        {
            StringBuilder content = new StringBuilder("представим что это вектор\n" + GetFlatFigure(square,_symbol));
            return content;
        }

        public override StringBuilder GetVolumeFigure(Square square, FlyweightSymbol _symbol)
        {
            StringBuilder content = new StringBuilder("представим что это 3d\n" + GetFlatFigure(square,_symbol));
            return content;
        }
    }
}
