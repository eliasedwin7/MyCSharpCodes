using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Employee
{
    internal class Utilites
    {
        public Double CalculateSalary(double basicSalary, double hra, double da, double tax)
        {
            double grossSalary = basicSalary + hra + da;
            double netSalary = grossSalary - tax;
            return netSalary;
        }
    }
}
