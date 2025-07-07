using DsiTelefonRehberiDDD.Dtos;

namespace DsiTelefonRehberiDDD.Application.Interfaces;
public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto> GetByIdAsync(int id);
    Task<DepartmentDto> CreateAsync(DepartmentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<DepartmentDto> UpdateAsync(int id, DepartmentDto dto);
}
