public class Time : ITime
{
    private readonly IConfiguration conf;

    public Time(IConfiguration conf)
    {
        this.conf = conf;
    }
    public String GetTime()
    {
        return $"{conf["Message:de"]} {DateTime.Now}";
    }
}