using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyManagement
{
    public class Developer:Employee, IReportable, IWorkable
    {
        public decimal ProjectCount {  get; set; }

        public Developer()
        {
            GiveBonus(ProjectCount * 200);
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + (ProjectCount * 200);
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Ad: {Name}");
            Console.WriteLine($"Vəzifə: {Position}");
            Console.WriteLine($"Ümumi maaş: {CalculateSalary()} AZN");
            Console.WriteLine($"Layihə sayı: {ProjectCount}");
            Console.WriteLine($"Bonus: {ProjectCount * 200}");
        }


        public void Work()
        {
            Console.WriteLine($"Developer {Name} started working on 3 projects.");
        }


        public void GenerateReport()
        {
            Console.WriteLine($"{Name} prepare a report on the project.");
        }



        public void ShowReport()
        {
            Console.WriteLine($"{Name} Completed 3 new modules.");
        }
    }
}
