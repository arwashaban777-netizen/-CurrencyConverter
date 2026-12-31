using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    public interface ICurrencyInfo
    {
        string Code { get; set; }
        string Name { get; set; }
        decimal Rate { get; set; }
    }
}