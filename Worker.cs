namespace NET2_TalentHR_Bridge;

public class Worker : BackgroundService
{

    private readonly ILogger<Worker> _logger;
    private readonly StateService _state;
    private readonly DatabaseService _db;
    private readonly ApiService _api;
    private DateTime _lastRun;
    HashSet<string> _processed = new();
    public int lookingAtID;
    
    public Worker(ILogger<Worker> logger, StateService state, DatabaseService db, ApiService api)
    {
        _logger = logger;

        _state = state;
        _db = db;
        _api = api;

        _lastRun = _state.GetLastRun();
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            //needs fixing
            //var lastRun = _state.GetLastRun();
            //_logger.LogInformation("Last run was at {time}", lastRun); //can remove
            try
            {
                
                var records = await _db.GetUpdatedRecords(_lastRun, lookingAtID);
                if (records.Count() != 0)
                {
                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    }
                    _logger.LogInformation("Checking Database...");//rework this to only display when new entries are found, otherwise doesnt log anything
                    _logger.LogInformation("Found {count} records", records.Count());
                    //_logger.LogInformation("Checking Talent HR Employee List...");//can remove
                    var employees = await _api.GetEmployeesAsync();
                    //_logger.LogInformation("Found {count} employees", employees.Count());//can remove

                    //create a dict for employees
                    var hrEmpMap = employees.ToDictionary(e => $"{e.first_name} {e.last_name}", e => e.id);
                    
                    //loop through employees from today's clockin and out
                    foreach (var record in records)
                    {
                        lookingAtID = record.EventID;
                        var recordKey = $"{record.FirstName}-{record.Surname}-{record.EventTime}-{record.PeripheralName}"; //potentially rework how already executed clocks are stored? maybe only store the latest 8, as we only read the latest 8 from Net2
                        if (_processed.Contains(recordKey))
                        {
                            continue;//skips iteration if record is already executed
                        }

                        _logger.LogInformation("Processing record ID {id}", record.EventID);
                        var fullName = $"{record.FirstName} {record.Surname}";
                        _logger.LogInformation($"{fullName} → {record.PeripheralName}");
                        
                        var hrID = hrEmpMap[$"{fullName}"];

                        if (record.PeripheralName == "Clocking In & Out (In)")
                        {
                            await _api.StartClock(hrID);
                            _processed.Add(recordKey);
                            continue;
                        }
                        else if (record.PeripheralName == "Clocking In & Out (Out)")
                        {
                            await _api.StopClock(hrID);
                            _processed.Add(recordKey);
                            continue;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    //_lastRun = DateTime.UtcNow;
                    //_state.SaveLastRun(_lastRun);
                    //_logger.LogInformation("State save at {time}", _lastRun);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during worker execution");
            }
            await Task.Delay(5000, stoppingToken);
        }
    }
}
