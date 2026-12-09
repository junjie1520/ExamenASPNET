using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CaoJunjie_ExamenASPNET.Services;
using Microsoft.EntityFrameworkCore;
using Streaming.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<StreamingContext>(o =>
    o.UseSqlite(builder.Configuration
            .GetConnectionString("BBDD"))
        .UseLazyLoadingProxies());
        
builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    j.Converters.Add(new JsonStringEnumConverter());
    j.PropertyNamingPolicy = null;
    j.NumberHandling = JsonNumberHandling.Strict;
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers = { t =>
        {
            foreach (var p in t.Properties.ToList())
                if (p.AttributeProvider is MemberInfo m
                    && Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                    t.Properties.Remove(p);
        } }
    };
});

builder.Services.AddScoped<CanalService>();

builder.Services.AddScoped<EmissioService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StreamingContext>();
    context.Database.EnsureCreated();
}
app.Run();