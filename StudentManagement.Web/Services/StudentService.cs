using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Data;
using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public class StudentService : IStudentService
{
    private readonly StudentDbContext _context;

    public StudentService(StudentDbContext context)
    {
        _context = context;
    }


    public async Task AddStudentAsync(Student student)
    {
        student.Name = student.Name.Trim();
        student.Email = student.Email.Trim();
        student.RegisteredOn = DateTime.UtcNow;

        _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<Student>> GetStudentsAsync(string? search, string? sort, int page, int pageSize)
    {
        IQueryable<Student> query = _context.Students
            .Include(s => s.Course)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(s => s.Name.Contains(search)
                                  || s.Email.Contains(search)
                                  || s.Course!.Name.Contains(search));
        }

        IOrderedQueryable<Student> ordered = sort switch
        {
            "name_desc"   => query.OrderByDescending(s => s.Name),
            "age"         => query.OrderBy(s => s.Age),
            "age_desc"    => query.OrderByDescending(s => s.Age),
            "course"      => query.OrderBy(s => s.Course!.Name),
            "course_desc" => query.OrderByDescending(s => s.Course!.Name),
            "fees"        => query.OrderBy(s => s.Course!.Fee),
            "fees_desc"   => query.OrderByDescending(s => s.Course!.Fee),
            "id"          => query.OrderBy(s => s.StudentId),
            "id_desc"     => query.OrderByDescending(s => s.StudentId),
            _             => query.OrderBy(s => s.Name)
        };
        ordered = ordered.ThenBy(s => s.StudentId);

        int total = await query.CountAsync();
        int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Student>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Course)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentId == id);
    }

    public async Task<bool> UpdateStudentAsync(Student student)
    {
        var existing = await _context.Students.FindAsync(student.StudentId);
        if (existing == null) return false;

        existing.Name = student.Name.Trim();
        existing.Age = student.Age;
        existing.Email = student.Email.Trim();
        existing.CourseId = student.CourseId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string? Error)> DeleteStudentAsync(int id)
    {
        var existing = await _context.Students.FindAsync(id);
        if (existing == null) return (false, "Student not found.");

        if (await _context.Payments.AnyAsync(p => p.StudentId == id))
            return (false, "This student has payment records. Delete the payments first.");

        _context.Students.Remove(existing);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        email = email.Trim();
        return await _context.Students
            .AnyAsync(s => s.Email == email && (excludeId == null || s.StudentId != excludeId));
    }
}