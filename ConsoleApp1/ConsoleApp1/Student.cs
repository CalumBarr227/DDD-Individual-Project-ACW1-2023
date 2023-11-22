using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Student : Person
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public string Password { get; set; }
        public Student(int pID, string pName, string pStatus, string pPassword) : base(pName)
        {
            Id = pID;
            Status = pStatus;
            Password = pPassword;
        }


    }
}
