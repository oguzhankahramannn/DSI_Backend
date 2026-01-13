using DsiTelefonRehberiDDD.Data;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using DsiTelefonRehberiDDD.Application.Linq; // ApplySearch extension'ı için gerekli

namespace DsiTelefonRehberiDDD.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _dbContext;

    public DepartmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Department>> GetAllAsync()
    {
        return await _dbContext.Departments.ToListAsync();
    }

    public async Task<Department> GetByIdAsync(int id)
    {
        return await _dbContext.Departments.FindAsync(id)
            ?? throw new Exception("Department not found.");
    }

    public async Task CreateAsync(Department department)
    {
        await _dbContext.Departments.AddAsync(department);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Department department)
    {
        _dbContext.Departments.Update(department);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _dbContext.Departments.FindAsync(id);
        if (department == null) return false;

        _dbContext.Departments.Remove(department);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<Department>> GetByNameAsync(string name)
    {
        return await _dbContext.Departments
            .Where(d => EF.Functions.Like(d.Name.ToLower(), $"%{name.ToLower()}%"))
            .ToListAsync();
    }

    public async Task<List<Department>> SearchDynamicAsync(FGetEntityExpression filter)
    {
        return await _dbContext.Departments
            .AsQueryable()                      // IQueryable'a çeviriyoruz
            .ApplySearch(filter)                // ApplySearch extension metodu burada devreye girer
            .ToListAsync();
    }
    
}
