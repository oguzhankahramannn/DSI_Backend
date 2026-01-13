using Microsoft.EntityFrameworkCore;
using DsiTelefonRehberiDDD.Domain.Entities;

namespace DsiTelefonRehberiDDD.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    public DbSet<User> Users { get; set; }


    public DbSet<Role> Roles { get; set; }



}
