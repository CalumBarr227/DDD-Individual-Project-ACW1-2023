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
        private static void LoadFile()
        {

        }
        private static void SaveFile()
        {

        }
        //static List<Student> LoadingStudentsFromFile(string fileName)
        //{
        //    List<Students> _students = new List<Students>();
        //    try
        //    {
        //        string lines = File.ReadAllLines(fileName);
        //        for (int i = 1; i < lines.Length; i++)
        //        {
        //            string[] columns = lines[i].Split(',');


        //            Student student = new Student
        //            {
        //                Id = int.Parse(columns[0]),
        //                Name = columns[1]
        //            };

        //            _students.Add(student);
        //        }
        //    }
        //    catch(Exception fileError)
        //    {
        //        Console.WriteLine("Problem with the file");
        //    }
        //    return _students;

        //}
        public static List<Student> LoadStudentsFromFile(string fileName)
        {
            List<Student> students = new List<Student>();
            try
            {
                string[] lines = File.ReadAllLines(fileName);

                // Start from i = 1 to skip the header (assuming your file has a header)
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] columns = lines[i].Split(',');

                    // Assuming the columns are in order: id, name, status, password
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
    }
}
