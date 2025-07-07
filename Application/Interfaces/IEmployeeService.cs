using DsiTelefonRehberiDDD.Dtos;

namespace DsiTelefonRehberiDDD.Application.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<EmployeeDto> UpdateAsync(int id, EmployeeDto dto);
}
