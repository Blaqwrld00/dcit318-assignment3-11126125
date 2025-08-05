using GradingSystem.Models;
using GradingSystem.Exceptions;

namespace GradingSystem;

public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();
        int lineNumber = 0;

        using (var reader = new StreamReader(inputFilePath))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                
                try
                {
                    // Split each line by comma and validate the number of fields
                    var fields = line.Split(',');
                    
                    if (fields.Length != 3)
                    {
                        throw new MissingDataFieldException($"Line {lineNumber}: Expected 3 fields, found {fields.Length}. Line: {line}");
                    }

                    // Try converting the score to an integer
                    if (!int.TryParse(fields[2].Trim(), out int score))
                    {
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format '{fields[2]}'. Line: {line}");
                    }

                    // Create and add the student
                    var student = new Student(
                        id: int.Parse(fields[0].Trim()),
                        fullName: fields[1].Trim(),
                        score: score
                    );
                    
                    students.Add(student);
                }
                catch (FormatException)
                {
                    throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid ID format. Line: {line}");
                }
            }
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using (var writer = new StreamWriter(outputFilePath))
        {
            writer.WriteLine("=== Student Grade Report ===");
            writer.WriteLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine();

            foreach (var student in students)
            {
                var grade = student.GetGrade();
                writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {grade}");
            }

            writer.WriteLine();
            writer.WriteLine($"Total Students: {students.Count}");
            
            // Calculate statistics
            var averageScore = students.Average(s => s.Score);
            var highestScore = students.Max(s => s.Score);
            var lowestScore = students.Min(s => s.Score);
            
            writer.WriteLine($"Average Score: {averageScore:F1}");
            writer.WriteLine($"Highest Score: {highestScore}");
            writer.WriteLine($"Lowest Score: {lowestScore}");
        }
    }
} 