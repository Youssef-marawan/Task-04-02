using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_04_02
{
    internal class Student
    {
       public List<Course> Courses = new List<Course>();

        public Student( string name, int age)
        {
            StudentID = Guid.NewGuid().ToString(); ;
            Name = name;
            Age = age;
        }

        public string StudentID { get; private set; }
        public string Name { get; set; }
        public int Age { get; set; }

        
        
        public  bool Enroll(Course course)
        {
            Courses.Add(course);
            return true;
        }

        public string PrintDetails() {
            return $"\nStudentID : {StudentID} \nName : {Name} \nAge : {Age}\n";
        }

    }
}
