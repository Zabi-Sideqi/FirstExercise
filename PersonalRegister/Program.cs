

namespace PersonalRegister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            while (true)
            {
                Console.WriteLine("1. Add employee");
                Console.WriteLine("2. Show all employees");
                Console.WriteLine("3. Exit");

                string val = Console.ReadLine();

                if (val == "1")
                {
                    Console.Write("Skriv in namn: ");
                    string name = Console.ReadLine();

                    Console.Write("Skriv lön: ");
                    decimal salary = decimal.Parse(Console.ReadLine());

                    Employee employee = new Employee(name, salary);

                    employees.Add(employee);
                }

                else if (val == "2")
                {
                    foreach (Employee employee in employees)
                    {
                        Console.WriteLine($"Namn: {employee.Name}, Lön: {employee.Salary}");
                    }
                }

                else if (val == "3")
                {
                    break;
                }
            }
        }
    }

    internal class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public Employee(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }
    }
}



