using SolihovMD_01_07;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectTests
{
    public class ProectTests
    {
        [Fact]
        public void IsValid()
        {
            var car = new Car("Lada", 11.2, 10.3);
            Assert.True(car.IsValid());
        }
        [Fact]
        public void IsNotValid()
        {
            var car = new Car("Lada", -11.2, 10.3);
            Assert.False(car.IsValid());
        }
        //Проверяем конструктор по марке
        [Fact]
        public void Marka()
        {
            string marka = "Lada";
            var car = new Car(marka, -11.2, 10.3);
            Assert.Equal(marka, car.Marka);
        }
        //Проверяем калькулятор качества объекта
        [Fact]
        public void CalculatorQ()
        {
            double expected = 10.29; 
            var car = new Car("Lada", 102.9, 10);
            Assert.Equal(expected, car.CalculatorQ(), 0.01);
        }
        //Проверяем добавление в лист с валидными данными
        [Fact]
        public void AddValid()
        {
            var car = new Car("Lada", 11.2, 10.3);
            Assert.True(Car.AddValid(car));
        }
        //Проверяем добавление в лист с не валидными данными
        [Fact]
        public void AddNoValid()
        {
            var car = new Car("Lada", 11.2, -10.3);
            Assert.False(Car.AddValid(car));
        }
        //Проверяем удаление из листа

        [Fact]
        public void RemoveAt()
        {
            var car = new Car("Lada", 11.2, 10.3);
            Car.AddValid(car);
            Assert.True(Car.RemoveAt(0));
        }

        //Проверяем удаление из листа нескольких элементов

        [Fact]
        public void NeskRemoveAt()
        {
            var car = new Car("Lada", 11.2, 10.3);
            var car1 = new Car("Lada", 11.2, 11.3);
            Car.AddValid(car);
            Car.AddValid(car1);
            Assert.True(Car.RemoveAt(0,1));
        }
    }
}
