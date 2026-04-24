using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace SolihovMD_01_07
{
    public class Car
    {
        private static List<Car> cars = new List<Car>();
        public string Marka {  get; set; }
        public double Probeg {  get; set; }
        public double Rashod { get; set; }

        public Car(string marka, double probeg, double rashod)
        {
            Marka = marka;
            Probeg = probeg;
            Rashod = rashod;
        }

        public virtual double CalculatorQ()
        {
            if (IsValid())
            {
                return Probeg / Rashod;
            }
            throw new ArgumentException("Невалидные данные");
        }

        public virtual bool IsValid()
        {
            if (!string.IsNullOrWhiteSpace(Marka) && Probeg > 0 && Rashod > 0)
            {
                return true;
            }
            return false;
        }
            
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Марка: {Marka,-9}| Пробег = {Probeg,9:F2} | Расход на км = {Rashod,5:F2} | Q:{CalculatorQ()}");
        }

        public static bool AddValid(Car car)
        {
            if(car.IsValid())
            {
                cars.Add(car);
                return true;
            }
            return false;
        }

        public static bool RemoveAt(int index)
        {
            if (index >= 0 && index <= cars.Count)
            {
                cars.RemoveAt(index);
                return true;
            }
            return false;
        }

        public static bool RemoveAt(int index, int count)
        {
            if (index >= 0 && (index + count) <= cars.Count)
            {
                cars.RemoveRange(index, count);
                return true;
            }
            return false;
        }

        public static void Average()
        {
            if (cars.Count > 0)
            {
                double averageQ = cars.Average<Car>(c=>c.CalculatorQ());
                Console.WriteLine(averageQ);
            }
        }
    }
}
