using System.Text.Json;

namespace Serialization.JsonSerialization;

class Program
{
    private static void Main()
    {
        string jsonDir = Path.Combine(AppContext.BaseDirectory, "data", "json");
        string jsonPath = Path.Combine(jsonDir, "user.json");

        try
        {
            Directory.CreateDirectory(jsonDir);

            UserProfile original = new UserProfile
            {
                Id = 1,
                FullName = "Arman Karapetyan",
                Email = "arman@example.com",
                Phone = "+37400000000",
                IsActive = true
            };

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

            string json = JsonSerializer.Serialize(original, options);
            File.WriteAllText(jsonPath, json);

            string loaded = File.ReadAllText(jsonPath);
            UserProfile restored = JsonSerializer.Deserialize<UserProfile>(loaded, options)!;

            bool pass =
                original.Id == restored.Id &&
                original.FullName == restored.FullName &&
                original.Email == restored.Email &&
                original.Phone == restored.Phone &&
                original.IsActive == restored.IsActive;

            Console.WriteLine(
                $"{restored.Id} | {restored.FullName} | {restored.Email} | {restored.Phone} | {restored.IsActive}");
            Console.WriteLine(pass ? "PASS" : "FAIL");
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
        }
        catch (JsonException ex)
        {
            Console.Error.WriteLine("JSON error: " + ex.Message);
        }
    }
}

public class UserProfile
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool IsActive { get; set; }
}