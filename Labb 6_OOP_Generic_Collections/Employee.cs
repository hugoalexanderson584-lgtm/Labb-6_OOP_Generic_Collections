using System;
using System.Collections.Generic;
using System.Text;

namespace Labb_6_OOP_Generic_Collections
{
    internal class Employee //visar en anställd med namn, kön, id och saldo
    {
        public string Gender { get; set; } //egenskap för anställdas kön
        public int Id { get; set; } //egenskap för anställdas Id
        public string Name { get; set; } //egenskap för anställdas namn
        public int Salary { get; set; } //egenskap för anställdas saldo
    }
}
