using ImageCreator.Services;


namespace ImageCreator.Models
{
    public class Square:Figure
    {
        IRender<Square> render;
        public required int Side { get; set; }
        public Square(IRender<Square> render)
        {
            this.render = render;
        }
        public override void Display() => render.PrintFigure(this);
    }
}
