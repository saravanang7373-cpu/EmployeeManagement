using EMRespository.Interface;
using EMRespository.Models;
using Microsoft.EntityFrameworkCore;

namespace EMRepository.Repository
{
    public class EmployeeRepository(AppDbContext appDbContext) : IEmployee
    {
        private readonly AppDbContext appDbContext = appDbContext;

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await appDbContext.Employees.ToListAsync();
        }
        public async Task<Employee?> GetEmployee(Guid Id)
        {
            return await appDbContext.Employees.FirstOrDefaultAsync(e => e.ID== Id);
        }

        public async Task AddEmployee(Employee employee)
        {
            employee.ID = Guid.NewGuid();
            await appDbContext.Employees.AddAsync(employee);
            await appDbContext.SaveChangesAsync();
        }
        public async Task UpdateEmployee(Employee employee)
        {
            var result = await appDbContext.Employees
                .FirstOrDefaultAsync(e => e.ID == employee.ID);

            if (result != null)
            {
                result.Name = employee.Name;
                result.Department = employee.Department;
                result.Email = employee.Email;
                result.DateofJoining = employee.DateofJoining;

                await appDbContext.SaveChangesAsync();


            }
        }
        public async Task DeleteEmployee(Guid id)
        {
            var result = await appDbContext.Employees
                .FirstOrDefaultAsync(e => e.ID == id);
            if (result != null)
            {
                appDbContext.Employees.Remove(result);
                await appDbContext.SaveChangesAsync();
            }
        }
    }
}