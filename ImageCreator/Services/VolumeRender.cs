using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class VolumeRender<T> : IRender<T> where T : Figure
    {
        private FigureShapeFactory<T> figureShapeFactory;
        private SymbolContext symbolContext;
        public VolumeRender(FigureShapeFactory<T> figureShapeFactory, SymbolContext symbolContext)
        {
            this.figureShapeFactory = figureShapeFactory;
            this.symbolContext = symbolContext;
        }
        public void PrintFigure(T figure)
        {
            symbolContext.PrintStringBuilder(figureShapeFactory.GetVolumeFigure(figure,symbolContext.Symbol));
        }
    }
}
