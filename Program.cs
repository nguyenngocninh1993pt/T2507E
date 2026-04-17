using static T2507E.Session1.Demo1;

namespace T2507E
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int x = 10;
            string y = "T2507E";
            var z = 3.14;
            Console.WriteLine(z);
            List<int> list = new List<int>();
            list.Add(10);
            list.Add(20);
            list[0] = 10; list[1] = 20;
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            var d = new Demo2("A", 20) { Telephone = "0985999" };
            var v = new Demo2 { Telephone = "091239999" };
        }
    }
}
