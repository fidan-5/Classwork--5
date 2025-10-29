using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyManagement
{ 
    public interface IReportable
    {
        void GenerateReport();
        void ShowReport();
    }
   
}
