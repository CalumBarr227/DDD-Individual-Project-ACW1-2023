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

        public PersonalSupervisor(string pName) : base(pName)
        {

        }
    }
}
