using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Application.Linq;

namespace DsiTelefonRehberiDDD.Domain.Interfaces;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department> GetByIdAsync(int id);
    Task CreateAsync(Department department);
    Task UpdateAsync(Department department);
    Task<bool> DeleteAsync(int id);
    Task<List<Department>> SearchDynamicAsync(FGetEntityExpression filter);
    //  Departman adını kısmi aramayla getiren metod
    Task<List<Department>> GetByNameAsync(string name);
    

}
