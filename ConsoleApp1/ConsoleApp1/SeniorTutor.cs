using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SeniorTutor : Person
    {
        public SeniorTutor(string pName) : base(pName)
        {

        }

        public List<Student> _students { get; set; }
    }
}
