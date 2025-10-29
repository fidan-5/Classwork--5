using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyManagement
{
    public class Manager : Employee, IReportable, IWorkable
    {
        public int TeamSize {  get; set; }



        public override decimal CalculateSalary()
        {
            return BaseSalary + (TeamSize * 150);
        }


        public override void DisplayInfo()
        {
            Console.WriteLine($"Ad: {Name}");
            Console.WriteLine($"Vəzifə: {Position}");
            Console.WriteLine($"Ümumi maaş: {CalculateSalary()} AZN");
            Console.WriteLine($"Komanda üzvləri: {TeamSize}");
        }


        public void Work()
        {
            Console.WriteLine($"Manager {Name} managing 5 people.");
        }


        public void GenerateReport()
        {
            Console.WriteLine($"{Name} prepare a report on team activities.");
        }



        public void ShowReport()
        {
            Console.WriteLine($"{Name} Team performance improved by 20%.");
        }
    }
}
