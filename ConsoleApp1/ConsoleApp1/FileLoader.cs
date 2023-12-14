    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.IO;
    using ConsoleApp1;

namespace ConsoleApp1
{
    public class FileLoader
    {
        public static List<Student> LoadStudentsFromFile(string fileName)
        {
            List<Student> students = new List<Student>();
            try
            {
                string[] lines = File.ReadAllLines(fileName);


                for (int i = 0; i < lines.Length; i++)
                {
                    string[] columns = lines[i].Split(',');


                    Student student = new Student(
                        int.Parse(columns[0]),
                        columns[1]

                    );

                    students.Add(student);
                }
            }
            catch (Exception fileError)
            {
                Console.WriteLine("Problem with the file");
                Console.WriteLine(fileError.Message);
            }
            return students;
        }
        public static void SaveStudentsToFile(string fileName, List<Student> _students)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    foreach (Student student in _students)
                    {
                        writer.WriteLine($"{student.Id}, {student.Name}");
                    }
                }

            }
            catch (Exception fileError)
            {
                Console.WriteLine("Problem saving the file");
                Console.WriteLine(fileError.Message);
            }
        }
    } }