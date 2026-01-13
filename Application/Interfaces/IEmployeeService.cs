using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Application.Linq;




namespace DsiTelefonRehberiDDD.Application.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<EmployeeDto>> GetByNameAsync(string name);
    Task<List<EmployeeDto>> GetBySurnameAsync(string surname);
    Task<List<EmployeeDto>> GetByEmailAsync(string email);
    Task<List<EmployeeDto>> GetByPhoneAsync(string phoneNumber);
    Task<List<EmployeeDto>> GetByDepartmentIdAsync(int departmentId);
    Task<EmployeeDto> UpdateAsync(int id, EmployeeDto dto);
    Task<List<EmployeeDto>> SearchDynamicAsync(FGetEntityExpression filter);
   



    // 
    // Dinamik filtre
    Task<List<EmployeeDto>> SearchDynamicSafeAsync(string propertyName, string value);
}
