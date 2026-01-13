using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Domain.Interfaces;
using AutoMapper;
using DsiTelefonRehberiDDD.Application.Linq;

namespace DsiTelefonRehberiDDD.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IMapper _mapper;
    public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
    {
        _employeeRepository = employeeRepository;
        _mapper = mapper;
    }
    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var entities = await _employeeRepository.GetAllAsync();
        return _mapper.Map<List<EmployeeDto>>(entities);
    }
    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        var entity = await _employeeRepository.GetByIdAsync(id);
        return _mapper.Map<EmployeeDto>(entity);
    }
    public async Task<EmployeeDto> CreateAsync(EmployeeDto dto)
    {
        var entity = _mapper.Map<Employee>(dto);
        await _employeeRepository.CreateAsync(entity);
        return _mapper.Map<EmployeeDto>(entity);
    }
    public async Task<EmployeeDto> UpdateAsync(int id, EmployeeDto dto)
    {
        var entity = await _employeeRepository.GetByIdAsync(id);
        _mapper.Map(dto, entity);
        await _employeeRepository.UpdateAsync(entity);
        return _mapper.Map<EmployeeDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
    }
    public async Task<List<EmployeeDto>> GetByNameAsync(string name)
    {
        var result = await _employeeRepository.GetByNameAsync(name);
        return _mapper.Map<List<EmployeeDto>>(result);
    }
    public async Task<List<EmployeeDto>> GetBySurnameAsync(string surname)
    {
        var result = await _employeeRepository.GetBySurnameAsync(surname);
        return _mapper.Map<List<EmployeeDto>>(result);
    }

    public async Task<List<EmployeeDto>> GetByEmailAsync(string email)
    {
        var result = await _employeeRepository.GetByEmailAsync(email);
        return _mapper.Map<List<EmployeeDto>>(result);
    }
    public async Task<List<EmployeeDto>> GetByPhoneAsync(string phone)
    {
        var result = await _employeeRepository.GetByPhoneAsync(phone);
        return _mapper.Map<List<EmployeeDto>>(result);
    }

    public async Task<List<EmployeeDto>> GetByDepartmentIdAsync(int departmentId)
    {
        var result = await _employeeRepository.GetByDepartmentIdAsync(departmentId);
        return _mapper.Map<List<EmployeeDto>>(result);
    }
    public async Task<List<EmployeeDto>> SearchDynamicSafeAsync(string propertyName, string value)
    {
        var filter = new FGetEntityExpression();

        filter.AddSearchExpression(
            propName: propertyName,
            op: ESearchOperator.FullLike,
            value1: value
        );

        var result = await _employeeRepository.SearchDynamicAsync(filter);
        return _mapper.Map<List<EmployeeDto>>(result);
    }
    public async Task<List<EmployeeDto>> SearchDynamicAsync(FGetEntityExpression filter)
    {
        var result = await _employeeRepository.SearchDynamicAsync(filter);
        return _mapper.Map<List<EmployeeDto>>(result);
    }
}
