using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    public class StandardCurrencyConverter : CurrencyConverterBase
    {
        public override decimal Convert(
            decimal amount,
            decimal fromRate,
            decimal toRate)
        {
            return amount * toRate / fromRate;
        }
    }
}
