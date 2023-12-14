using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class PersonalSupervisor : Person
    {
        public List<string> _studentIds = new List<string>();
        private List<Person> _meetings;
        public PersonalSupervisor(string pName) : base(pName)
        {
            _meetings = new List<Person>();
        }
        public void BookMeeting(Person pStudent)
        {
            _meetings.Add(pStudent);
            Console.WriteLine($"You have booked a meeting to speak with your student {pStudent.Name}.");
        }
        public void DisplayBookedMeetings()
        {
            foreach (Student pStudent in _meetings)
            {
                Console.WriteLine($"You have a meeting booked with {pStudent.Name}");

            }

        }
        public void DisplayStatus(Student student)
        {
            Console.WriteLine(student.Name + "Has wrote a status" + student.Status);
        }
    }
}
