using Microsoft.Data.SqlClient;
using Dapper;
using NET2_TalentHR_Bridge;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("Default");
    }

    public async Task<IEnumerable<MyRecord>> GetUpdatedRecords(DateTime lastRun, int lastLookedAtID)
    {
        string day = DateTime.UtcNow.Date.ToString("yyyyMMdd");
        using var connection = new SqlConnection(_connectionString);

        var sql = $"SELECT * FROM Net2.sdk.EventsEx WHERE (PeripheralName = 'Clocking In & Out (In)' OR PeripheralName = 'Clocking In & Out (Out)') AND EventTime >='{day}' AND EventID >'{lastLookedAtID}' ORDER BY EventID ASC";
        //var sql = $"SELECT * FROM Net2.sdk.EventsEx WHERE EventTime >= '20260710' AND FirstName = 'Kacper' AND (PeripheralName = 'Clocking In & Out (In)' OR PeripheralName = 'Clocking In & Out (Out)')";

        var results = await connection.QueryAsync<MyRecord>(
            sql,
            new { LastRun = lastRun }
        );

        return results;
    }
}