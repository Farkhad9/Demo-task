using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject

{
    internal class Group

    {
        private static int _idCounter = 101;
        public string N { get; }
        private Student[] students;
        public Group()
        {
            students = new Student[0];
            _idCounter++;
            N = "AP" + _idCounter.ToString();

        }
        public void AddStudent(Student student);
        {
        Array.Resize(ref Students,Students.Length + 1);
            Students[Students.Length-1] = student;
         }
    public Student[] GetAllStudents()
        {
            return students;
        }
        public Student[] Sort()
        { 
        Array.Sort(students)
            return students;
        }

    }
}
