using StudentLibrary;
using System;
using System.Collections.Generic;
using System.IO;

namespace AcademyGroupLibrary
{
    public class Academy_Group : ICloneable
    {
        private List<Student> students;

        public Academy_Group()
        {
            students = new List<Student>();
        }

        public void Add(Student student) => students.Add(student);

        public void Remove(string surname) =>
            students.RemoveAll(s => s.SurnameProp == surname);

        public void Edit(string surname, Student newData)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].SurnameProp == surname)
                {
                    students[i] = newData;
                    break;
                }
            }
        }

        public Student? Search(string surname) =>
            students.Find(s => s.SurnameProp == surname);

        public void Print()
        {
            foreach (var student in students)
            {
                student.Print();
                Console.WriteLine("-------------------");
            }
        }

        public void Sort(IComparer<Student>? comparer = null)
        {
            if (comparer == null)
                students.Sort(); 
            else
                students.Sort(comparer);
        }

        public void Save(string filePath)
        {
            using StreamWriter sw = new StreamWriter(filePath, false);
            foreach (var student in students)
            {
                sw.WriteLine($"{student.NameProp};{student.SurnameProp};" +
                             $"{student.AgeProp};{student.PhoneProp};" +
                             $"{student.GPA};{student.GroupNumberProp}");
            }
        }

        public void Load(string filePath)
        {
            students.Clear();
            if (!File.Exists(filePath)) return;

            using StreamReader sr = new StreamReader(filePath);
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                var parts = line.Split(';');
                if (parts.Length == 6)
                {
                    students.Add(new Student(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        parts[3],
                        double.Parse(parts[4]),
                        int.Parse(parts[5])
                    ));
                }
            }
        }

        public object Clone()
        {
            Academy_Group clone = new Academy_Group();
            foreach (var student in students)
            {
                clone.Add(new Student(
                    student.NameProp,
                    student.SurnameProp,
                    student.AgeProp,
                    student.PhoneProp,
                    student.GPA,
                    student.GroupNumberProp
                ));
            }
            return clone;
        }
    }
}