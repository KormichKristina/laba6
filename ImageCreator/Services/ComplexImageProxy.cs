using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public class ComplexImageProxy : IImageProxy
    {
        private ComplexImage? image;
        private List<Figure> figures;

        public ComplexImageProxy(List<Figure> figures)=>this.figures=figures;
        
        public void Display()
        {
            EnsureImageLoaded();
            image.Display();
        }
        public void LoadImage()
        {
            image = new ComplexImage(figures);
        }
        public void EnsureImageLoaded()
        {
            if(image is null)
            {
                LoadImage();
            }
        }
        public void Unload()
        {
            if(image is not null)
            {
                image = null;
            }
        }
    }
}
