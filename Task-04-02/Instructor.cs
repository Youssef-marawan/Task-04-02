using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_04_02
{
    internal class Instructor
    {
        public Instructor(string name, string specialization)
        {
            InstructorID = Guid.NewGuid().ToString();
            Name = name;
            Specialization = specialization;
        }

        public string InstructorID { get; private  set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public string PrintDetails() {
            return $"\nInstructorID : {InstructorID}\nName : {Name}\nspecialization : {Specialization}\n";
        }
    }
}
