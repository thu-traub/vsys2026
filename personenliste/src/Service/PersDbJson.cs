public class PersDbJson : IPersDb
{
    private List<Person> Personen { get; set; } = new List<Person>();

    public PersDbJson()
    {
        string Json = System.IO.File.ReadAllText("data/persdb.json");
        Personen = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(Json) ?? new List<Person>();
    }

    public List<Person> GetAll()
    {
        return Personen;
    }

    public Person GetById(long id)
    {
        return Personen.FirstOrDefault(p => p.Id == id) ?? new Person();
    }
}