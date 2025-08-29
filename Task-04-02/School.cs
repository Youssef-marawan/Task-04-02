using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Task_04_02
{
    internal class School
    {
        List<Student> Students = new List<Student>();
        List<Course> Courses = new List<Course>();
        List<Instructor> Instructors = new List<Instructor>();
        

        public bool AddStudent(Student student) {
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course) {
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor) {
            Instructors.Add(instructor);
            return true;
        }
        public Student? FindStudentID(string studentId) {
            for (int i = 0; i < Students.Count; i++) {
                if (Students[i].StudentID==studentId) return Students[i];
            }
            return null;
        }

        public Student? FindCourseName(string Name)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].Name == Name) return Students[i];
            }
            return null;
        }

        public Course? FindCourseID(string courseId) {
            for (int i = 0; i < Courses.Count; i++) { 
                if(courseId == Courses[i].CourseID) return Courses[i];
            }
            return null;
        }

        public Course? FindCourseTitle(string title)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (title == Courses[i].Title) return Courses[i];
            }
            return null;
        }
        public Instructor? FindInstructor(string instructorId) {
            for (int i = 0; i < Instructors.Count; i++) {
                if (Instructors[i].InstructorID== instructorId)return Instructors[i];
            }
            return null;
        }
        public bool EnrollStudentInCourse(string studentId, string courseId) {
            if (FindCourseID(courseId) == null) { return false; }
            if (FindStudentID(studentId) == null) { return false; }
            Student? student = FindStudentID(studentId);
            Course? course = FindCourseID(courseId);
            student?.Enroll(course);
            return true;
        }


        public void ShowStudents()
        {
            foreach (var s in Students)
            {
               
              Console.WriteLine(s.PrintDetails());
                
            }
        }

        public bool StudentEnrolledInSpecificCourse(string StudentID,string CourseID)
        {
            bool flag = false;
            Student? student = FindStudentID(StudentID);
            foreach (var s in student.Courses) {
                if (s.CourseID == CourseID) { 
                    flag = true; break;
                }
            }
            return flag;
        }

        public string InstructorNameByCourseName(string CourseName) {
            string str = "";
            Course? course = FindCourseTitle(CourseName);
            str =  course.Instructor.Name;
            return str;
        }



        public void ShowInstructors()
        {
            foreach (var s in Instructors)
            {

                Console.WriteLine(s.PrintDetails());

            }
        }


        public void ShowCourses()
        {
            foreach (var s in Courses)
            {

                Console.WriteLine(s.PrintDetails());

            }
        }

        
    }
}
