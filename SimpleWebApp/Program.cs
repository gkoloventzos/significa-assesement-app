var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/about", () =>
{
    return "This is a simple .NET web application.";
});

app.MapGet("/time", () =>
{
    return $"Server time: {DateTime.Now}";
});

app.Run("http://0.0.0.0:80");
