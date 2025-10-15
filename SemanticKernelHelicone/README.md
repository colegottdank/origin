# Semantic Kernel + Helicone AI Gateway

Migrate your Semantic Kernel application to Helicone AI Gateway in 3 lines of code.

## Why Helicone?

- **Observability**: View all requests in one dashboard
- **Multi-Provider**: Switch between 100+ models (OpenAI, Claude, Gemini, etc.)
- **Cost Tracking**: Automatic cost monitoring across providers
- **Caching & Rate Limiting**: Built-in performance optimization

## Migration Guide

### Before (Direct OpenAI)

```csharp
var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    modelId: "gpt-4o-mini",
    apiKey: openAiApiKey
);
```

### After (Helicone AI Gateway)

```csharp
var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    modelId: "gpt-4.1-mini",                               // Any model you want
    apiKey: heliconeApiKey,                                 // Your Helicone API key
    endpoint: new Uri("https://ai-gateway.helicone.ai/v1")  // Point to Helicone
);
```

That's it! Everything else stays exactly the same.

## Quick Start

### 1. Get your Helicone API key

Sign up at [helicone.ai](https://www.helicone.ai/) and grab your API key.

### 2. Run the example

```bash
cp .env.example .env
# Add your HELICONE_API_KEY to .env

dotnet run
```

## Supported Models

Use the "pretty names" from [helicone.ai/models](https://helicone.ai/models):

| Provider | Model Name | Example Usage |
|----------|------------|---------------|
| OpenAI | `gpt-4.1-mini` | Fast, cost-effective |
| OpenAI | `gpt-5-chat-latest` | Latest GPT model |
| Anthropic | `claude-opus-4-1` | Most powerful Claude |
| Anthropic | `claude-sonnet-4` | Balanced performance |
| Google | `gemini-2.5-flash-lite` | Fast Gemini model |

Simply change the `modelId` parameter to switch providers:

```csharp
modelId: "claude-opus-4-1"      // Switch to Claude
modelId: "gemini-2.5-flash-lite" // Switch to Gemini
modelId: "gpt-5-chat-latest"     // Switch to GPT-5
```

## Project Structure

```
SemanticKernelHelicone/
├── Program.cs                 # Migration example (before/after)
├── .env.example               # API key template
└── README.md                  # This file
```

## Requirements

- **.NET 8.0+**
- **Helicone API key** (get one at [helicone.ai](https://www.helicone.ai/))

## Learn More

- [Helicone AI Gateway Docs](https://docs.helicone.ai/)
- [Helicone Dashboard](https://www.helicone.ai/dashboard)
- [Semantic Kernel Docs](https://learn.microsoft.com/en-us/semantic-kernel/)
