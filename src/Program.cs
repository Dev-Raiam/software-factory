using Irrigacao.Api.Setup;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApiServices();

var app = builder.Build();
app.UseApiPipeline();

app.Run();
