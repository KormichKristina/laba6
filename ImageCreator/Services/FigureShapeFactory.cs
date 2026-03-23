using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public abstract class FigureShapeFactory<T> where T:Figure
    {
        public abstract StringBuilder GetFlatFigure(T figure,FlyweightSymbol symbol);
        public abstract StringBuilder GetVolumeFigure(T figure, FlyweightSymbol symbol);
        public abstract StringBuilder GetVectorFigure(T figure, FlyweightSymbol symbol);
    }
}
