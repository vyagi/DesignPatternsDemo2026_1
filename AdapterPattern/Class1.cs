using Newtonsoft.Json;

namespace AdapterPattern;

public class Detector
{
    private readonly IThermometer _thermometer;

    public Detector(IThermometer thermometer) => _thermometer = thermometer;

    public Decision Detect() =>
        _thermometer.GetTemperature() switch
        {
            < -5 => Decision.TooCold,
            > 25 => Decision.TooHot,
            _ => Decision.JustRight
        };
}

public class MercuryThermometer : IThermometer
{
    public static readonly Random Generator = new();

    public double GetTemperature() => Generator.NextDouble() * 100 - 50;
}

public interface IThermometer
{
    double GetTemperature();
}

public enum Decision
{
    TooCold,
    TooHot,
    JustRight
}

public class InternetThermometerAdapter : IThermometer
{
    private readonly InternetThermometer _internetThermometer;

    public InternetThermometerAdapter(InternetThermometer internetThermometer) => _internetThermometer = internetThermometer;

    public double GetTemperature()
    {
        var temperature = _internetThermometer.Themperature;

        return double.Parse(temperature.Replace(".",",")) - 273.15;
    }
}

public class InternetThermometer //this code is unchangeable, we have to adapt it to our needs. It comes from NuGet library
{
    public static readonly HttpClient Client = new();

    public InternetThermometer() =>
        Client.BaseAddress = new Uri("http://api.openweathermap.org/");

    public string Themperature =>
        JsonConvert.DeserializeObject<dynamic>(Client
            .GetAsync("data/2.5/weather?q=Rzeszow&appid=ccef0127848996431ec751a199c5f956")
            .Result
            .Content
            .ReadAsStringAsync()
            .Result)!.main.temp;
}