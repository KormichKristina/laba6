using ImageCreator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Services
{
    public interface IRender<T> where T:Figure
    {
        void PrintFigure(T figure);
    }
}
