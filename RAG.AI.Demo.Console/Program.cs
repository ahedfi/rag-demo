using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.InMemory;
using RAG.AI.Demo.Console.Middlewares;
using RAG.AI.Demo.Console.Models;
using RAG.AI.Demo.Console.Parsers;
using RAG.AI.Demo.Console.Tools;
using Shared;
using Shared.Extensions;
using System.ClientModel;

#region RAG
IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = BuildEmbeddingGenerator(ModelMode.Offline);
var vectorStore = new InMemoryVectorStore(
    new InMemoryVectorStoreOptions
    {
        EmbeddingGenerator = embeddingGenerator
    });
InMemoryCollection<Guid, IncidentVectorStoreRecord> collection = vectorStore.GetCollection<Guid, IncidentVectorStoreRecord>("incidents");
await collection.EnsureCollectionExistsAsync();

// Load incident data into vector store
var incidentDataFiles = Directory.GetFiles("IncidentData", "*.md");
int counter = 0;
foreach (var file in incidentDataFiles)
{
    counter++;
    Console.Write($"\rEmbedding Incidents: {counter}/{incidentDataFiles.Length}");
    var content = await File.ReadAllTextAsync(file);
    var record = IncidentVectorStoreRecordParser.Parse(content);
    await collection.UpsertAsync(record);
}
Console.WriteLine();
Console.WriteLine("\rEmbedding complete");

var searchTool = new SearchTool(collection);

#endregion

IChatClient client = BuildChatClient(ModelMode.Offline);

AIAgent agent = client
    .CreateAIAgent(
        instructions: """
            You are a friendly support assistant. 
            Call the available tools if the user asks for help, support, or information about an incident. 
            Do not call tools for greetings or general conversation.
            """,
        tools: [AIFunctionFactory.Create(searchTool.SearchVectorStore)]
    ).AsBuilder()
    .Use(new FunctionCallMiddleware().Handle)
    .Build();

AgentThread thread = agent.GetNewThread();

// Show banner once at start
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("======================================");
Console.WriteLine("         AI Chat Console v1.0     ");
Console.WriteLine("======================================");
Console.ResetColor();
Console.WriteLine("  Type /exit to quit\n");

while (true)
{
    // === USER PROMPT ===
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n┌──────────────────────────────── User Prompt ─────────────────────────────────────┐");
    Console.Write(" > ");
    Console.ResetColor();

    var userPrompt = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userPrompt))
        continue;

    if (userPrompt.Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Exiting chat...");
        Console.ResetColor();
        break;
    }
    var message = new ChatMessage(ChatRole.User, userPrompt);

    // === AI RESPONSE ===
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("└──────────────────────────────────────────────────────────────────────────────────┘");
    Console.WriteLine($"AI Response [{DateTime.Now:HH:mm:ss}]");
    Console.ResetColor();

    var response = string.Empty;
    Console.ForegroundColor = ConsoleColor.Yellow;

    List<AgentRunResponseUpdate> updates = [];
    await foreach (AgentRunResponseUpdate update in agent.RunStreamingAsync(message, thread))
    {
        updates.Add(update);
        Console.Write(update);
    }
    Console.ResetColor();
    Console.WriteLine();

    AgentRunResponse collectedResponseFromStreaming = updates.ToAgentRunResponse();
    Utils.WriteLineInformation($"- Input Tokens (Streaming): {collectedResponseFromStreaming.Usage?.InputTokenCount}");
    Utils.WriteLineInformation($"- Output Tokens (Streaming): {collectedResponseFromStreaming.Usage?.OutputTokenCount} " +
                               $"({collectedResponseFromStreaming.Usage?.GetOutputTokensUsedForReasoning() ?? 0} was used for reasoning)");
    Console.WriteLine("\n────────────────────────────────────");
}

static IChatClient BuildChatClient(ModelMode modelMode)
{
    switch (modelMode)
    {
        case ModelMode.Online:
            var endpoint = new Uri("");
            var apiKey = new ApiKeyCredential("");
            var deploymentName = "gpt-4o";
            var azureClient = new AzureOpenAIClient(endpoint, apiKey);
            return azureClient
                .GetChatClient(deploymentName)
                    .AsIChatClient();
        case ModelMode.Offline:
            return new OllamaChatClient(new Uri("http://localhost:11434/"), "llama3.1:8b");
        default:
            throw new NotSupportedException($"Model mode {modelMode} is not supported.");
    }
}

static IEmbeddingGenerator<string, Embedding<float>> BuildEmbeddingGenerator(ModelMode modelMode)
{
    switch (modelMode)
    {
        case ModelMode.Online:
            var endpoint = new Uri("");
            var apiKey = new ApiKeyCredential("");
            var deploymentName = "text-embedding-ada-002";
            var azureClient = new AzureOpenAIClient(endpoint, apiKey);
            return azureClient
                .GetEmbeddingClient(deploymentName)
                    .AsIEmbeddingGenerator();
        case ModelMode.Offline:
            return new OllamaEmbeddingGenerator(new Uri("http://localhost:11434/"), "all-minilm:33m");
        default:
            throw new NotSupportedException($"Model mode {modelMode} is not supported.");
    }
}
