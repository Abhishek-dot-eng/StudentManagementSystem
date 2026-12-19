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
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.Fee).HasPrecision(18, 2);
                e.HasIndex(c => c.Name).IsUnique();

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Courses_Fee", "[Fee] >= 0");
                    t.HasCheckConstraint("CK_Courses_Duration", "[DurationInMonths] BETWEEN 1 AND 60");
                });
            });

            modelBuilder.Entity<Student>(e =>
            {
                e.HasOne(s => s.Course)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.Property(s => s.RegisteredOn).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(s => s.Email).IsUnique();

                e.ToTable(t => t.HasCheckConstraint("CK_Students_Age", "[Age] BETWEEN 5 AND 100"));
            });

            modelBuilder.Entity<Payment>(e =>
            {
                e.Property(p => p.Amount).HasPrecision(18, 2);
                e.Property(p => p.PaymentDate).HasColumnType("date");
                e.Property(p => p.Method).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.Notes).HasMaxLength(200);

                // Payment records are financial history: a student with payments cannot be deleted
                e.HasOne(p => p.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.ToTable(t => t.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0"));
            });
        }
    }
}