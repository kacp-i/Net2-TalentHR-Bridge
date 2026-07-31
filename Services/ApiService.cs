using System.Text;
using System.Text.Json;

public class ApiService
{
    private string APIkey = ":";  // API Key from Talent (":" is necesary to differnciate user (API Key) and password, as it uses basic auth)
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        
    }

    public async Task<List<Employee>> GetEmployeesAsync()
    {
        string api = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{APIkey}"));
        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, "https://pubapi.talenthr.io/v1/directory?limit=100");
        request.Headers.Add("Authorization", $"Basic {api}");
        request.Headers.Add("Accept", "application/json");
        var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        //var test = JsonSerializer.Serialize(content);
        //Console.WriteLine(content);
        var tt = JsonSerializer.Deserialize<Employee>(content);
        //Console.WriteLine(tt.id);

        var resp = JsonSerializer.Deserialize<EmployeesResponse>(content, new JsonSerializerOptions{PropertyNameCaseInsensitive = true});
        var employees = resp?.data.rows ?? new List<Employee>();
        response.EnsureSuccessStatusCode();
        //Console.WriteLine(await response.Content.ReadAsStringAsync());
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"API Error: {response.StatusCode} - {"content"}");
        }

        return employees ?? new List<Employee>();
    }

    //starts the clock for user
    public async Task StartClock(int employeeIdHR)
    {
        string api = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{APIkey}"));
        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Post, $"https://pubapi.talenthr.io/v1/employees/{employeeIdHR}/time-tracking/start");
        request.Headers.Add("Authorization", $"Basic {api}");
        request.Headers.Add("Accept", "application/json");
        var content = new StringContent("{\n  \"time_tracking_tag_id\": null\n, \"latitude\": 0\n, \"longitude\": 0\n}", null, "application/json");
        request.Content = content;
        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        //var clockContent = await response.Content.ReadAsStringAsync();
    }
    //stops the clock for user
    //employeeIdHr = ID of employee on talent HR
    //clockInID = ID of the clock-in timer 
    public async Task StopClock(int employeeIdHR)
    {
        int clockInID = await getClockID(employeeIdHR);
        string api = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{APIkey}"));
        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Put, $"https://pubapi.talenthr.io/v1/employees/{employeeIdHR}/time-tracking/{clockInID}/stop");
        request.Headers.Add("Authorization", $"Basic {api}");
        request.Headers.Add("Accept", "application/json");
        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        //Console.WriteLine(await response.Content.ReadAsStringAsync());
    }

    //grab list of employees
    public async Task getEmployeeIDs()
    {
        string api = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{APIkey}"));
        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, "https://pubapi.talenthr.io/v1/diectory?");
        request.Headers.Add("Authorization", $"Basic {api}");
        request.Headers.Add("Accept", "application/json");
        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        //Console.WriteLine(await response.Content.ReadAsStringAsync());
    }
    //grab clock ID of employee
    public async Task<int> getClockID(int employeeIdHR)
    {
        string api = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{APIkey}"));
        var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://pubapi.talenthr.io/v1/employees/{employeeIdHR}/time-tracking/current");
        request.Headers.Add("Authorization", $"Basic {api}");
        request.Headers.Add("Accept", "application/json");
        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var timeTrackContent = await response.Content.ReadAsStringAsync();
        var timeTrackInfo = JsonSerializer.Deserialize<getTimeTrack>(timeTrackContent, new JsonSerializerOptions{PropertyNameCaseInsensitive = true});
        return timeTrackInfo.data.time_tracking_record.id;
    }
}