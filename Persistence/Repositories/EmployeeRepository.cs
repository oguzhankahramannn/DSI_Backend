using DsiTelefonRehberiDDD.Data;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using DsiTelefonRehberiDDD.Application.Linq;

namespace DsiTelefonRehberiDDD.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees.ToListAsync();
    }

    public async Task<Employee> GetByIdAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        return employee ?? throw new Exception("Employee bulunamadı.");
    }

    public async Task CreateAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Employee>> GetByNameAsync(string name)
    {
        return await _context.Employees
            .Where(e => EF.Functions.Like(e.Name.ToLower(), $"%{name.ToLower()}%"))
            .ToListAsync();
    }

    public async Task<List<Employee>> GetBySurnameAsync(string surname)
    {
        return await _context.Employees
            .Where(e => EF.Functions.Like(e.Surname.ToLower(), $"%{surname.ToLower()}%"))
            .ToListAsync();
    }

    public async Task<List<Employee>> GetByEmailAsync(string email)
    {
        return await _context.Employees
            .Where(e => EF.Functions.Like(e.Email.ToLower(), $"%{email.ToLower()}%"))
            .ToListAsync();
    }

    public async Task<List<Employee>> GetByPhoneAsync(string phoneNumber)
    {
        return await _context.Employees
            .Where(e => EF.Functions.Like(e.PhoneNumber.ToLower(), $"%{phoneNumber.ToLower()}%"))
            .ToListAsync();
    }

    public async Task<List<Employee>> GetByDepartmentIdAsync(int departmentId)
    {
        return await _context.Employees
            .Where(e => e.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<List<Employee>> SearchDynamicAsync(string propertyName, string value)
    {
        var parameter = Expression.Parameter(typeof(Employee), "e");
        var property = Expression.Property(parameter, propertyName);
        var propertyType = property.Type;

        Expression? body = null;

        if (propertyType == typeof(string))
        {
            var method = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            body = Expression.Call(property, method!, Expression.Constant(value));
        }
        else if (propertyType == typeof(int) && int.TryParse(value, out int intVal))
        {
            body = Expression.Equal(property, Expression.Constant(intVal));
        }
        else if (propertyType == typeof(DateTime) && DateTime.TryParse(value, out DateTime dtVal))
        {
            body = Expression.Equal(property, Expression.Constant(dtVal));
        }
        else
        {
            throw new NotSupportedException($"Property type {propertyType} is not supported.");
        }

        var lambda = Expression.Lambda<Func<Employee, bool>>(body!, parameter);
        return await _context.Employees.Where(lambda).ToListAsync();
    }

    // Dinamik FGetEntityExpression destekli LINQ filtreleme
    public async Task<List<Employee>> SearchWithFilterAsync(FGetEntityExpression filter)
    {
        var query = _context.Employees.AsQueryable();
        query = query.ApplySearch(filter); // LINQ filtreleme burada
        return await query.ToListAsync();
    }
    public async Task<List<Employee>> SearchDynamicAsync(FGetEntityExpression filter)
    {
        var query = _context.Employees.AsQueryable();
        query = query.ApplySearch(filter); // ExpressionBuilder kullanımı
        return await query.ToListAsync();
    }



}
