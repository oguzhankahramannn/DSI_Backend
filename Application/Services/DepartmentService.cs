using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Domain.Interfaces;

namespace DsiTelefonRehberiDDD.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return departments.Select(d => new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name
        }).ToList();
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var d = await _departmentRepository.GetByIdAsync(id);
        return new DepartmentDto
        {
            Id = d.Id,
            Name = d.Name
        };
    }

    public async Task<DepartmentDto> CreateAsync(DepartmentDto dto)
    {
        var entity = new Department
        {
            Name = dto.Name
        };

        await _departmentRepository.CreateAsync(entity);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<DepartmentDto> UpdateAsync(int id, DepartmentDto dto)
    {
        var entity = new Department
        {
            Id = id,
            Name = dto.Name
        };

        await _departmentRepository.UpdateAsync(entity);
        return dto;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _departmentRepository.DeleteAsync(id);
    }
}
