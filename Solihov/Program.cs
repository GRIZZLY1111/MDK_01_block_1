using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolihovMD_01_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Car car1 = new Car("Lada", 10000.9, 4.2);
                Car car2 = new Car("Lada", 10000.9, 4.2);
                Car.AddValid(car1);
                Car.AddValid(car2);
                car1.DisplayInfo(); car2.DisplayInfo();

            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);  
            }
        }
    }
}
