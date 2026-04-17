using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalexam
{
    internal class FinalExam
    {
        private string Name { get; set; }
        private string Description { get; set; }
        private double Mark { get; set; }
        public FinalExam() { }
        public FinalExam(string name, string description, double mark)
        {
            Name = name;
            Description = description;
            Mark = mark;
        }
        public void sayHi()
        {
            return; 
        }

    }
}