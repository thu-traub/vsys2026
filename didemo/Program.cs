using Microsoft.Extensions.DependencyInjection;


    interface ITimeService
    {
        String GetCurrentTime();
    }
    class TimeService : ITimeService
    {
        public String GetCurrentTime()
        {
            return DateTime.Now.ToString();
        }
    }

    class TimeService2 : ITimeService
    {
        public String GetCurrentTime()
        {
            return DateTime.Now.ToShortDateString();
        }
    }

    interface IRun
    {
        void Run();
    }

    class App : IRun
    {
        private readonly ITimeService _timeService;

        public App(ITimeService timeService)
        {
            _timeService = timeService;
        }

        public void Run()
        {
            Console.WriteLine("Current time: " + _timeService.GetCurrentTime());
        }
    }

class Program
{

    private static void Main(string[] args)
    {
        //ITimeService timeService = new TimeService();
        ServiceCollection services = new ServiceCollection();
        services.AddSingleton<ITimeService, TimeService2>();
        services.AddSingleton<IRun, App>();
        ServiceProvider sp = services.BuildServiceProvider();
        // Console.WriteLine("Current time: " + timeService.GetCurrentTime());
        IRun? app = sp.GetService<IRun>();
        if (app != null)
        {
            app.Run();
        }
    }
}