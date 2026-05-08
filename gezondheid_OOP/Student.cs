using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gezondheid_OOP
{
   class Student
    {
        public string Naam;
        public string Fruit;
        public string Sport;

        public string Uitslag_test()
        {
            return $"Naam van student is {Naam},{Naam} eet {Fruit} en sport {Sport} per week.";
        }
    }
}
