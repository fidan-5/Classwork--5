using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyManagement
{
    public abstract class Employee
    {
        public string Name {  get; set; }
        public string Position {  get; set; }
        public decimal BaseSalary {  get; set; }



        public abstract decimal CalculateSalary();
        public abstract void DisplayInfo();


        public void GiveBonus(decimal amount)
        {
            BaseSalary += amount;
            
        }
    }
}
