using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Employee
{
    internal class Employee
    {
        private int id;
        private string name;
        private double basicSalary;
        private double hra;
        private double da;
        private double tax;
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public double BasicSalary { get => basicSalary; set => basicSalary = value; }
        public double Hra { get => hra; set => hra = value; }
        public double Da { get => da; set => da = value; }
        public double Tax { get => tax; set => tax = value; }

        public Employee(int id, string name, double basicSalary, double hra, double da, double tax)
        {
            this.id = id;
            this.name = name;
            this.basicSalary = basicSalary;
            this.hra = hra;
            this.da = da;
            this.tax = tax;

        }
    }
}
