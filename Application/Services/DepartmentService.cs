using AutoMapper;
using DsiTelefonRehberiDDD.Application.Interfaces;
using DsiTelefonRehberiDDD.Application.Linq;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Domain.Interfaces;
using DsiTelefonRehberiDDD.Dtos;

namespace DsiTelefonRehberiDDD.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IMapper _mapper;

    public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
    {
        _departmentRepository = departmentRepository;
        _mapper = mapper;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<DepartmentDto> CreateAsync(DepartmentDto dto)
    {
        var entity = _mapper.Map<Department>(dto);
        await _departmentRepository.CreateAsync(entity);
        return _mapper.Map<DepartmentDto>(entity);
    }

    public async Task<DepartmentDto> UpdateAsync(int id, DepartmentDto dto)
    {
        var existing = await _departmentRepository.GetByIdAsync(id);
        _mapper.Map(dto, existing);
        await _departmentRepository.UpdateAsync(existing);
        return _mapper.Map<DepartmentDto>(existing);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _departmentRepository.DeleteAsync(id);
    }

    public async Task<List<DepartmentDto>> GetByNameAsync(string name)
    {
        var matched = await _departmentRepository.GetByNameAsync(name);
        return _mapper.Map<List<DepartmentDto>>(matched);
    }

    // LINQ destekli güçlü filtreleme (çoklu filtreleri FSearchExpression ile oluşturulabilir)
    public async Task<List<DepartmentDto>> SearchDynamicAsync(FGetEntityExpression filter)
    {
        var result = await _departmentRepository.SearchDynamicAsync(filter);
        return _mapper.Map<List<DepartmentDto>>(result);
    }

    // Tek alan üzerinden pratik FullLike arama
    public async Task<List<DepartmentDto>> SearchDynamicSafeAsync(string propertyName, string value)
    {
        var filter = new FGetEntityExpression();
        filter.AddSearchExpression(
            propName: propertyName,
            op: ESearchOperator.FullLike,
            value1: value
        );

        var result = await _departmentRepository.SearchDynamicAsync(filter);
        return _mapper.Map<List<DepartmentDto>>(result);
    }
}
