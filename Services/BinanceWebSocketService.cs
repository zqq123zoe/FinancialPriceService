using FinancialPriceService.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace FinancialPriceService.Services
{
	public class BinanceWebSocketService : BackgroundService
	{
		private readonly IHubContext<PriceHub> _hubContext;
		private readonly PriceStore _priceStore;
		private readonly ILogger<BinanceWebSocketService> _logger;
		private readonly string[] _instruments = new[] { "btcusdt@aggTrade", "ethusdt@aggTrade", "eurusdt@aggTrade" }; // 可根据需要添加更多金融工具

		/// <summary>
		/// 初始化 <see cref="BinanceWebSocketService"/> 类的新实例。
		/// </summary>
		/// <param name="hubContext">SignalR PriceHub 的集线器上下文。</param>
		/// <param name="priceStore">用于存储和检索价格的价格存储。</param>
		/// <param name="logger">用于记录日志的日志记录器。</param>
		public BinanceWebSocketService(IHubContext<PriceHub> hubContext, PriceStore priceStore, ILogger<BinanceWebSocketService> logger)
		{
			_hubContext = hubContext;
			_priceStore = priceStore;
			_logger = logger;
		}

		/// <summary>
		/// 此方法负责管理与 Binance 的 WebSocket 连接并处理传入的消息。
		/// </summary>
		/// <param name="stoppingToken">用于监视取消请求的令牌。</param>
		/// <returns>表示异步操作的任务。</returns>
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			// 初始化新的 WebSocket 客户端
			using var client = new ClientWebSocket();

			// 连接到 Binance WebSocket 端点
			await client.ConnectAsync(new Uri("wss://stream.binance.com:443/ws"), stoppingToken);

			// 创建所需金融工具的订阅消息
			var subscriptionMessage = new
			{
				method = "SUBSCRIBE",
				@params = _instruments,
				id = 1
			};

			// 将订阅消息序列化为 JSON
			var message = JsonSerializer.Serialize(subscriptionMessage);

			// 将 JSON 消息转换为字节数组
			var bytes = Encoding.UTF8.GetBytes(message);

			// 向 Binance WebSocket 发送订阅消息
			await client.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, stoppingToken);

			// 记录成功连接和订阅的消息
			_logger.LogInformation("已连接到 Binance WebSocket 并订阅了金融工具");

			// 创建接收传入消息的缓冲区
			var buffer = new byte[1024 * 4];

			// 进入循环接收和处理消息
			while (!stoppingToken.IsCancellationRequested)
			{
				// 从 Binance WebSocket 接收消息
				var result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), stoppingToken);

				// 如果消息类型是关闭消息，则关闭 WebSocket 连接
				if (result.MessageType == WebSocketMessageType.Close)
				{
					await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "正在关闭", stoppingToken);
					break;
				}
				// 如果消息类型是文本消息，则进行处理
				else if (result.MessageType == WebSocketMessageType.Text)
				{
					// 将接收到的字节转换为字符串
					var messageReceived = Encoding.UTF8.GetString(buffer, 0, result.Count);

					// 记录接收到的消息
					_logger.LogInformation($"收到消息: {messageReceived}");

					// 将接收到的消息解析为 JSON
					var data = JsonDocument.Parse(messageReceived).RootElement;

					// 从 JSON 消息中提取交易对和价格
					if (data.TryGetProperty("s", out var symbolProperty) && data.TryGetProperty("p", out var priceProperty))
					{
						var symbol = symbolProperty.GetString();
						var priceString = priceProperty.GetString();

						// 尝试将价格解析为 decimal 类型
						if (!string.IsNullOrEmpty(symbol) && !string.IsNullOrEmpty(priceString) && decimal.TryParse(priceString, out var price))
						{
							// 将 Binance 交易对映射到我们的 API 金融工具
							var instrument = symbol switch
							{
								"BTCUSDT" => "BTCUSD",
								"ETHUSDT" => "ETHUSD",
								"EURUSDT" => "EURUSD",
								_ => null
							};

							// 如果金融工具有效，则更新价格存储并向所有客户端发送更新后的价格
							if (instrument != null)
							{
								_priceStore.UpdatePrice(instrument, price);
								await _hubContext.Clients.All.SendAsync("ReceivePriceUpdate", instrument, price);
							}
						}
					}
				}
			}
		}
	}
}