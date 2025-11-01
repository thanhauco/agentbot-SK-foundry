# Semantic Kernel Agent Bot

An intelligent AI agent built with **Microsoft Semantic Kernel** and **Azure AI Foundry** (Azure OpenAI).

## Features

- 🤖 **ChatCompletionAgent** with automatic function calling
- 🔧 **Custom Plugins** for extensible capabilities:
  - **TimePlugin** - Date, time, day of week, countdown to dates
  - **WeatherPlugin** - Current weather, forecasts, city comparisons
  - **CalculatorPlugin** - Math operations, unit conversions
- 💬 **Streaming Responses** for real-time output
- 🔄 **Conversation History** for context-aware interactions

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Azure subscription with [Azure OpenAI access](https://azure.microsoft.com/products/ai-services/openai-service)
- Deployed GPT-4o (or similar) model in Azure OpenAI

## Configuration

1. Open `appsettings.json` and update with your Azure OpenAI credentials:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://YOUR-RESOURCE-NAME.openai.azure.com/",
    "DeploymentName": "gpt-4o",
    "ApiKey": "your-api-key-here"
  }
}
```

2. Alternatively, create `appsettings.Development.json` (gitignored) for local development.

## Running the Agent

```bash
# Restore packages
dotnet restore

# Build the project
dotnet build

# Run the agent
dotnet run
```

## Example Interactions

```
You: What time is it?
Assistant: The current time is 4:30:15 PM.

You: What's the weather in Seattle?
Assistant: Weather in Seattle:
🌡️ Temperature: 45°F (7.2°C)
☁️ Conditions: Cloudy with light rain
💧 Humidity: 85%
💨 Wind: 8 mph

You: Calculate 25 * 4 + 100
Assistant: Let me calculate that for you. 25 × 4 = 100, and 100 + 100 = 200.

You: Convert 100 miles to kilometers
Assistant: 100 miles = 160.93 kilometers
```

## Project Structure

```
AgentBot/
├── AgentBot.csproj          # Project file with dependencies
├── Program.cs               # Main entry point
├── appsettings.json         # Configuration
├── Plugins/
│   ├── TimePlugin.cs        # Date/time functions
│   ├── WeatherPlugin.cs     # Weather information
│   └── CalculatorPlugin.cs  # Math operations
└── README.md                # This file
```

## Adding Custom Plugins

Create a new class in the `Plugins` folder:

```csharp
using System.ComponentModel;
using Microsoft.SemanticKernel;

public class MyCustomPlugin
{
    [KernelFunction, Description("Description of what this function does")]
    public string MyFunction(
        [Description("Parameter description")] string param)
    {
        // Your logic here
        return "result";
    }
}
```

Then register it in `Program.cs`:

```csharp
builder.Plugins.AddFromType<MyCustomPlugin>();
```

## Technologies

- [Semantic Kernel](https://github.com/microsoft/semantic-kernel) - Microsoft's AI orchestration SDK
- [Azure OpenAI Service](https://azure.microsoft.com/products/ai-services/openai-service) - Enterprise-grade AI models
- .NET 8 - Latest LTS framework

## License

MIT
