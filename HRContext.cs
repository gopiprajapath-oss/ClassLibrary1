using Microsoft.EntityFrameworkCore;

namespace ClassLibrary1
{
    public class HRContext : DbContext
    {
        public HRContext()
        {
                
        }
        public HRContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=.\sqlexpress;Initial Catalog=HR;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }

        public virtual DbSet<Dept> Departments { get; set; }

        public virtual DbSet<Emp> Employees { get; set; }

        public virtual DbSet<Skills> Skills { get; set; }

        public virtual DbSet<EmployeeSiklls> EmployeesSiklls { get; set; }
    }
}
