
using Task1;

var student = new Student("John", "Baker Street");

student.AddCourseGrade("Math", 95);
student.AddCourseGrade("Literature", 100);
student.AddCourseGrade("History", 90);
student.AddCourseGrade("Chemistry", 80);


student.GetAdress();
System.Console.WriteLine(student.ToString());