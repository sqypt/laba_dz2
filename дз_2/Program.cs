using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tovar t1 = new Bike("велосипед 1.0", 8000, 2);
            Tovar t2 = new Bike("велосипед детский", 5000, 4);
            Tovar t3 = new MountBike("велосипед 2.0", 15000, 8, 2);
            Tovar t4 = new Scooter("самокат яндекс", 30000, true);
            Tovar t5 = new Scooter("самокат", 10000, false);
            
            t1.Display();
            t2.Display();
            t3.Display();
            t4.Display();
            t5.Display();
            Console.ReadLine();

        }
    }
}
