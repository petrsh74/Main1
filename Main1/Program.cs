using AcademyGroupLibrary;
using StudentLibrary;
using System;

namespace Main_proj
{
    class Program
    {
        static void Main()
        {
            Academy_Group group = new Academy_Group();

            group.Add(new Student("Ваня", "Ваньовський", 20, "123-456", 89.5, 101));
            group.Add(new Student("Петя", "Петревський", 19, "654-321", 92.3, 101));
            group.Add(new Student("Оля", "Олійник", 21, "111-222", 85.0, 102));

            Console.WriteLine("Список студентів:");
            group.Print();

            Console.WriteLine("Пошук студента:");
            var found = group.Search("Петревський");
            if (found != null)
                found.Print();
            else
                Console.WriteLine("Студента не знайдено.");

            string filePath = "students.txt";
            group.Save(filePath);
            Console.WriteLine($"\nДані збережено у файл");

            group.Load(filePath);
            Console.WriteLine("Дані завантажено з файлу.");

            Console.WriteLine("\nСортування за прізвищем:");
            group.Sort(new Student.StudentComparerBySurname());
            group.Print();

            Console.WriteLine("Сортування за GPA:");
            group.Sort();
            group.Print();

            Academy_Group clone = (Academy_Group)group.Clone();
            Console.WriteLine("Клон групи:");
            clone.Print();
        }
    }
}