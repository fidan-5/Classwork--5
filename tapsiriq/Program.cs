using System.Xml.Linq;

namespace CompanyManagement
{
    class Program
    {
        static void Main()
        {
            Developer developer = new Developer
            {
                Name = "Namiq",
                Position = "Backend Developer",
                BaseSalary = 4000,
                ProjectCount = 3
            };
            Manager manager = new Manager
            {
                Name="Akif",
                Position="Project Manager",
                BaseSalary = 5000,
                TeamSize = 5
            };

            Intern intern = new Intern
            {
                Name = "Ali",
                Position = "Intern",
                BaseSalary = 800
            };


            developer.Work();
            developer.ShowReport();
            Console.WriteLine($"{developer.Name}'s salary: {developer.CalculateSalary()} AZN");

            Console.WriteLine();

            manager.Work();
            manager.ShowReport();
            Console.WriteLine($"{manager.Name}'s salary: {manager.CalculateSalary()} AZN");

            Console.WriteLine(); 
     
            intern.Work();
            intern.ShowReport();
            Console.WriteLine($"{intern.Name}'s salary: {intern.CalculateSalary()} AZN");
        }    
    }
}