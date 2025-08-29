using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_04_02
{
    internal class Course
    {
        public Course( string title, Instructor instructor)
        {
            CourseID = Guid.NewGuid().ToString(); ;
            Title = title;
            Instructor = instructor;
        }

        public string CourseID { get; private set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public string PrintDetails()
        {
            return $"\nCourseID : {CourseID}\nTitle : {Title}\nInstructor : {Instructor.Name}\n";
        }

    }
}
