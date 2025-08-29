namespace Task_04_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = default;
            int age =default;
            string ID_1 = default;
            string ID_2 = default;
            string Specialization = default;
            School school = new School();


            int key = 12;
            do
            {
                PrintMenu();

                try
                {
                    key = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex) {
                    Console.WriteLine("************************************");
                    Console.WriteLine("\nPlease Enter Value from 1 -> 12 \n");
                    Console.WriteLine("************************************");
                }

                switch (key)
                {
                    case 1:
                        Console.WriteLine("Enter Student Name : ");
                        name =Console.ReadLine();
                        Console.WriteLine("Enter Student age : ");
                        age = Convert.ToInt32(Console.ReadLine());
                        Student s1 = new Student(name, age);
                        school.AddStudent(s1);
                        break;
                    case 2:
                        Console.WriteLine("Enter Instructor Name : ");
                        name = Console.ReadLine();
                        Console.WriteLine("Enter Instructor Specialization : ");
                        Specialization = Console.ReadLine();
                        Instructor i1 = new Instructor(name, Specialization);
                        school.AddInstructor(i1);
                        break;
                    case 3:
                        Console.WriteLine("Enter Title Name : ");
                        name = Console.ReadLine();
                        Console.WriteLine("Enter Instructor ID : ");
                        ID_1 = Console.ReadLine();
                        Instructor instructor = school.FindInstructor(ID_1);
                        Course cpp = new Course(name, instructor);
                        school.AddCourse(cpp);
                        break;
                    case 4:
                        Console.WriteLine("Enter Student ID : ");
                        ID_1 = Console.ReadLine();
                        Console.WriteLine("Enter course ID : ");
                        ID_2 = Console.ReadLine();
                        Student s2 = school.FindStudentID(ID_1);
                        Course c2 = school.FindCourseID(ID_2);
                        if (s2.Enroll(c2)) Console.WriteLine("Done");
                        else Console.WriteLine("failed");
                        break;
                    case 5:
                        school.ShowStudents();
                        break;
                    case 6:
                        school.ShowCourses();
                        break;
                    case 7:
                        school.ShowInstructors();
                        break;
                    case 8:
                        try
                        {
                            Console.WriteLine("1 - ID\n2 - Name\n");
                            key = Convert.ToInt32(Console.ReadLine());
                            if(key!=1 && key != 2){
                                throw new Exception("");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("************************************");
                            Console.WriteLine("\nPlease Enter Value from 1 or 2 \n");
                            Console.WriteLine("************************************");
                        }
                        if (key == 1)
                        {
                            Console.WriteLine("Enter Student ID : ");
                            ID_1 = Console.ReadLine();
                            Student? s4 = school.FindStudentID(ID_1);
                            if (s4 != null)
                                Console.WriteLine( s4.PrintDetails());
                            else Console.WriteLine("Not Found");
                        }
                        else
                        {
                            Console.WriteLine("Enter Student Name : ");
                            name = Console.ReadLine();
                           Student s3 = school.FindCourseName(name);
                            if (s3 != null)
                                Console.WriteLine( s3.PrintDetails());
                            else Console.WriteLine("Not Found");
                        }
                        break;
                    case 9:
                        try
                        {
                            Console.WriteLine("1 - ID\n2 - Name\n");
                            key = Convert.ToInt32(Console.ReadLine());
                            if (key != 1 && key != 2)
                            {
                                throw new Exception("");
                            }
                            
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("************************************");
                            Console.WriteLine("\nPlease Enter Value from 1 or 2 \n");
                            Console.WriteLine("************************************");
                        }
                        if (key == 1)
                        {
                            Console.WriteLine("Enter Course ID : ");
                            ID_1 = Console.ReadLine();
                            Course c1 = school.FindCourseID(ID_1);
                            if(c1 != null)
                            Console.WriteLine(c1.PrintDetails());
                            else
                            {
                                Console.WriteLine("Not Found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Enter Course Name : ");
                            name = Console.ReadLine();
                            Course c1 = school.FindCourseTitle(name);
                            if (c1 != null)
                                Console.WriteLine(c1.PrintDetails());
                            else Console.WriteLine("not found");
                        }
                        break;
                    case 10:
                        Console.WriteLine("Enter Student ID : ");
                        name = Console.ReadLine();
                        Console.WriteLine("Enter Course ID : ");
                        Specialization = Console.ReadLine();

                        if (school.StudentEnrolledInSpecificCourse(name, Specialization))
                        {
                            Console.WriteLine("Found");
                        }
                        else
                        {
                            Console.WriteLine("NOT FOUND");
                        }
                            break;
                    case 11:
                        Console.WriteLine("Enter Title Name : ");
                        name = Console.ReadLine();
                        Console.WriteLine(school.InstructorNameByCourseName(name));
                        break;
                    case 12:
                        continue;
                        break;
                    default:
                        Console.WriteLine("************************************");
                        Console.WriteLine("\nPlease Enter Value from 1 -> 12 \n");
                        Console.WriteLine("************************************");
                        break;


                }



            } while (key != 12);
        }
        static void PrintMenu()
        {
            Console.WriteLine("\n1  - Add Student");
            Console.WriteLine("2  - Add Instructor");
            Console.WriteLine("3  - Add Course");
            Console.WriteLine("4  - Enroll Student in Course ");
            Console.WriteLine("5  - Show All Students");
            Console.WriteLine("6  - Show All Courses");
            Console.WriteLine("7  - Show All Instructors");
            Console.WriteLine("8  - Find the student by id or name ");
            Console.WriteLine("9  - Fine the course by id or name");
            Console.WriteLine("10 - Check if the student enrolled in specific course ");
            Console.WriteLine("11 - Return the instructor name by course name");
            Console.WriteLine("12 - Exit\n");
        }
    }
}
