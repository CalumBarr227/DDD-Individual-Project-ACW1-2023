// See https://aka.ms/new-console-template for more information
using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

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

//while (true)
//{
//    Console.WriteLine("Who are you?");
//    Console.WriteLine("1. Student");
//    Console.WriteLine("2. Personal Supervisor");
//    Console.WriteLine("3 Senior Tutor");
//    Console.WriteLine("4 Exit");
//    Console.WriteLine("");
//    //bool studentInFile = false;
//    Console.WriteLine("Enter your choice 1-4");
//    input = Console.ReadLine();

//    //if (input == "1")
//    //{
//    //    foreach (Student student in _students)
//    //    {
//    //        Console.WriteLine($"ID: {student.Id}, Name: {student.Name}");

//    //    }
//    //    Console.WriteLine("Is your name on the file? Please enter y or n");
//    //    string inputTwo = Console.ReadLine();
//    //    if (inputTwo == "y")
//    //    {
//    //        Console.WriteLine("Select an ID number or Student Name");
//    //        foreach (Student student in _students)
//    //        {
//    //            if (inputTwo == student.Id.ToString() || inputTwo == student.Name)
//    //            {
//    //                Console.WriteLine($"Selected student: ID: {student.Id}, Name: {student.Name}");
//    //                //studentInFile = true;
//    //                break;
//    //            }
//    //        }
//    //    }
//    //    else if(inputTwo == "n")
//    //    {
//    //        string addData = Console.ReadLine();
//    //        try
//    //        {
//    //            using (StreamWriter writer = new StreamWriter(fileName))
//    //            {
//    //                writer.WriteLine(addData);
//    //            }
//    //            if (File.Exists(fileName))
//    //            {
//    //                using (StreamReader reader = new StreamReader(fileName))
//    //                {
//    //                    while (!reader.EndOfStream)
//    //                    {
//    //                        string line = reader.ReadLine();
//    //                        Console.WriteLine(line);
//    //                    }
//    //                }
//    //            }
//    //            Console.WriteLine($"added, {fileName} ");
//    //        }
//    //        catch(Exception ex)
//    //        {
//    //            Console.WriteLine(ex.GetType);
//    //        }
//    //    }
//    //    else
//    //    {
//    //        Console.WriteLine("Enter y or n");
//    //    }

//    switch (input)
//    {
//        case "1":
//            foreach (Student student in _students)
//            {
//                Console.WriteLine($"ID: {student.Id}, Name: {student.Name}");
//            }
//            Console.WriteLine("Are you on the list, y or n");
//            string inputTwo = Console.ReadLine();
//            switch(inputTwo)
//            {
//                case "y":
//                    Console.WriteLine("Enter either your ID or Name");
//                    string IdOrNameInput = Console.ReadLine();
//                    break;

//                case "n":

//            }
//    }


//    //foreach (Student student in _students)
//    //{
//    //    if (input == student.Id.ToString() || input == student.Name)
//    //    {
//    //        Console.WriteLine($"Selected student: ID: {student.Id}, Name: {student.Name}");
//    //        studentInFile = true;
//    //        break;
//    //    }
//    //}
//    //if(!studentInFile)
//    //{
//    //    Console.WriteLine("Add student");
//    //    Console.Write("Enter ID");
//    //    int newID = int.Parse(Console.ReadLine());
//    //    Console.Write("Enter Name");
//    //    string newName = Console.ReadLine();
//    //    Student newStudent = new Student { newName };
//    //    _students.Add(newStudent);

//    //    Console.WriteLine($"New student added: ID: {newStudent.Id}, Name: {newStudent.Name}");
//    //}
////}

////    else if (input == "Personal Supervisor" || input == "personal supervisior" || input == "2")
////    {
////        Console.WriteLine("you are a personal supervisior");

////    }
////    else if (input == "Senior Tutor" || input == "senior tutor" || input == "3")
////    {
////        Console.WriteLine("you are a senior tutor");

////    }
////    else if (input == "Exit" || input == "exit" || input == "4")
////    {
////        break;
////    }
////    else
////    {
////        Console.WriteLine("Invalid input, please ensure you're entering either the number or name");
////    }
////}



////Student test2 = new Student("Calum");
////PersonalSupervisor test = new PersonalSupervisor("Warren");
////test2.BookMeeting(test);
////test2.DisplayBookedMeetings();
////test.BookMeeting(test2);
////test.DisplayBookedMeetings();
////Console.ReadLine();
