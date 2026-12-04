using FlashEngine.Server;

var builder = WebApplication.CreateBuilder(args);
builder.AddApplicationServices();

var app = builder.Build();
app.ConfigureApplication();

app.Run();
