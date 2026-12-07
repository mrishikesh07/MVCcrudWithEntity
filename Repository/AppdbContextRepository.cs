using Microsoft.EntityFrameworkCore;
using MVCcrudWithEntity.Models;
public class AppdbContextRepository:DbContext
    {
        public AppdbContextRepository (DbContextOptions<AppdbContextRepository> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employee { get; set; }
        public DbSet<Department> Department { get; set; }
}