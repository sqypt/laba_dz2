using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_2
{
    abstract class Tovar
    {
        public int Price { get; set; }
        public string Name { get; set; }

        public Tovar(string name, int price)
        {
            this.Name = name;
            this.Price = price;
        }
        public abstract void Display();
        
    }

    class Bike : Tovar
    {
        public int CountWheel { get; set; }
        public Bike(string name, int price, int countWheel) : base(name, price)
        {
            CountWheel = countWheel;
        }
        public override void Display()
        {
            Console.WriteLine("Товар " + Name + " стоит " + Price + ", количство колес : " + CountWheel + "\n");
        }
    }

    class MountBike : Bike
    {
        public int Speed { get; set; }

        public MountBike(string name, int price, int speed, int countWheel) : base(name, price, countWheel)
        {
            Speed = speed;
        }
        public override void Display()
        {
            Console.WriteLine("Это горный велосипед, количество скоростей : " + Speed);
            base.Display();
        }
    }

    class Scooter : Tovar
    {
        public string electro;
        public bool Electro { get; set; }
        public Scooter(string name, int price, bool Electro) : base(name, price)
        {
            if (!Electro)
                electro = "не электрический, нужно толкать...";
            else
                electro = "электрический, осторожно!";
        }
        public override void Display()
        {
            Console.WriteLine("Товар " + Name + " стоит " + Price + " и он " + electro + "\n");    
        }
    }
}
