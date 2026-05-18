using Microsoft.AspNetCore.SignalR;

namespace FinancialPriceService.Hubs
{
	public class PriceHub : Hub
	{
		private readonly PriceStore _priceStore;

		/// <summary>
		/// 初始化 <see cref="PriceHub"/> 类的新实例。
		/// </summary>
		/// <param name="priceStore">用于检索价格的 <see cref="PriceStore"/> 实例。</param>
		public PriceHub(PriceStore priceStore)
		{
			_priceStore = priceStore;
		}

		/// <summary>
		/// 订阅指定金融工具的价格更新。
		/// </summary>
		/// <param name="instrument">要订阅的金融工具标识符。</param>
		/// <returns>表示异步操作的任务。</returns>
		public async Task Subscribe(string instrument)
		{
			// 检查价格存储中是否有指定金融工具的价格
			if (_priceStore.TryGetPrice(instrument, out var price))
			{
				// 如果价格存在，通过 SignalR 的 SendAsync 方法发送给调用者
				await Clients.Caller.SendAsync("ReceivePriceUpdate", instrument, price);
			}
		}
	}
}
