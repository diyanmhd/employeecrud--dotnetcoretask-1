using employeecrud.Models;
using System.Collections.Generic;
using System.Linq;

namespace employeecrud.Services
{
    public class EmployeService : IEmployeService
    {
        private readonly List<Employee> _employees = new List<Employee>();

        public List<Employee> GetAll()
        {
            return _employees;
        }

        public Employee GetById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee employee)
        {
            _employees.Add(employee);
        }

        public void Update(Employee employee)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Salary = employee.Salary;
            }
        }

        public void Delete(int id)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == id);
            if (existing != null)
            {
                _employees.Remove(existing);
            }
        }
    }
}
