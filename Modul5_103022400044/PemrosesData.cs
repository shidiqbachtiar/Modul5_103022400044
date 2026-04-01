using System;
using System.Collections.Generic;
using System.Text;

namespace Modul5_103022400044
{
    class PemrosesData
    {
        internal void DapatkanNilaiTerbesar<T>(T a, T b, T c)
        {
            dynamic aa = a;
            dynamic bb = b;
            dynamic cc = c;

            if (aa > bb && aa > cc)
            {
                Console.WriteLine(aa);
            }
            else if (bb > aa && bb > cc)
            {
                Console.WriteLine(bb);
            } 
            else if (cc > aa && cc > bb)
            {
                Console.WriteLine(cc);
            }
        }
    }
}
