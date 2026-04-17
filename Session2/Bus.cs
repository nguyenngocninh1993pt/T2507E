using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2507E.Session2
{
    internal class Bus : Vehicle
    {
        public string Color {  get; set; }
        public Bus(string brand, string model, string color) : base(brand, model)
        {
            Color = color;
        }

        public void SpeedUp()
        {
            Console.WriteLine("Speeding up....10km/h");
        }
        public void SpeedUp(int speed)
        {
            Console.WriteLine("Speeding up..." + speed);
        }
        public override void Run()
        {
            Console.WriteLine("Đây là phương thức kế thừa lại phương thức của lớp cha");
        }
        public new void Print()     // Dùng new này khi bên method của lớp cha không có virtual ghi đè; 
        {
            Console.WriteLine();
        }
    }
}
