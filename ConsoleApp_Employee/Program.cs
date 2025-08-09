namespace ConsoleApp_Employee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee(1, "John Doe", 50000, 10000, 5000, 2000);
            Utilites utilites = new Utilites();
            double netSalary = utilites.CalculateSalary(employee.BasicSalary, employee.Hra, employee.Da, employee.Tax);
            Console.WriteLine($"Employee ID: {employee.Id}");
            Console.WriteLine($"Employee Name: {employee.Name}");
            Console.WriteLine($"Net Salary: {netSalary}");
        }
    }
}