using FinancialPriceService;
using FinancialPriceService.Hubs;
using FinancialPriceService.Services;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// 添加服务到容器中
builder.Services.AddControllers();
builder.Services.AddLogging(config =>
{
	config.AddConsole();
});

// 配置应用程序服务的依赖注入
builder.Services.AddSingleton<WebSocketConnectionManager>();
builder.Services.AddSingleton<PriceStore>();
builder.Services.AddHostedService<BinanceWebSocketService>();
builder.Services.AddSignalR();

builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "金融价格服务 API", Version = "v1" });
});

var app = builder.Build();

// 配置 HTTP 请求管道
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "金融价格服务 API v1"));
}

app.UseWebSockets();
app.UseStaticFiles();
app.UseRouting();

app.MapControllers();
app.MapHub<PriceHub>("/priceHub");

app.Map("/ws", async context =>
{
	if (context.WebSockets.IsWebSocketRequest)
	{
		var webSocket = await context.WebSockets.AcceptWebSocketAsync();
		var connectionManager = app.Services.GetRequiredService<WebSocketConnectionManager>();
		await connectionManager.HandleWebSocketConnection(context, webSocket);
	}
	else
	{
		context.Response.StatusCode = 400;
	}
});

app.Run();
