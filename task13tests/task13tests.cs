using System;
using System.Text.Json;
using task13;
using StudentJsonConverter;
using Xunit;
namespace task13tests;
public class StudentJsonServiceTests
{
    [Fact]
    public void Serialize_StudentJson()
    {
        var service = new StudentJsonService();
        var student = new Student
        {
            FirstName = "TestFirstName",
            LastName = "TestLastName",
            BirthDate = new DateTime(2007, 6, 5),
            Grades = new List<Subject>
            {
                new Subject { Name = "Computer Science", Grade = 5 }
            }
        };
        var json = service.Serialize(student);
        Assert.False(string.IsNullOrWhiteSpace(json));
        Assert.Contains("TestFirstName", json);
        Assert.Contains("TestLastName", json);
        Assert.Contains("Computer Science", json);
        }

    [Fact]
    public void Deserialize_StudentJson()
    {
        var service = new StudentJsonService();
        string json = @"{
            ""FirstName"": ""TestFirstName"",
            ""LastName"": ""TestLastName"",
            ""BirthDate"": ""05.06.2007"",
            ""Grades"": [
                { ""Name"": ""Computer Science"", ""Grade"": 5 }
            ]
        }";
        var student = service.Deserialize(json);
        Assert.NotNull(student);
        Assert.Equal("TestFirstName", student.FirstName);
        Assert.Equal("TestLastName", student.LastName);
        Assert.Equal("Computer Science", student.Grades[0].Name);
        Assert.Equal(5, student.Grades[0].Grade);
    }

    [Fact]
    public void Deserialize_StudentWithEmptyFirstName_ThrowMessage()
    {
            
        var service = new StudentJsonService();
        string json = @"{ ""FirstName"": """", ""LastName"": ""TestLastName"" }";
        var exception = Assert.Throws<InvalidDataException>(() => service.Deserialize(json));
        Assert.Equal("Студент не имеет фамилию или имя", exception.Message);
    }

    [Fact]
    public void Deserialize_StudentWithEmptyLastName_ThrowMessage()
    {
        var service = new StudentJsonService();
        string json = @"{ ""FirstName"": ""TestFirstName"", ""LastName"": """" }";
        var exception = Assert.Throws<InvalidDataException>(() => service.Deserialize(json));
        Assert.Equal("Студент не имеет фамилию или имя", exception.Message);
    }
    [Fact]
    public void LoadFromFile_MustThrowsFileNotFoundException()
    {
        var service = new StudentJsonService();
        var FilePath = "FileName";
        Assert.Throws<FileNotFoundException>(() => service.LoadFromFile(FilePath));
    }

    [Fact]
    public void SaveToFile_LoadFromFile()
    {
        var service = new StudentJsonService();
        var testFilePath = "TestFile.json";
        var student = new Student
        {
            FirstName = "TestFirstName",
            LastName = "TestLastName",
            BirthDate = new DateTime(2007, 6, 5)
        };

        try
        {
            service.SaveToFile(student, testFilePath);
            var StudentInfoInFile = service.LoadFromFile(testFilePath);
            Assert.NotNull(StudentInfoInFile);
            Assert.Equal(student.FirstName, StudentInfoInFile.FirstName);
            Assert.Equal(student.LastName, StudentInfoInFile.LastName);
            Assert.Equal(student.BirthDate.Date, StudentInfoInFile.BirthDate.Date); 
        }
        finally
        {
            if (File.Exists(testFilePath))
            {
                File.Delete(testFilePath);
            }
        }
    }
}