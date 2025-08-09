using DI_Task.Models;
using DI_Task.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DI_Task.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employee;
        public EmployeeService()
        {
            _employee = new List<Employee>
            {
                new Employee { Id = 1, Name = "Shameela", Department = "IT", Salary = 80000 },
                new Employee { Id = 2, Name = "John", Department = "HR", Salary = 60000 },
                new Employee { Id = 3, Name = "Alice", Department = "Finance", Salary = 70000 }
            };
        }
        public List<Employee> GetAllEmployees()
        {
            return _employee;

        }
        public Employee GetEmployeeById(int id)
        {
            return _employee.FirstOrDefault(e => e.Id == id);
        }
        public void AddEmployee(Employee employee)
        {
            _employee.Add(employee);
        }
        public void DeleteEmployee(int id)
        {
            var emp = _employee.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                _employee.Remove(emp);
            }
        }
        public void UpdateEmployee(int id, Employee employee)
        {
            var emp = _employee.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                emp.Name = employee.Name;
                emp.Department = employee.Department;
                emp.Salary = employee.Salary;
            }
        }
    }
}
