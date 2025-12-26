using System;

namespace Task1;

public class Student : Person
{
    private int _numCourses { get; set; } = 0;

    private string[] _courses { get; set; } = new string[30];

    private int[] _grades { get; set; } = new int[30];

    public Student(string name, string adress)
    : base(name, adress)
    {

    }

    public void AddCourseGrade(string course, int grade)
    {
        _courses[_numCourses] = course;
        _grades[_numCourses] = grade;

        _numCourses++;
    }

    public void PrintGrades()
    {
        for (int i = 0; i < _numCourses; i++)
        {
            Console.WriteLine($"{_courses[i]} : {_grades[i]}");
        }
    }

    public double GetAverageGrade()
    {
        int sum = 0;
        for (int i = 0; i < _numCourses; i++)
        {
            sum += _grades[i];
        }
        return (double)sum / _numCourses;
    }

    public override string ToString()
    {
        return $"{base.ToString()} Number of courses {_numCourses}, Courses: {_courses}, Grades: {_grades}";
    }

}
