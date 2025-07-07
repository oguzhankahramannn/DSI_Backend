using DsiTelefonRehberiDDD.Domain.Entities;

namespace DsiTelefonRehberiDDD.Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee> GetByIdAsync(int id);
    Task CreateAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
}
