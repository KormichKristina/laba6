using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Models
{
    public class ComplexImage:IImage
    {
        private List<Figure> figures;
        public ComplexImage(List<Figure> figures)
        {
            this.figures = figures;
        }
        public void Display()
        {
            foreach(var i in figures)
            {
                i.Display();
            }
        }
    }
}
