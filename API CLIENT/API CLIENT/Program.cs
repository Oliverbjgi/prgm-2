using System.Text.Json;
using API_CLIENT;

HttpClient client = new();

client.BaseAddress = new Uri("https://swapi.py4e.com/api/");

HttpResponseMessage result = client.GetAsync("people/4").Result;

// Console.WriteLine((int)result.StatusCode);

string json = result.Content.ReadAsStringAsync().Result;

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};

People myPeople = JsonSerializer.Deserialize<People>(json, options);

Console.WriteLine(myPeople.height);
Console.WriteLine(myPeople.name);
Console.WriteLine(myPeople.mass);
Console.WriteLine(myPeople.gender);


Console.ReadLine();











/* 
HTTP
 Get
 Post
 Update
 Delete 
CRUD 
 Create
 Read
 Update
 Delete
REST
 Crud över Http
*/