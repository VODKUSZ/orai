using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myclasses.Product
{
    using myclasses;
    using orai;

    public class Bread : Product
    {
        private double quantity;

        public Bread(string name, int netPrice, int vatRate, double quantity) : base(name, netPrice, vatRate)
        {
            this.quantity = quantity;
        }
        public override string ToString()
        {
            double unitPrice = GetGrossPrice() / quantity;
            return base.ToString() + $" | Egységár: {unitPrice:F2} Ft/kg";
        }
        public double GetQuantityty()
        {
            return quantity;
        }
        public static bool IsMoreExpensive(Bread a1, Bread a2) 
        {
            double unitPrice1=a1.GetGrossPrice() / a1.quantity;
            double unitPrice2=a2.GetNetPrice() / a2.quantity;

            return unitPrice1 > unitPrice2;
        }
    }
}
