namespace Provisio.WebAPI.Entities;

public class ApiCallLog
{
    public int Id { get; set; }
    public DateTime CallDate { get; set; }
    public int CallCount { get; set; }
    public DateTime LastResetAt { get; set; }
}
