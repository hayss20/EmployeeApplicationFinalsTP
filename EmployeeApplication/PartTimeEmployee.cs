using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    internal class PartTimeEmployee : IEmployee
    {
        private String first_name;
        private String last_name;
        private String department;
        private String job_title;
        private double basic_salary;

        public PartTimeEmployee(string Fname, string Lname, string dept, string job)
        {
            this.first_name = Fname;
            this.last_name = Lname;
            this.department = dept;
            this.job_title = job;

        }

        public string FirstName
        {
            get { return first_name; }
            set { first_name = value; }
        }
        public string LastName
        {
            get { return last_name; }
            set { last_name = value; }
        }
        public string Department
        {

            get { return department; }
            set { department = value; }

        }
        public string JobTitle
        {

            get { return job_title; }
            set { job_title = value; }

        }
        public double BasicSalary
        {
            get { return basic_salary; }
            set { basic_salary = value; }
        }

        public void computeSalary(int hoursWorked, double ratePerHour)
        {
            BasicSalary = hoursWorked * ratePerHour;
        }
        public double getSalary()
        {
            return BasicSalary;
        }

    }
}
