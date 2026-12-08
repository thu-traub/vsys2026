public class PersDbJson : IPersDb
{
    private readonly IConfiguration config;
    private readonly ILogger<PersDbJson> logger;

    private List<Person> Personen { get; set; } = new List<Person>();

    public PersDbJson(IConfiguration config, ILogger<PersDbJson> logger)
    {
        this.config = config;
        this.logger = logger;
        string? fname = config["Filename"];
        if (fname != null && File.Exists(fname))
        {
            logger.LogInformation("Reading data from {Filename}", fname);
            string Json = System.IO.File.ReadAllText(fname);
            Personen = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(Json) ?? new List<Person>();
            logger.LogInformation("Loaded {Count} persons from {Filename}", Personen.Count, fname);
        } else
        {
            logger.LogWarning("File {Filename} does not exist", fname);
        }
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