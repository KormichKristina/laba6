using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ImageCreator.Services
{
    public class CacheImageProxy : IImageProxy
    {
        private ComplexImage? image;
        private List<Figure> figures;
        private DateTime _loadTime;
        private TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);
        public CacheImageProxy(List<Figure> figures)
        {
            this.figures = figures;
        }
        public void Display()
        {
            if (image is not null && DateTime.Now - _loadTime > _cacheDuration)
            {
                Console.WriteLine("Кэш устарел, выгружаем...");
                Unload();
            }

            EnsureImageLoaded();
            image.Display();
        }

        public void EnsureImageLoaded()
        {
            if(image is null)
            {
                LoadImage();
            }
        }

        public void LoadImage()
        {
            Console.WriteLine("представим, что загружаем картинку в кеш....");
            image = new ComplexImage(figures);
        }

        public void Unload()
        {
            if(image is not null)
            {
                Console.WriteLine("представим, что выгружаем картинку из кеша....");
                image = null;
            }
        }
    }
}
