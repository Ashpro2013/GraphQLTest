using GraphQLTest.Models;
using GraphQLTest.Services;

namespace GraphQLTest.GraphQL;

public class Mutation
{
    public async Task<Student> AddStudent(string name, string address, int age, string phoneNo, [Service] StudentRepository repository)
        => await repository.AddAsync(name, address, age, phoneNo);

    public async Task<Student?> UpdateStudent(int id, string name, string address, int age, string phoneNo, [Service] StudentRepository repository)
        => await repository.UpdateAsync(id, name, address, age, phoneNo);

    public async Task<bool> DeleteStudent(int id, [Service] StudentRepository repository)
        => await repository.DeleteAsync(id);
}

