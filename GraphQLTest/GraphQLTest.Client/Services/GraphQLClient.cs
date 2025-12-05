using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GraphQLTest.Models;

namespace GraphQLTest.Client.Services;

public class GraphQLClient(HttpClient _httpClient)
{
    private readonly string _graphqlEndpoint = "graphql";

    public async Task<GraphQLResponse<TData>> SendQueryAsync<TData>(string query, object? variables = null)
    {
        var request = new
        {
            query = query,
            variables = variables
        };

        var response = await _httpClient.PostAsJsonAsync(_graphqlEndpoint, request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GraphQLResponse<TData>>();
        return result ?? throw new Exception("Failed to deserialize GraphQL response");
    }

    public async Task<List<Student>> GetStudentsAsync()
    {
        var query = @"
            query {
                students {
                    id
                    name
                    address
                    age
                    phoneNo
                }
            }";

        var response = await SendQueryAsync<GetStudentsData>(query);
        return response.Data?.Students ?? new List<Student>();
    }

    public async Task<Student?> GetStudentAsync(int id)
    {
        var query = @"
            query($id: Int!) {
                student(id: $id) {
                    id
                    name
                    address
                    age
                    phoneNo
                }
            }";

        var variables = new { id };
        var response = await SendQueryAsync<GetStudentData>(query, variables);
        return response.Data?.Student;
    }

    public async Task<Student?> AddStudentAsync(string name, string address, int age, string phoneNo)
    {
        var query = @"
            mutation($name: String!, $address: String!, $age: Int!, $phoneNo: String!) {
                addStudent(name: $name, address: $address, age: $age, phoneNo: $phoneNo) {
                    id
                    name
                    address
                    age
                    phoneNo
                }
            }";

        var variables = new { name, address, age, phoneNo };
        var response = await SendQueryAsync<AddStudentData>(query, variables);
        return response.Data?.AddStudent;
    }

    public async Task<Student?> UpdateStudentAsync(int id, string name, string address, int age, string phoneNo)
    {
        var query = @"
            mutation($id: Int!, $name: String!, $address: String!, $age: Int!, $phoneNo: String!) {
                updateStudent(id: $id, name: $name, address: $address, age: $age, phoneNo: $phoneNo) {
                    id
                    name
                    address
                    age
                    phoneNo
                }
            }";

        var variables = new { id, name, address, age, phoneNo };
        var response = await SendQueryAsync<UpdateStudentData>(query, variables);
        return response.Data?.UpdateStudent;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var query = @"
            mutation($id: Int!) {
                deleteStudent(id: $id)
            }";

        var variables = new { id };
        var response = await SendQueryAsync<DeleteStudentData>(query, variables);
        return response.Data?.DeleteStudent ?? false;
    }
}

public class GraphQLResponse<TData>
{
    [JsonPropertyName("data")]
    public TData? Data { get; set; }

    [JsonPropertyName("errors")]
    public List<GraphQLError>? Errors { get; set; }

    public bool HasErrors => Errors != null && Errors.Count > 0;
}

public class GraphQLError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("extensions")]
    public Dictionary<string, object>? Extensions { get; set; }
}

public class GetStudentsData
{
    [JsonPropertyName("students")]
    public List<Student>? Students { get; set; }
}

public class GetStudentData
{
    [JsonPropertyName("student")]
    public Student? Student { get; set; }
}

public class AddStudentData
{
    [JsonPropertyName("addStudent")]
    public Student? AddStudent { get; set; }
}

public class UpdateStudentData
{
    [JsonPropertyName("updateStudent")]
    public Student? UpdateStudent { get; set; }
}

public class DeleteStudentData
{
    [JsonPropertyName("deleteStudent")]
    public bool DeleteStudent { get; set; }
}
