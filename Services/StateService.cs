using System.Text.Json;

public class StateService
{
    private readonly string _filePath;

    public StateService()
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "state.json");
    }

    public DateTime GetLastRun()
    {
        if (!File.Exists(_filePath))
            return DateTime.MinValue;

        var json = File.ReadAllText(_filePath);
        var state = JsonSerializer.Deserialize<StateModel>(json);

        return state?.LastRun ?? DateTime.MinValue;
    }

    public void SaveLastRun(DateTime time)
    {
        var state = new StateModel { LastRun = time };

        var json = JsonSerializer.Serialize(state);
        File.WriteAllText(_filePath, json);
    }
}

public class StateModel
{
    public DateTime LastRun { get; set; }
}
