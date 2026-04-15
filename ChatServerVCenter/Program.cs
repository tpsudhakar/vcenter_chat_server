using ChatServerVCenter.Agensts;
using ChatServerVCenter.Caching;
using ChatServerVCenter.Engine;
using ChatServerVCenter.Models;
using ChatServerVCenter.Services;
using ChatServerVCenter.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Logging.AddConsole();
builder.Services.AddScoped<IIntentEngine, IntentEngineRuleBased>();
builder.Services.AddScoped<IIntentEngine, IntentEngineLLM>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<MemoryCaching>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<VCenterAgent>();
builder.Services.AddHttpClient<LlamaClient>();
builder.Services.Configure<VCenterOptions>(builder.Configuration.GetSection("VCenter"));
builder.Services.AddHttpClient<GetDataStores>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
