using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageCreator.Models
{
    public class SymbolContext
    {
        public FlyweightSymbol Symbol { get; }
        public ConsoleColor Foreground { get; set; }
        public ConsoleColor Background { get; set; }

        public SymbolContext(FlyweightSymbol symbol, ConsoleColor foreground, ConsoleColor background)
        {
            Symbol = symbol;
            Foreground = foreground;
            Background = background;
        }
        public void PrintSymbol()
        {
            var originalColor = Console.ForegroundColor;
            var originalBgColor = Console.BackgroundColor;

            Console.ForegroundColor = Foreground;
            Console.BackgroundColor = Background;

            Console.Write(Symbol.Symbol);

            Console.ForegroundColor = originalColor;
            Console.BackgroundColor = originalBgColor;
        }
    
        public void PrintStringBuilder(StringBuilder stringBuilder)
        {
            var originalColor = Console.ForegroundColor;
            var originalBgColor = Console.BackgroundColor;

            Console.ForegroundColor = Foreground;
            Console.BackgroundColor = Background;

            Console.WriteLine(stringBuilder);

            Console.ForegroundColor = originalColor;
            Console.BackgroundColor = originalBgColor;
        }
    }
}
