using Microsoft.AspNetCore.Mvc;

namespace FinancialPriceService.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PricesController : ControllerBase
	{
		private readonly PriceStore _priceStore;

		/// <summary>
		/// 初始化 <see cref="PricesController"/> 类的新实例。
		/// </summary>
		/// <param name="priceStore">用于检索金融工具价格的 <see cref="PriceStore"/> 实例。</param>
		public PricesController(PriceStore priceStore)
		{
			_priceStore = priceStore;
		}

		/// <summary>
		/// 获取所有可用金融工具的列表。
		/// </summary>
		/// <returns>包含金融工具列表的 <see cref="IActionResult"/>。</returns>
		[HttpGet("instruments")]
		public IActionResult GetInstruments()
		{
			var instruments = _priceStore.GetInstruments();
			return Ok(instruments);
		}

		/// <summary>
		/// 获取指定金融工具的当前价格。
		/// </summary>
		/// <param name="instrument">金融工具的唯一标识符。</param>
		/// <returns>
		/// 包含金融工具当前价格的 <see cref="IActionResult"/>。
		/// 如果找不到该工具或没有可用数据，则返回 <see cref="NotFoundResult"/>。
		/// </returns>
		[HttpGet("currentprice/{instrument}")]
		public IActionResult GetCurrentPrice(string instrument)
		{
			// 尝试从存储中获取金融工具的价格
			if (_priceStore.TryGetPrice(instrument, out var price))
			{
				// 如果找到价格，则作为 JSON 对象返回
				return Ok(new { Instrument = instrument, Price = price });
			}

			// 如果未找到价格，则返回 NotFoundResult 及自定义错误消息
			return NotFound(new { Message = "未找到该金融工具或没有可用数据" });
		}
	}
}
