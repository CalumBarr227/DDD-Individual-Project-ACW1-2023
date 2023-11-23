// See https://aka.ms/new-console-template for more information
using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.IO;
Console.WriteLine("Hello, World!");


//string input;
//bool wrongInput = false;
string fileName = "students.txt";
List<Student> _students = FileLoader.LoadStudentsFromFile(fileName);
string input;

while (true)
{
    Console.WriteLine("Who are you?");
    Console.WriteLine("1. Student");
    Console.WriteLine("2. Personal Supervisor");
    Console.WriteLine("3 Senior Tutor");
    Console.WriteLine("4 Exit");
    Console.WriteLine("");
    input = Console.ReadLine();
    bool studentInFile = false;

    if (input == "Student" || input == "student" || input == "1")
    {
        foreach (Student student in _students)
        {
            Console.WriteLine($"ID: {student.Id}, Name: {student.Name}");

        }

        Console.WriteLine("Select an ID number or Student Name");
        input = Console.ReadLine();

        foreach (Student student in _students)
        {
            if (input == student.Id.ToString() || input == student.Name)
            {
                Console.WriteLine($"Selected student: ID: {student.Id}, Name: {student.Name}");
                studentInFile = true;
                break;
            }
        }
        if(!studentInFile)
        {
            Console.WriteLine("Add student");
            Console.Write("Enter ID");
            int newID = int.Parse(Console.ReadLine());
            Console.Write("Enter Name");
            string newName = Console.ReadLine();
            Student newStudent = new Student { newName };
            _students.Add(newStudent);

            Console.WriteLine($"New student added: ID: {newStudent.Id}, Name: {newStudent.Name}");
        }
    }

    else if (input == "Personal Supervisor" || input == "personal supervisior" || input == "2")
    {
        Console.WriteLine("you are a personal supervisior");

    }
    else if (input == "Senior Tutor" || input == "senior tutor" || input == "3")
    {
        Console.WriteLine("you are a senior tutor");

    }
    else if (input == "Exit" || input == "exit" || input == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid input, please ensure you're entering either the number or name");
    }
}



//Student test2 = new Student("Calum");
//PersonalSupervisor test = new PersonalSupervisor("Warren");
//test2.BookMeeting(test);
//test2.DisplayBookedMeetings();
//test.BookMeeting(test2);
//test.DisplayBookedMeetings();
//Console.ReadLine();
