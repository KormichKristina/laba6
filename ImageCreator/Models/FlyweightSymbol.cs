using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Models
{
    public class FlyweightSymbol
    {
        public char Symbol { get; }
        
        public FlyweightSymbol(char symbol)
        {
            Symbol = symbol;
        }
    }
}
