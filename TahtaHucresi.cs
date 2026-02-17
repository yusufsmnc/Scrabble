using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scrabble

{
    public class TahtaHucresi
    {
        public HarfTasi tas = new HarfTasi();
        public char carpan; // 'N' = normal, 'H' = harf çarpanı, 'K' = kelime çarpanı
        public int carpanPuani;
        public bool kullanildiMi;
    }
}
