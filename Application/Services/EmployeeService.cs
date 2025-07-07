using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Domain.Interfaces;

namespace DsiTelefonRehberiDDD.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            Name = e.Name,
            Surname = e.Surname,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            DepartmentId = e.DepartmentId
        }).ToList();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id)
    {
        var e = await _employeeRepository.GetByIdAsync(id);
        return new EmployeeDto
        {
            Id = e.Id,
            Name = e.Name,
            Surname = e.Surname,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            DepartmentId = e.DepartmentId
        };
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeDto dto)
    {
        var entity = new Employee
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            DepartmentId = dto.DepartmentId
        };

        await _employeeRepository.CreateAsync(entity);

        dto.Id = entity.Id;
        return dto;
    }

    public async Task<EmployeeDto> UpdateAsync(int id, EmployeeDto dto)
    {
        var entity = new Employee
        {
            Id = id,
            Name = dto.Name,
            Surname = dto.Surname,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            DepartmentId = dto.DepartmentId
        };

        await _employeeRepository.UpdateAsync(entity);
        return dto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
    }
}
