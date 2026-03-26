using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceTöö_Nr1
{
    public class Vehicle
    {
        public string Name;
        public int Speed;

        public virtual void Describe()
        {
            Console.WriteLine("This is a vehicle");
        }
    }
}
