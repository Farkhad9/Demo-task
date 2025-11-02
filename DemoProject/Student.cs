using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoProject;

namespace DemoProject
{
    internal class Student
    {

        private static int _count;
        public int Id { get; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public double Point { get; set; }

        public Student(string Name, int Age, double Point, string Surname)
        {
            _count++;
            Id = _count;
        }
        public string ShowInfo()
        {
            Console.WriteLine($"Student id: {Id}, name: {Name} , surname: {Surname}, age: {Age},point: {Point} ");
        }


        public Student(string Name, int Age, double Point, string Surname)
        { 
        
        }


        public static bool operator >(Student student1, Student student2)
        {
            return student1.Point > student2.Point;
        }
        public static bool operator <(Student student1, Student student2)
        {
            return student1.Point < student2.Point;
        }
    }
}
partial class Student
{
    public string Name { get; set; }
    public double Point { get; set; }
    public Student(string name, double point)
    {
        Name = name;
        Point = point;
    }
    public override string ToString()
    {
        return $"{Name} - {Point} bal";
    }
}