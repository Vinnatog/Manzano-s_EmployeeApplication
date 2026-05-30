using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeInterface;
using Manzano_s_EmployeeApplication;
namespace EmployeeNamespace
{
    public class PartTimeEmployee : IEmployee
    {
        private string first_Name;
        private string last_Name;
        private string department;
        private string job_Title;
        private double basic_Salary;

        public string FirstName { get => first_Name; set => first_Name = value; }
        public string LastName { get => last_Name; set => last_Name = value; }
        public string Department { get => department; set => department = value; }
        public string JobTitle { get => job_Title; set => job_Title = value; }
        public double BasicSalary { get => basic_Salary; set => basic_Salary = value; }
        public PartTimeEmployee(string FName, string LName, string dept, string job)
        {
            FirstName = FName;
            LastName = LName;
            Department = dept;
            JobTitle = job;
        }
        public void ComputeSalary(int hoursworked, double ratePerHour)
        {
            BasicSalary = hoursworked * ratePerHour;
        }
        public double GetSalary()
        {
            return BasicSalary;
        }
    }

}