using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_9._2
{
    internal class Phone
    {
        private string brand;
        private int batteryLevel;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public int BatteryLevel
        {
            get { return batteryLevel; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    batteryLevel = value;
                }
                else
                {
                    batteryLevel = 0;
                    Console.WriteLine("Заряд батареи должен быть не меньше 0 и не больше 100!");
                }
            }
        }

        public Phone(string PhoneBrand, int PhoneBatteryLevel)
        {
            Brand = PhoneBrand;
            BatteryLevel = PhoneBatteryLevel >= 0 ? PhoneBatteryLevel : 0;
        }

        public void UsePhone()
        {
            BatteryLevel = BatteryLevel - 10;
            if (BatteryLevel > 0)
            {
                Console.WriteLine($"Телефон {Brand}, заряд {BatteryLevel}%.");
            }
        }
    }
}
