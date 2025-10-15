# Origin Examples

Example integrations and migration guides.

## Semantic Kernel + Helicone AI Gateway

A simple migration guide showing how to integrate Helicone AI Gateway with Microsoft Semantic Kernel.

[View Example →](./SemanticKernelHelicone)

### Quick Overview

Migrate from direct OpenAI to Helicone in one line:

```csharp
// Before
builder.AddOpenAIChatCompletion(
    modelId: "gpt-4o-mini",
    apiKey: openAiApiKey
);

// After - just add endpoint!
builder.AddOpenAIChatCompletion(
    modelId: "gpt-4.1-mini",
    apiKey: heliconeApiKey,
    endpoint: new Uri("https://ai-gateway.helicone.ai/v1")
);
```

**Benefits:**
- Access 100+ models (OpenAI, Claude, Gemini, etc.)
- Unified observability dashboard
- Automatic cost tracking
- Built-in caching & rate limiting

[See full example →](./SemanticKernelHelicone)
