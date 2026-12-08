using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personenliste.Pages;

public class IndexModel : PageModel
{
    public List<Person> Personen { get; set; } = new List<Person>();
    public void OnGet()
    {
        string Json = System.IO.File.ReadAllText("data/persdb.json");
        Personen = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(Json) ?? new List<Person>();
        // foreach (var person in Personen)
        // {
        //     Console.WriteLine($"Id: {person.Id}, Name: {person.Name}, Age: {person.Age}, Email: {person.Email}");
        // }
    }
}
