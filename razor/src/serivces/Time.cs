public class Time : ITime
{
    public String GetTime()
    {
        return $"Current time is {DateTime.Now}";
    }
}