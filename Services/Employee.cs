public class Employee
{
    public int id { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
}
public class EmployeesResponse
{
    public bool success { get; set; }
    public EmployeesData data { get; set; }
}

public class EmployeesData
{
    public int total { get; set; }
    public List<Employee> rows { get; set; }
}
public class clockResponse
{
    public bool success { get; set; }
    public clockData data { get; set; }
}
public class clockData
{
    public int id { get; set; }
}
public class getTimeTrack
{
    public bool success { get; set; }
    public TimeTrackData data { get; set; }
}
public class TimeTrackData
{
    public bool has_open_time_tracking { get; set; }
    public TimeTrackRecord time_tracking_record { get; set; }
}
public class TimeTrackRecord
{
    public int id { get; set; }
}