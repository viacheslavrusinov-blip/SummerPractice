using System;
using System.Collections.Generic;
using task13;

namespace StudentJsonConverter;

class StudentJsonConverter
{
    static void Main(string[] args)
    {
        var student = new Student
        {
            FirstName = "TestFirstName",
            LastName = "TestLastName",
            BirthDate = new DateTime(2007, 6, 5),
            Grades = new List<Subject>
            {
                new Subject { Name = "Computer Science", Grade = 5 },
                new Subject { Name = "Math", Grade = 5 }
            }
        };
        var service = new StudentJsonService();
        string path = "student.json";

        try
        {
            string json = service.Serialize(student);
            Console.WriteLine(json);
            service.SaveToFile(student, path);
            Console.WriteLine($"\nДанные сохранены в файл");

            var loadedStudent = service.LoadFromFile(path);
            Console.WriteLine($"Студент: {loadedStudent.FirstName} {loadedStudent.LastName}, Дата рождения: {loadedStudent.BirthDate:dd.MM.yyyy}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка {ex.Message}");
        }
    }
}