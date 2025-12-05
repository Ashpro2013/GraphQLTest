using GraphQLTest.Data;
using GraphQLTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLTest.Services;

public class StudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Student>> GetAllAsync() => await _context.Students.ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) => await _context.Students.FindAsync(id);

    public async Task<Student> AddAsync(string name, string address, int age, string phoneNo)
    {
        var student = new Student
        {
            Name = name,
            Address = address,
            Age = age,
            PhoneNo = phoneNo
        };
        
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> UpdateAsync(int id, string name, string address, int age, string phoneNo)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return null;

        student.Name = name;
        student.Address = address;
        student.Age = age;
        student.PhoneNo = phoneNo;
        
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }
}

