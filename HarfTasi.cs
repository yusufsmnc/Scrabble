using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble
{
    public class HarfTasi
    {
        public char harf;
        public int puan;

        public void ata(char h, int p)
        {
            harf = h;
            puan = p;
        }
        public void yazdir()
        {
            Console.WriteLine($"{harf} ({puan})");
        }
    }
}