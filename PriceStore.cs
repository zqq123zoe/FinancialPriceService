using System.Collections.Concurrent;

namespace FinancialPriceService
{
	public class PriceStore
	{
		private readonly ConcurrentDictionary<string, decimal> _prices = new();

		/// <summary>
		/// 更新指定金融工具的价格。
		/// </summary>
		/// <param name="instrument">金融工具标识符。</param>
		/// <param name="price">该金融工具的新价格。</param>
		public void UpdatePrice(string instrument, decimal price)
		{
			_prices[instrument] = price;
		}

		/// <summary>
		/// 尝试从存储中获取指定金融工具的价格。
		/// </summary>
		/// <param name="instrument">金融工具标识符。</param>
		/// <param name="price">该方法返回时，如果找到该工具则包含其价格，否则为零。此参数未经过初始化。</param>
		/// <returns>如果成功获取到金融工具的价格，则为 true；否则为 false。</returns>
		public bool TryGetPrice(string instrument, out decimal price)
		{
			return _prices.TryGetValue(instrument, out price);
		}

		/// <summary>
		/// 获取价格存储中所有金融工具标识符的集合。
		/// </summary>
		/// <returns>金融工具标识符的可枚举集合。</returns>
		public IEnumerable<string> GetInstruments()
		{
			return _prices.Keys;
		}
	}
}