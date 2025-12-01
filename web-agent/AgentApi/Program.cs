using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using AgentBot.Plugins;
using AgentBot;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for local development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVite",
        builder => builder.WithOrigins("http://localhost:5173")
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// Configure Semantic Kernel
var configuration = builder.Configuration;
var provider = configuration["AIProvider"] ?? "AzureOpenAI";
var kernelBuilder = Kernel.CreateBuilder();

if (provider.Equals("AzureOpenAI", StringComparison.OrdinalIgnoreCase))
{
    var endpoint = configuration["AzureOpenAI:Endpoint"] ?? "";
    var deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4o";
    var apiKey = configuration["AzureOpenAI:ApiKey"] ?? "";

    if (!string.IsNullOrEmpty(endpoint) && !endpoint.Contains("YOUR-RESOURCE-NAME") && !string.IsNullOrEmpty(apiKey))
    {
        kernelBuilder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);
        Console.WriteLine("✅ Initialized using Azure OpenAI");
    }
    else
    {
        Console.WriteLine("⚠️ Azure OpenAI not fully configured. Bot will run in 'Mock Mode'.");
    }
}
else if (provider.Equals("Gemini", StringComparison.OrdinalIgnoreCase))
{
    var modelId = configuration["Gemini:ModelId"] ?? "gemini-1.5-pro";
    var apiKey = configuration["Gemini:ApiKey"] ?? "";

    if (!string.IsNullOrEmpty(apiKey))
    {
        kernelBuilder.AddGoogleAIGeminiChatCompletion(modelId, apiKey);
        Console.WriteLine($"✅ Initialized using Google Gemini ({modelId})");
    }
    else
    {
        Console.WriteLine("⚠️ Gemini API Key not found. Bot will run in 'Mock Mode'.");
    }
}
else if (provider.Equals("OpenRouter", StringComparison.OrdinalIgnoreCase))
{
    var modelId = configuration["OpenRouter:ModelId"] ?? "openai/gpt-4o";
    var apiKey = configuration["OpenRouter:ApiKey"] ?? "";
    var endpoint = configuration["OpenRouter:Endpoint"] ?? "https://openrouter.ai/api/v1";

    if (!string.IsNullOrEmpty(apiKey))
    {
        // OpenRouter uses the OpenAI protocol
        kernelBuilder.AddOpenAIChatCompletion(modelId, apiKey, httpClient: new HttpClient { BaseAddress = new Uri(endpoint) });
        Console.WriteLine($"✅ Initialized using OpenRouter ({modelId})");
    }
    else
    {
        Console.WriteLine("⚠️ OpenRouter API Key not found. Bot will run in 'Mock Mode'.");
    }
}
kernelBuilder.Plugins.AddFromType<TimePlugin>();
kernelBuilder.Plugins.AddFromType<WeatherPlugin>();
kernelBuilder.Plugins.AddFromType<CalculatorPlugin>();
kernelBuilder.Plugins.AddFromType<FilePlugin>();
kernelBuilder.Plugins.AddFromType<TaskPlannerPlugin>();
kernelBuilder.Plugins.AddFromType<WebSearchPlugin>();
kernelBuilder.Plugins.AddFromType<GitHubPlugin>();

var kernel = kernelBuilder.Build();
builder.Services.AddSingleton(kernel);
builder.Services.AddScoped<SelfCorrectionService>();
builder.Services.AddScoped<CollaborationService>();

// Register Agent
builder.Services.AddScoped(sp => 
{
    var k = sp.GetRequiredService<Kernel>();
    return new ChatCompletionAgent
    {
        Name = "Assistant",
        Instructions = "You are a helpful AI assistant with access to various tools.",
        Kernel = k,
        Arguments = new KernelArguments(new PromptExecutionSettings { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() })
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowVite");
app.UseAuthorization();
app.MapControllers();

app.Run();
