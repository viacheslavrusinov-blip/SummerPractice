using System;
using System.Text.Json;
using task13;

namespace StudentJsonConverter;

public class StudentJsonService
    {
        private readonly JsonSerializerOptions serializeOptions;

        public StudentJsonService()
        {
            serializeOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true 
            };

            serializeOptions.Converters.Add(new DateTimeConverter());
        }

        public string Serialize(Student student)
        {
            return JsonSerializer.Serialize(student, serializeOptions);
        }

        public Student Deserialize(string json)
        {
            var student = JsonSerializer.Deserialize<Student>(json, serializeOptions);
            if (student == null)
                throw new ArgumentException("Невозможно десериализовать JSON файл");
                
            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
                throw new InvalidDataException("Студент не имеет фамилию или имя");

            return student;
        }

        public void SaveToFile(Student student, string filePath)
        {
            var json = Serialize(student);
            File.WriteAllText(filePath, json);
        }

        public Student LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден в {filePath}");

            var json = File.ReadAllText(filePath);
            return Deserialize(json);
        }
    }