using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace ClientApp.Services;
public record Book(int Id,string Title,string Author,string Status);
public class ApiService {
 readonly HttpClient client=new(){BaseAddress=new Uri(DeviceInfo.Current.DeviceType == DeviceType.Virtual ? "http://10.0.2.2:5090/" : "http://127.0.0.1:5090/")};
 public async Task Login(string email,string password){var response=await client.PostAsJsonAsync("api/auth/login",new{email,password});response.EnsureSuccessStatusCode();var result=await response.Content.ReadFromJsonAsync<Token>();client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",result!.token);}
 public async Task<List<Book>> Books()=>await client.GetFromJsonAsync<List<Book>>("api/books")??new();
 public async Task Request(int bookId){var response=await client.PostAsJsonAsync("api/borrowrequests",new{bookId});response.EnsureSuccessStatusCode();}
 record Token(string token);
}

