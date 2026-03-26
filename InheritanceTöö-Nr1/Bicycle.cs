using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace InheritanceTöö_Nr1
{
    class Bicycle : Vehicle
    {
        public override void Describe()
        {
            Console.WriteLine("This is a bicycle. Name: " + Name + ", Speed: " + Speed);
        }
    }
}
