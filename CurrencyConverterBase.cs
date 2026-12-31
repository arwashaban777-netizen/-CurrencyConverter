using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    public abstract class CurrencyConverterBase
    {
        public abstract decimal Convert(
            decimal amount,
            decimal fromRate,
            decimal toRate
        );
    }
}