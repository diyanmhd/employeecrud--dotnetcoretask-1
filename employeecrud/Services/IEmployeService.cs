using employeecrud.Models;
using System.Collections.Generic;

namespace employeecrud.Services
{
    public interface IEmployeService
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
