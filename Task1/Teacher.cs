using System;

namespace Task1;

public class Teacher : Person
{
    private int _numCourses { get; set; } = 0;

    private string[] _courses { get; set; } = new string[30];


    public Teacher(string name, string adress)
    : base(name, adress)
    {

    }

    public bool AddCourse(string course)
    {

        for (int i = 0; i < _numCourses; i++)
        {
            if (_courses[i] == course) return false;
        }
        _courses[_numCourses] = course;
        _numCourses++;
        return true;
    }

    public bool RemoveCourse(string course)
    {
        for (int i = 0; i < _numCourses; i++)
        {
            if (_courses[i] == course)
            {
                for (int j = i; j < _numCourses - 1; j++)
                {
                    _courses[j] = _courses[j + 1];
                }

                _numCourses--;
                return true;
            }
        }

        return false;
    }
    public override string ToString()
    {
        return $" {base.ToString()} Number of courses {_numCourses}, Courses: {_courses}";
    }


}
