using PersonLibrary;
using System;

namespace StudentLibrary
{
    public class Student : Person, IComparable<Student>
    {
        protected double GradePointAverage;
        protected int GroupNumber;

        public Student() { }

        public Student(string name, string surname, int age, string phone, double gpa, int groupNumber)
            : base(name, surname, age, phone)
        {
            GradePointAverage = gpa;
            GroupNumber = groupNumber;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Середній бал: {GradePointAverage}, номер группи: {GroupNumber}");
        }

        public double GPA
        {
            get => GradePointAverage;
            set => GradePointAverage = value;
        }

        public int GroupNumberProp
        {
            get => GroupNumber;
            set => GroupNumber = value;
        }

        public int CompareTo(Student? other)
        {
            if (other == null) return 1;
            return this.GPA.CompareTo(other.GPA);
        }

        public class StudentComparerBySurname : IComparer<Student>
        {
            public int Compare(Student? x, Student? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;
                return string.Compare(x.SurnameProp, y.SurnameProp,
                                      StringComparison.Ordinal);
            }
        }
    }
}