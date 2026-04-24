using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolihovMD_01_07
{
    public class NaslednikCar :Car
    {
        public int P;
        public NaslednikCar(string marka, double probeg, double rashod, int p) : base(marka, probeg, rashod)
        {
            P = p;
        }

        public override bool IsValid()
        {
            return base.IsValid() && P>0;
        }

        public override double CalculatorQ()
        {
            if (IsValid())
            {
                if (P < 5)
                {
                    return CalculatorQ() * 1.15 * P;
                }
                else
                {
                    return CalculatorQ() * 1.7 * P;
                }
            }
            throw new ArgumentException();
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Год выпуска:{P}| Qp = {CalculatorQ()}");
        }
    }
}
