using NET2_TalentHR_Bridge;
using Microsoft.Extensions.Hosting;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

var logPath = Path.Combine(AppContext.BaseDirectory, "Logs");
Directory.CreateDirectory(logPath);
Log.Logger = new LoggerConfiguration().WriteTo.File(Path.Combine(logPath, "srvc-.txt"), rollingInterval: RollingInterval.Day).CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

builder.Services.AddWindowsService();
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<StateService>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddHttpClient<ApiService>();

var host = builder.Build();

Log.Information("App Started at: {time}", DateTime.Now);

host.Run();