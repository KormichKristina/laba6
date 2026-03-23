using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class HorizontalBorderDecorator : IImageDecorator
    {
        IImageProxy imageProxy;
        public HorizontalBorderDecorator(IImageProxy imageProxy)
        {
            this.imageProxy = imageProxy;
        }

        public void AddEffect()
        {
            Console.WriteLine(new string('-',15));
        }

        public void Display()
        {
            AddEffect();
            imageProxy.Display();
            AddEffect();
        }
    }
}
