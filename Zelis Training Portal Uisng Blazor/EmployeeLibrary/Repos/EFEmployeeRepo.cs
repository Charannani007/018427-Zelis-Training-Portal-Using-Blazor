using EmployeeLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary.Repos
{
    public class EFEmployeeRepo : IEmployeeRepo
    {
        ZelisEmployeeDBContext ctx = new ZelisEmployeeDBContext();
        public async Task DeleteEmployeeAsync(int id)
        {
            Employee emp = await GetEmployeeAsync(id);
            try
            {
                ctx.Employees.Remove(emp);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await ctx.Employees.ToListAsync();
        }

        public async Task<Employee> GetEmployeeAsync(int id)
        {
            try
            {
                Employee emp = await (from c in ctx.Employees where c.EmpId == id select c).FirstAsync();
                if (emp == null)
                {
                    throw new EmployeeException("Employee Not Found");
                }
                return emp;
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }

        }

        public async Task NewEmployeeAsync(Employee employee)
        {
            try
            {
                await ctx.Employees.AddAsync(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }

        }

        public async Task UpdateEmployeeAsync(int id, Employee employee)
        {

            try
            {
                Employee emp = await GetEmployeeAsync(id);
                emp.EmpName = employee.EmpName;
                emp.Designation = employee.Designation;
                emp.Email = employee.Email;
                emp.Phone = employee.Phone;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }
    }
}
