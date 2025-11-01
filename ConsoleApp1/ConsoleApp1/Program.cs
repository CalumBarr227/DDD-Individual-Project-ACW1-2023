// See https://aka.ms/new-console-template for more information
using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.IO;

Console.WriteLine("Hello, World!");


string fileName = "students.txt";
List<Student> _students = FileLoader.LoadStudentsFromFile(fileName);
List<Student> _status = new List<Student>();
bool mainLoop = false;
string studentName1;
Student test2 = new Student(1, "Calum");

PersonalSupervisor test3 = new PersonalSupervisor("Warren");

while (!mainLoop)
{
    Console.WriteLine("Enter your role");
    Console.WriteLine("1. Student");
    Console.WriteLine("2. Personal Supervisor");
    Console.WriteLine("3. Senior Tutor");
    Console.WriteLine("4. Exit");

    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            Console.WriteLine("Are your details recorded on the file? Reply yes or no");
            foreach (Student student in _students)
            {
                Console.WriteLine($"ID: {student.Id}, Name: {student.Name}");
            }
            string recordedInput = Console.ReadLine().ToLower();
            if (recordedInput == "yes")
            {
                Console.WriteLine("enter your name");
                studentName1 = Console.ReadLine();
                Student student = new Student(1, studentName1);
                Console.WriteLine("You are " + studentName1);
                bool studentLoop = false;
                while (!studentLoop)
                {
                    Console.WriteLine("What would you like to do?");
                    Console.WriteLine("1. Book a meeting with your personal supervisor");
                    Console.WriteLine("2. Display meetings with your personal supervisor");
                    Console.WriteLine("3. Write a status");
                    Console.WriteLine("4. Exit");

                    string bookMeetingPersonalSupervisorName;
                    string studentChoice = Console.ReadLine();
                    switch (studentChoice)
                    {
                        case "1":
                            Console.WriteLine("Enter your personal supervisors name so you can book a meeting");
                            bookMeetingPersonalSupervisorName = Console.ReadLine().ToUpper();
                            PersonalSupervisor personalsupervisor = new PersonalSupervisor(bookMeetingPersonalSupervisorName);
                            student.BookMeeting(personalsupervisor);
                            break;
                        case "2":
                            student.DisplayBookedMeetings();
                            break;
                        case "3":
                            student.StudentStatus();
                            break;
                        case "4":
                            studentLoop = true;
                            break;
                    }
                }

            }
            
            else if (recordedInput == "no")
            {
                Console.WriteLine("Enter ID");
                string studentID = Console.ReadLine();
                Console.WriteLine("Enter name");
                string studentName = Console.ReadLine();

                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    writer.WriteLine($"{studentID},{studentName}");
                }
                Console.WriteLine($"ID: {studentID}, Student: {studentName}, is added");
                Console.WriteLine($"You are {studentName}");

            }
            else
            {
                Console.WriteLine("invalid choice");
            }
            break;
        case "2":
            bool personalSupervisorLoop = false;
            Console.WriteLine("Enter your name");
            string personalSupervisorName = Console.ReadLine().ToUpper();
            Console.WriteLine($"Welcome! {personalSupervisorName}");
            PersonalSupervisor test = new PersonalSupervisor(personalSupervisorName);
            while (!personalSupervisorLoop)
            {
                Console.WriteLine("What would you like to do?");
                Console.WriteLine("1. Book a meeting with a student");
                Console.WriteLine("2. Display meetings with students");
                Console.WriteLine("3. Review status of student");
                Console.WriteLine("4. Exit");
               
                string bookMeetingStudentName;
                string ptChoice = Console.ReadLine();
                switch (ptChoice)
                {
                    case "1":
                        Console.WriteLine("Enter the students name you would like to book a meeting with");
                        bookMeetingStudentName = Console.ReadLine().ToUpper();
                        Student student = new Student(1, bookMeetingStudentName);
                        test.BookMeeting(student);
                        break;
                    case "2":
                        test.DisplayBookedMeetings();
                        break;
                    case "3":
                        test3.DisplayStatus(test2);
                        Console.WriteLine(" enter students name to view their status");
                        string studentStatus = Console.ReadLine();
                        Student status = new Student(1, studentStatus);
                        status.Status = (" Hello, I am doing okay!");
                        test.DisplayStatus(status);
                        break;
                    case "4":
                        personalSupervisorLoop = true;
                        break;
                }
            }
            
            break;
        case "3":
            bool seniorTutorLoop = false;
            Console.WriteLine("Enter name");
            string seniorTutorName = Console.ReadLine();
            SeniorTutor tutor = new SeniorTutor(seniorTutorName);
            while(!seniorTutorLoop)
            {
                Console.WriteLine("What would you like to do?");
                Console.WriteLine("1. Review status of student");
                Console.WriteLine("2. Exit");

                string stChoice = Console.ReadLine();
                switch (stChoice)
                {
                    case "1":
                        test3.DisplayStatus(test2);
                        Console.WriteLine("enter students name to view their status");
                        string studentStatus = Console.ReadLine();
                        Student status = new Student(1, studentStatus);
                        status.Status = (" Hello, I am doing okay!");
                        test3.DisplayStatus(status);
                        break;
                    case "2":
                        seniorTutorLoop = true;
                        break;
                }
            }
            break;
        case "4":
            mainLoop = true;
            break;
        default:
            Console.WriteLine("invalid input");
            break;
            ////Student test2 = new Student("Calum");
            ////PersonalSupervisor test = new PersonalSupervisor("Warren");
            ////test2.BookMeeting(test);
            ////test2.DisplayBookedMeetings();
            ////test.BookMeeting(test2);
            ////test.DisplayBookedMeetings();
            ////Console.ReadLine();

    }
}