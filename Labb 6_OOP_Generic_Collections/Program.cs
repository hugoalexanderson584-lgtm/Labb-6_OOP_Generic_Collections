namespace Labb_6_OOP_Generic_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // === Stack ===

            // skapar 5 anställda med varsitt namn, kön, Id och saldo som är alla olika
            var Employee1 = new Employee { Gender = "Female", Id = 1, Name = "Anna", Salary = 5000 };
            var Employee2 = new Employee { Gender = "Male", Id = 2, Name = "Johan", Salary = 4500 };
            var Employee3 = new Employee { Gender = "Male", Id = 3, Name = "Mikael", Salary = 6000 };
            var Employee4 = new Employee { Gender = "Female", Id = 4, Name = "Fiona", Salary = 5000 };
            var Employee5 = new Employee { Gender = "Female", Id = 5, Name = "Elvira", Salary = 4000 };

            // skapar en stack som kan innehålla Employee-objektet
            var Stack = new Stack<Employee>(); 

            // lägger in Employee-objektet i stacken
            Stack.Push(Employee1);
            Stack.Push(Employee2);
            Stack.Push(Employee3);
            Stack.Push(Employee4);
            Stack.Push(Employee5);

            // skriver ut alla anställda, men tar inte bort något eftersom det är en foreach-loop
            foreach (var Employee in Stack)
            {
                Console.WriteLine($"Gender: {Employee.Gender}, Id: {Employee.Id}, Name: {Employee.Name}, Salary: {Employee.Salary}");
                Console.WriteLine($"Antal objekt kvar i stacken: {Stack.Count}\n");
            }

            // skriver ut alla anställda men tar bort och returnerar den översta
            Console.WriteLine("---Hämtar med Pop:---\n");

            while(Stack.Count > 0)
            {
                var Employee = Stack.Pop();
                Console.WriteLine($"Gender: {Employee.Gender}, Id: {Employee.Id}, Name: {Employee.Name}, Salary: {Employee.Salary}");
                Console.WriteLine($"Antal objekt kvar i stacken: {Stack.Count}\n");
            }

            // Lägger tillbaka objekten efter att de tömts av Pop(); metoden
            Stack.Push(Employee1);
            Stack.Push(Employee2);
            Stack.Push(Employee3);
            Stack.Push(Employee4);
            Stack.Push(Employee5);

            // Visar det översta öbjektet utan att ta bort den, då blir det samma objekt två gånger.
            Console.WriteLine("---Hämtar med Peek:---\n");
 
            var Peek1 = Stack.Peek();
            Console.WriteLine($"Gender: {Peek1.Gender}, Id: {Peek1.Id}, Name: {Peek1.Name}, Salary: {Peek1.Salary}");
            Console.WriteLine($"Antal objekt kvar i stacken: {Stack.Count}\n");

            var Peek2 = Stack.Peek();
            Console.WriteLine($"Gender: {Peek2.Gender}, Id: {Peek2.Id}, Name: {Peek2.Name}, Salary: {Peek2.Salary}");
            Console.WriteLine($"Antal objekt kvar i stacken: {Stack.Count}\n");
            

            Console.WriteLine("---Kollar om objekt 3 finns i stacken:---\n");

            if (Stack.Contains(Employee3))
            {
                Console.WriteLine("Objekt 3 finns\n");
            }
            else
            {
                Console.WriteLine("Objekt 3 finns inte\n");
            }

            // === List ===
            // skapar en ny lista och lägger till 5 anställda
            List<Employee> Employees = new List<Employee>();

            Employees.Add(Employee1);
            Employees.Add(Employee2);
            Employees.Add(Employee3);
            Employees.Add(Employee4);
            Employees.Add(Employee5);

            // kollar om Employee2 finns i listan

            if (Employees.Contains(Employee2))
            {
                Console.WriteLine("Employee2 object exists in the list\n");
            }
            else
            {
                Console.WriteLine("Employee2 object does not exist in the list\n");
            }

            // Find returnerar det första objektet där "Male" är Gender med 'e'
            Console.WriteLine("---första Male i listan:---\n");

            var firstMale = Employees.Find(e => e.Gender == "Male");

            // skriver ut den första Male i listan med namn, id, kön och saldo
            if (firstMale != null)
            {
                Console.WriteLine($"Id: {firstMale.Id}, Gender: {firstMale.Gender}, Name: {firstMale.Name}, Salary: {firstMale.Salary}\n");
            }

            // FindAll returnerar ut alla objekt där "Male" är Gender med namn, id, kön och saldo
            Console.WriteLine("---hitta alla 'Male' listan:---\n");

            var allMales = Employees.FindAll(e => e.Gender == "Male");

            foreach (var Employee in allMales)
            {
                Console.WriteLine($"Id: {Employee.Id}, Gender: {Employee.Gender}, Name: {Employee.Name}, Salary: {Employee.Salary}\n");
            }
        }
    }
}
