using DZ_RedisBroker.Controllers;
using DZ_RedisBroker.Models;
using DZ_RedisBroker.Services;
using DZ_RedisBroker.Services.Responders;
using RedisBrokerBus.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Регистрация RedisMessageBroker
builder.Services.AddRedisMessageBroker("localhost:6379", config =>
{
    config.AddPublisher();   // Включаем публикацию
    config.AddSubscriber(); // Включаем подписку
    config.AddRequest();  
    config.AddResponse(); // Включаем возможность отправлять ответы
    config.AddReply<DemoRequest, DemoResponse, DemoResponder>("request-channel");
});


builder.Services.AddScoped<IRedisMessageService, RedisMessageService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRouting();




app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var redisService = scope.ServiceProvider.GetRequiredService<IRedisMessageService>();
    await redisService.SubscribeAsync<MessageDto>("demo_channel", message =>
    {
        Console.WriteLine($"Received message: {message.Text}");
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();