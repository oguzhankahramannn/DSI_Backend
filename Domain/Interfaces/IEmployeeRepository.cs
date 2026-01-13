using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Application.Linq;

namespace DsiTelefonRehberiDDD.Domain.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task CreateAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        // Dinamik filtreleme için LINQ bazlı yapı
        Task<List<Employee>> SearchDynamicAsync(FGetEntityExpression filter);
        // Diğer sabit filtreler
        Task<List<Employee>> GetByNameAsync(string name);
        Task<List<Employee>> GetBySurnameAsync(string surname);
        Task<List<Employee>> GetByEmailAsync(string email);
        Task<List<Employee>> GetByPhoneAsync(string phoneNumber);
        Task<List<Employee>> GetByDepartmentIdAsync(int departmentId);
    }
}
