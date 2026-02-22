var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/hello", () =>
{
    return "Hello from Get Method";
});
app.MapGet("/", () =>
{
    return "Api is working fine";
});
app.Run();