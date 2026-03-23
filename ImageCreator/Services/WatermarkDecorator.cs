using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class WatermarkDecorator : IImageDecorator
    {
        IImageProxy imageProxy;
        public WatermarkDecorator(IImageProxy imageProxy)
        {
            this.imageProxy = imageProxy;
        }

        public void AddEffect()
        {
            Console.WriteLine(
                "     *****\n"+
                "   **      **\n"+
                "*   watermark   *\n"+
                "   **      **\n"+
                "     *****"
                );
        }

        public void Display()
        {
            imageProxy.Display();
            AddEffect();
        }
    }
}
