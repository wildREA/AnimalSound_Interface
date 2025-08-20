using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSound_Interface
{
    internal class Dog : IAnimal
    {
        public string MakeSound()
        {
            return "Woof";
        }
    }
}
