
using ImageCreator.Models;
using ImageCreator.Services;

namespace Prog
{
    class Prog
    {
        private static void Main(string[] args)
        {
            //пример вывода фигуры с разными IRender а также с flyweight

            FigureShapeFactory<Circle> figureShapeFactory = new CircleShapeFactory();

            SymbolContext symbolContext = new SymbolContext(new FlyweightSymbol('*'), ConsoleColor.Green, ConsoleColor.Black);

            IRender<Circle> render = new VolumeRender<Circle>(figureShapeFactory, symbolContext);

            Figure circle = new Circle(render) { Radius=5};

            circle.Display();

            //пример с proxy

            IImageProxy proxy = new ComplexImageProxy(new List<Figure>() { circle,circle});
            proxy.Display();
            proxy.Unload();

            //пример с decorator
            IImageDecorator decorator = new HorizontalBorderDecorator(proxy);
            decorator.Display();

        }
    }
}