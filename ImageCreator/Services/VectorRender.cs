using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class VectorRender<T> : IRender<T> where T:Figure
    {
        private FigureShapeFactory<T> figureShapeFactory;
        private SymbolContext symbolContext;
        public VectorRender(FigureShapeFactory<T> figureShapeFactory, SymbolContext symbolContext)
        {
            this.figureShapeFactory = figureShapeFactory;
            this.symbolContext = symbolContext;
        }
        public void PrintFigure(T figure)
        {
            symbolContext.PrintStringBuilder(figureShapeFactory.GetVectorFigure(figure, symbolContext.Symbol));
        }
    }
}
