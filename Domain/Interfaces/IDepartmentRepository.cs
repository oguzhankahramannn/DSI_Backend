using DsiTelefonRehberiDDD.Domain.Entities;

namespace DsiTelefonRehberiDDD.Domain.Interfaces;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department> GetByIdAsync(int id);
    Task CreateAsync(Department department);
    Task UpdateAsync(Department department);
    Task<bool> DeleteAsync(int id);
}
