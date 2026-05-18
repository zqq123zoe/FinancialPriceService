# 金融价格服务

本项目提供基于 Binance 实时金融工具价格的 REST API 和 WebSocket 端点。支持高效处理超过 1000 个订阅者。
该实现支持动态处理多种金融工具。

## 环境要求

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- 代码编辑器（例如 [Visual Studio Code](https://code.visualstudio.com/)）

## 安装与运行

1. **克隆仓库：**

   ```sh
   git clone https://github.com/khachatur/FinancialPriceService.git
   cd FinancialPriceService
   ```

2. **还原依赖：**

   ```sh
   dotnet restore
   ```

3. **构建项目：**

   ```sh
   dotnet build
   ```

4. **运行应用程序：**

   ```sh
   dotnet run
   ```
5. **打开示例客户端：**

   在浏览器中打开 `wwwroot/index.html` 以查看实时价格更新。

## 端点

### REST API

- **获取金融工具列表：**

  `GET /api/prices/instruments`

  返回可用的金融工具列表。

  示例响应：

  ```json
  ["BTCUSD", "ETHUSD", "EURUSD"]
  ```

- **获取当前价格：**

  `GET /api/prices/currentprice/{instrument}`

  返回指定金融工具的当前价格。

  示例响应：

  ```json
  {
  	"Instrument": "BTCUSD",
  	"Price": 66315.15
  }
  ```

## WebSocket
- **订阅实时价格更新：**

使用 WebSocket 客户端连接到 `ws://localhost:5273/ws`，以接收来自 Binance 的 BTCUSD 实时更新。

## 项目结构
- **Program.cs：** 应用程序的主入口点，配置服务并设置端点。
- **WebSocketConnectionManager.cs：** 管理 WebSocket 连接和消息广播。
- **PriceStore.cs：** 存储和更新最新价格。
- **Controllers/PricesController.cs：** 处理金融工具价格的 REST API 请求。
- **Services/BinanceWebSocketService.cs：** 连接 Binance WebSocket 并更新价格的后台服务。
- **Hubs/PriceHub.cs：** 定义 SignalR 集线器，客户端可连接以接收实时更新。
- **wwwroot/：** 包含项目的静态文件，包括用于测试 SignalR 连接的示例客户端（index.html）。
## 日志记录
应用程序将重要事件和错误记录到控制台。请查看控制台输出以获取实时日志信息。

## 说明
- 应用程序订阅 Binance WebSocket 流以获取 BTCUSD 价格更新。您可以根据需要修改代码以订阅更多金融工具。
- 该应用程序设计用于高效处理超过 1000 个 WebSocket 订阅者。

## 故障排除
如果遇到任何问题，请检查以下内容：
- 确保您的计算机上已安装并正确设置了 .NET 8.0 SDK。
- 检查控制台日志中的错误消息。
- 确保您有稳定的互联网连接以连接到 Binance WebSocket。
