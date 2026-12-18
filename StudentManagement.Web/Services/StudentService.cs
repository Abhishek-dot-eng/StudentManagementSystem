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

    public string GetWelcomeMessage() => "Welcome to Student Management System!";

    public async Task AddStudentAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<Student>> GetStudentsAsync(string? search, string? sort, int page, int pageSize)
    {
        IQueryable<Student> query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(s => s.Name.Contains(search)
                                  || s.Email.Contains(search)
                                  || s.Course.Contains(search));
        }

        IOrderedQueryable<Student> ordered = sort switch
        {
            "name_desc"   => query.OrderByDescending(s => s.Name),
            "age"         => query.OrderBy(s => s.Age),
            "age_desc"    => query.OrderByDescending(s => s.Age),
            "course"      => query.OrderBy(s => s.Course),
            "course_desc" => query.OrderByDescending(s => s.Course),
            "fees"        => query.OrderBy(s => s.Fees),
            "fees_desc"   => query.OrderByDescending(s => s.Fees),
            "id"          => query.OrderBy(s => s.StudentId),
            "id_desc"     => query.OrderByDescending(s => s.StudentId),
            _             => query.OrderBy(s => s.Name)
        };
        ordered = ordered.ThenBy(s => s.StudentId); // stable order for paging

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
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentId == id);
    }

    public async Task<bool> UpdateStudentAsync(Student student)
    {
        var existing = await _context.Students.FindAsync(student.StudentId);
        if (existing == null) return false;

        existing.Name = student.Name;
        existing.Age = student.Age;
        existing.Email = student.Email;
        existing.Course = student.Course;
        existing.Fees = student.Fees;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var existing = await _context.Students.FindAsync(id);
        if (existing == null) return false;

        _context.Students.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}