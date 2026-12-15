namespace Personalregister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> staffList = new List<Person>();

            Console.WriteLine("Uppgift: Personalregister");
            Console.WriteLine("Välkommen till personalregistret");

            AddPersonToStaffList(staffList);
            PrintStaffList(staffList);


            Console.ReadLine();

        }


        public static void AddPersonToStaffList(List<Person> staffList)
        {
           
            bool keepAdding = true;
            bool firstTime = staffList.Count == 0;

            do
            {

                if (firstTime) {
                   Console.WriteLine("Tryck enter om du vill lägga till en ny person, annars skriv nej.");
                   string answer = Console.ReadLine();
              
                    if (answer.ToLower() == "nej")
                    {
                        keepAdding = false;
                        break;
                    }

                }

                Console.Write(" Namn: ");
                string name = Console.ReadLine();

                Console.Write(" Ange lön: ");
                string salaryInput = Console.ReadLine();

                // failsafe ifall användaren skriver in bokstäver istället för siffror
                double.TryParse(salaryInput, out double salary);

                Person employee = new Person { name = name, salary = salary };
                staffList.Add(employee);

      
            }
            while (keepAdding);

        }

        public static void PrintStaffList(List<Person> staffList)
        {
            foreach (Person employee in staffList)
            {
                Console.WriteLine($"Namn: {employee.name}, Lön: {employee.salary}");
            }
        }
    }

    class Person
    {
            public string? name;
       
            public double salary;
    }

    class Employees
    {
            private Person[] employees;
            public Employees(Person[] employees)
            {
                this.employees = employees;
            }
    }





  
}
