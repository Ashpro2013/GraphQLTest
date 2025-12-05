using GraphQLTest.Models;
using GraphQLTest.Services;

namespace GraphQLTest.GraphQL;

public class Query
{
    public async Task<IEnumerable<Student>> GetStudents([Service] StudentRepository repository)
        => await repository.GetAllAsync();

    public async Task<Student?> GetStudent(int id, [Service] StudentRepository repository)
        => await repository.GetByIdAsync(id);
}

