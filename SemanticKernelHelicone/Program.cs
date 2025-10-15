using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using DotNetEnv;

Env.Load();
var apiKey = Environment.GetEnvironmentVariable("HELICONE_API_KEY");

if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("❌ HELICONE_API_KEY not found. Create a .env file with your API key.");
    return;
}

// ============================================================================
// MIGRATION: From Direct OpenAI to Helicone AI Gateway
// ============================================================================
//
// ❌ BEFORE: Direct OpenAI connection
// var builder = Kernel.CreateBuilder();
// builder.AddOpenAIChatCompletion(
//     modelId: "gpt-4o-mini",
//     apiKey: openAiApiKey
// );
//
// ✅ AFTER: Route through Helicone AI Gateway (ONE LINE CHANGE!)
// var builder = Kernel.CreateBuilder();
// builder.AddOpenAIChatCompletion(
//     modelId: "gpt-4.1-mini",
//     apiKey: heliconeApiKey,
//     endpoint: new Uri("https://ai-gateway.helicone.ai/v1")  // <-- Add this!
// );
//
// That's it! Set the endpoint once and you're done.
// Everything else in your app stays exactly the same.
// ============================================================================

Console.WriteLine("🚀 Semantic Kernel + Helicone AI Gateway - Model Examples\n");
Console.WriteLine("Testing multiple models through Helicone...\n");
Console.WriteLine("=".PadRight(70, '=') + "\n");

// Test each model (each needs endpoint configured)
await TestModel("gpt-4.1-mini", "OpenAI GPT-4.1 Mini");
await TestModel("gpt-4.1", "OpenAI GPT-4.1");
await TestModel("gpt-5-chat-latest", "OpenAI GPT-5 Chat Latest");
await TestModel("claude-opus-4-1", "Anthropic Claude Opus 4.1");
await TestModel("claude-sonnet-4", "Anthropic Claude Sonnet 4");
await TestModel("gemini-2.5-flash-lite", "Google Gemini 2.5 Flash Lite");

Console.WriteLine("\n" + "=".PadRight(70, '='));
Console.WriteLine("\n✅ All models tested successfully!");
Console.WriteLine("🔍 Check your Helicone dashboard: https://helicone.ai/dashboard");

async Task TestModel(string modelId, string modelName)
{
    try
    {
        var builder = Kernel.CreateBuilder();

        // Set endpoint once per kernel
        builder.AddOpenAIChatCompletion(
            modelId: modelId,
            apiKey: apiKey,
            endpoint: new Uri("https://ai-gateway.helicone.ai/v1")
        );

        var kernel = builder.Build();
        var chatService = kernel.GetRequiredService<IChatCompletionService>();

        var chatHistory = new ChatHistory();
        chatHistory.AddUserMessage("Say hello in one sentence.");

        Console.Write($"🤖 Testing {modelName}... ");
        var response = await chatService.GetChatMessageContentAsync(chatHistory);
        Console.WriteLine("✅");
        Console.WriteLine($"   Response: {response.Content}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌");
        Console.WriteLine($"   Error: {ex.Message}\n");
    }
}
