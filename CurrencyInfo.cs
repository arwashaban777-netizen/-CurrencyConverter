using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    public class CurrencyInfo : ICurrencyInfo
    {
        private string code;
        private string name;
        private decimal rate;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public decimal Rate
        {
            get { return rate; }
            set
            {
                if (value >= 0)
                    rate = value;
            }
        }
    }
}