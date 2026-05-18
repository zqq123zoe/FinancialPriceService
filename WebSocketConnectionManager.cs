using System.Collections.Concurrent;
using System.Net.WebSockets;

namespace FinancialPriceService
{
	public class WebSocketConnectionManager
	{
		private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
		private readonly ILogger<WebSocketConnectionManager> _logger;

		/// <summary>
		/// 初始化 <see cref="WebSocketConnectionManager"/> 类的新实例。
		/// </summary>
		/// <param name="logger">用于日志记录的 <see cref="ILogger{WebSocketConnectionManager}"/> 实例。</param>
		public WebSocketConnectionManager(ILogger<WebSocketConnectionManager> logger)
		{
			_logger = logger;
		}

		/// <summary>
		/// 处理 WebSocket 连接并在应用程序中管理它。
		/// </summary>
		/// <param name="context">WebSocket 连接的 HTTP 上下文。</param>
		/// <param name="webSocket">要管理的 WebSocket 实例。</param>
		/// <returns>表示异步处理 WebSocket 连接的任务。</returns>
		public async Task HandleWebSocketConnection(HttpContext context, WebSocket webSocket)
		{
			// 生成唯一的连接 ID
			var connectionId = Guid.NewGuid().ToString();

			// 将新的 WebSocket 连接添加到连接字典中
			_connections.TryAdd(connectionId, webSocket);

			// 记录 WebSocket 连接的建立
			_logger.LogInformation($"WebSocket 连接已建立: {connectionId}");

			// 准备接收数据的缓冲区
			var buffer = new byte[1024 * 4];

			// 从 WebSocket 接收初始数据
			var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

			// 持续接收数据直到 WebSocket 连接关闭
			while (!result.CloseStatus.HasValue)
			{
				// 从 WebSocket 接收更多数据
				result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
			}

			// 从连接字典中移除该 WebSocket 连接
			_connections.TryRemove(connectionId, out _);

			// 关闭 WebSocket 连接
			await webSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);

			// 记录 WebSocket 连接的关闭
			_logger.LogInformation($"WebSocket 连接已关闭: {connectionId}");
		}

		/// <summary>
		/// 向所有当前打开的 WebSocket 连接广播消息。
		/// </summary>
		/// <param name="message">要广播的消息。</param>
		/// <returns>表示异步广播操作的任务。</returns>
		public async Task BroadcastMessage(string message)
		{
			// 使用 UTF-8 编码将消息转换为字节数组
			var buffer = System.Text.Encoding.UTF8.GetBytes(message);

			// 遍历所有 WebSocket 连接并发送广播
			foreach (var connection in _connections.Values)
			{
				// 检查连接是否处于打开状态
				if (connection.State == WebSocketState.Open)
				{
					// 向 WebSocket 连接发送消息
					await connection.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);
				}
			}
		}
	}
}