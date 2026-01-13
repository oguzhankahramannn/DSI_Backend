using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Application.Linq;

namespace DsiTelefonRehberiDDD.Application.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto> GetByIdAsync(int id);
    Task<DepartmentDto> CreateAsync(DepartmentDto dto);
    Task<DepartmentDto> UpdateAsync(int id, DepartmentDto dto);
    Task<bool> DeleteAsync(int id);
    //  Kısmi eşleşme
    Task<List<DepartmentDto>> GetByNameAsync(string name);
    Task<List<DepartmentDto>> SearchDynamicAsync(FGetEntityExpression filter);
    //  Dinamik arama
    Task<List<DepartmentDto>> SearchDynamicSafeAsync(string propertyName, string value);
   
}
