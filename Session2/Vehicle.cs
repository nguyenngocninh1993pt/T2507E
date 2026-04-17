using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2507E.Session2
{
    internal class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public Vehicle(string brand, string model) 
        { 
            Brand = brand;
            Model = model;
        }
        public virtual void Run()   // virtual báo hiệu là có thể ghi đè phương thức này ở lớp con, không ghi cũng được nhưng
                                    // sẽ không được đúng chuẩn cách viết trong C#; 
        {
            Console.WriteLine($"{Brand} {Model} running...");
        }
        public void Print()
        {
            Console.WriteLine("Đây là lớp cha");
        }
    }
}
