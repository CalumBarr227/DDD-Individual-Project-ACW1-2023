using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Student : Person
    {
        public int Id { get; set; }
        public static int nextID = 1;
        public string Status { get; set; }
        public string Password { get; set; }
        private List<Person> _meetings;
        public Student(int pID, string pName) : base(pName)//, //string pPassword*/) : base(pName)
        {
            Id = pID;
            this.Id = nextID;
            nextID++;
            //Password = pPassword;
            _meetings = new List<Person>();
        }
        
        public void BookMeeting(Person pPersonalSupervisor)
        {
            _meetings.Add(pPersonalSupervisor);
            Console.WriteLine($"You have booked a meeting to speak with your Personal Supervisor {pPersonalSupervisor.Name}.");
        }
        public void DisplayBookedMeetings()
        {
            foreach (PersonalSupervisor pPersonalSupervisor in _meetings)
            {
                Console.WriteLine($"You have a meeting booked with {pPersonalSupervisor.Name}");

            }

        }
        public void StudentStatus()
        {
            Console.WriteLine(Name + " Enter your status for this week");
            Status = Console.ReadLine();
        }


    }
}
