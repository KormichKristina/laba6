using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ImageCreator.Services
{
    public interface IImageProxy:IImage
    {
        void LoadImage();
        void EnsureImageLoaded();
        void Unload();
    }
}
