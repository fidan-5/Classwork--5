using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyManagement
{
    public class Intern:Employee, IReportable, IWorkable
    {
        public override decimal CalculateSalary()
        {
            return BaseSalary;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Ad: {Name}");
            Console.WriteLine($"Vəzifə: {Position}");
            Console.WriteLine($"Ümumi maaş: {CalculateSalary()} AZN");
        }


        public void Work()
        {
            Console.WriteLine($"Intern {Name} is assisting the development team.");
        }


        public void GenerateReport()
        {
            Console.WriteLine($"Intern {Name} prepare a report about their practical activities.");
        }



        public void ShowReport()
        {
            Console.WriteLine($"Intern {Name} Learned basics of C#.");
        }
    }
}
