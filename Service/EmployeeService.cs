using Microsoft.EntityFrameworkCore;
using MVCcrudWithEntity.Models;
namespace MVCcrudWithEntity.Service;
public class EmployeeService:IEmployeeService
    {
     private readonly AppdbContextRepository context;
            public EmployeeService(AppdbContextRepository context)
            {
                this.context = context;
            }
            public Employee Add(Employee employee)
            {
                context.Employee.Add(employee);
                context.SaveChanges();
                return employee;
            }
            // public Employee? Delete(int Id)
            // {
            //     Employee? employee = context.Employee.Find(Id);
            //     if (employee != null)
            //     {
            //         context.Employee.Remove(employee);
            //         context.SaveChanges();
            //     }
            //     return employee;
            // }
        public IEnumerable<Department> GetAllDepartment()
        {
            return context.Department;
        }
        public IEnumerable<Employee> GetAllEmployee()
            {
                // return context.Employee.Include<Employee>("Department");
                return context.Employee.Include((d) => d.Department);
            }
        public Employee? GetEmployee(int Id)
            {
            //context.Employee.Find(Id);
            Employee e= context.Employee.Include(e => e.Department).FirstOrDefault(m => m.Id == Id);

                return e;
            }

    public Employee Update(Employee employeeChanges)
    {
        context.Entry(employeeChanges).State = EntityState.Detached;

        context.Update(employeeChanges);
        context.SaveChanges();
        // throw new NotImplementedException();
        return employeeChanges;
    }
    // public Employee Update(Employee employeeChanges)
    //     {

    //         context.Entry(employeeChanges).State = EntityState.Modified;
    //          context.Update(employeeChanges);
    //         context.SaveChanges();
    //         return employeeChanges;
    //     }

}

