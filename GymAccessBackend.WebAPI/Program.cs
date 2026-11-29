using GymAccessBackend.WebAPI;

var builder = WebApplication.CreateBuilder(args);
//if (builder.Environment.IsDevelopment())
//{
//    LogLoadedConfiguration(builder.Configuration);
//}
builder.Services.AddCoreServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
    });

    app.UseReDoc(options =>
    {
        options.SpecUrl("/openapi/v1.json");
    });
}

app.UseHttpsRedirection();
app.UseCors();

app.MapControllers();

app.Run();

// Prints secrets in plain text, so it must only run in Development.
//static void LogLoadedConfiguration(IConfiguration configuration)
//{
//    var root = (IConfigurationRoot)configuration;

//    Console.WriteLine("Loaded configuration:");
//    foreach (var (key, value) in configuration.AsEnumerable().Where(kv => kv.Value != null).OrderBy(kv => kv.Key))
//    {
//        var source = root.Providers.Last(p => p.TryGet(key, out _));
//        Console.WriteLine($"  {key} = {value}  [{source}]");
//        Console.WriteLine();
//        Console.WriteLine();
//    }
//}
