using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2507E.Session1
{
    internal class Demo1
    {
        public class Demo2
        {
            string name;
            int age;
            public Demo2(string name, int age)
            {
                this.name = name;
                this.age = age;
            }
            public Demo2() { }
            // Properties
            public string Name
            {
                get { return name;  } // cách viết getter setter thứ 1
                set { name = value; }
            }
            public int Age
            {
                get => age; 
                set => age = value;  // arrow function nó là cách viết thứ 2
            }
            // abstract properties
            public string Telephone { get; set; }
            public void Print()
            {
                Console.WriteLine(name);
            }
            
        }
    }
}
