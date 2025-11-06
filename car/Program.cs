using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace car
{
    internal class Car
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public double Price { get; set; }
        public const string CompanyName = "AutoGroup";
        public Car() 
        {
            Name = "Нічо";
            Color = "Нічо";
            Price = 0;
        }
        public Car(string name, string color, double price)
        {
            Name = name;
            Color = color;
            Price = price;
        }
        public void Input()
            {
            Console.Write("Введіть назву автомобіля: ");
            Name = Console.ReadLine();
            Console.Write("Введіть колір автомобіля: ");
            Color = Console.ReadLine();
            Console.Write("Введіть ціну автомобіля: ");
            Price = Convert.ToDouble(Console.ReadLine());
        }
        public void Print()
        {
            Console.WriteLine("Назва автомобіля: " + Name);
            Console.WriteLine("Колір автомобіля: " + Color);
            Console.WriteLine("Ціна автомобіля: " + Price);
            Console.WriteLine("Виробник: " + CompanyName);
        }
        public void ChangePrice(double x)
            {
            Price -= Price * x/100;
        }
        public string PrintInfo()
        {
            return $"Назва автомобіля: {Name}, Колір автомобіля: {Color}, Ціна автомобіля: {Price}, Виробник: {CompanyName}";
        }

    }
   
    internal class Program
    {
        static void Main(string[] args)
        {
            Car[] cars = new Car[3];
            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine($"\nВведіть дані про авто №{i + 1}:");
                cars[i] = new Car();
                cars[i].Input();
            }
            Console.WriteLine("\nПісля зменшення ціни на 10%:");
            foreach (var car in cars)
            {
                car.ChangePrice(10);
                car.Print();
            }
            Console.Write("\nВведіть новий колір для авто з кольором white: ");
            string newColor = Console.ReadLine();

            foreach (var car in cars)
            {
                if (car.Color.ToLower() == "white")
                {
                    car.Color = newColor;
                }
            }
            Console.WriteLine("\nОновлені дані про авто:");
            foreach (var car in cars)
            {
                Console.WriteLine(car.PrintInfo());
            }

            


        }
    }
}
