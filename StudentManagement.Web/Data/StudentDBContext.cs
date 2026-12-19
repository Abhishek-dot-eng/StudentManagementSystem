using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;

namespace StudentManagement.Web.Data
{
    public class StudentDbContext : IdentityDbContext<ApplicationUser>
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // required: configures the Identity tables

            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.Fee).HasPrecision(18, 2);
                e.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Student>(e =>
            {
                e.HasOne(s => s.Course)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.Property(s => s.RegisteredOn).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Payment>(e =>
            {
                e.Property(p => p.Amount).HasPrecision(18, 2);
                e.Property(p => p.PaymentDate).HasColumnType("date");
                e.Property(p => p.Method).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.Notes).HasMaxLength(200);

                e.HasOne(p => p.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}