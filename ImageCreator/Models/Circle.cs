using ImageCreator.Services;

namespace ImageCreator.Models
{
    public class Circle:Figure
    {
        IRender<Circle> render;
        public required int Radius { get; set; }
        public Circle(IRender<Circle> render)
        {
            this.render = render;
        }
        public override void Display() => render.PrintFigure(this);
    }
}
