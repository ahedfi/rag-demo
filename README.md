![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet)
![License](https://img.shields.io/github/license/TNOSC/OtripleS.Api?color=green)
# 🧠 RAG AI Console

A console-based AI assistant for incident support, leveraging Retrieval-Augmented Generation (RAG) and vector search. The assistant loads incident data, embeds it into a vector store, and provides friendly, tool-assisted responses to user queries about incidents.


![AI Chat Console](docs/output.png)
## Features

- Loads incident records from markdown files.
- Embeds incident data using local or Azure OpenAI embedding models.
- Stores and searches incidents using an in-memory vector store.
- AI agent responds to user queries, calling tools only for incident-related support.
- Friendly, conversational console interface.


## Prerequisites

- .NET 10 SDK
- Access to Ollama (for offline mode) or Azure OpenAI (for online mode)
- Incident markdown files in the `IncidentData` directory

The embedding generator is configured in `Program.cs` via the `BuildEmbeddingGenerator` method. This is a core part of the RAG workflow, as it powers the vector search capabilities of the assistant.


## 🛠 Configuration

The chat client can run in either **Online** or **Offline** mode:

```csharp
IChatClient client = BuildChatClient(ModelMode.Offline); // or ModelMode.Online
```

## 🔑 Online Mode Setup

To use Azure OpenAI:

- Ensure your Azure OpenAI resource is deployed and accessible.
- Replace the following in BuildChatClient():
```csharp
var endpoint = new Uri("https://YOUR-RESOURCE-NAME.openai.azure.com/");
var apiKey = new ApiKeyCredential("YOUR-API-KEY");
var deploymentName = "gpt-4o"; // Or your configured deployment
```

- Replace the following in BuildEmbeddingGenerator():
```csharp
var endpoint = new Uri("https://YOUR-RESOURCE-NAME.openai.azure.com/");
var apiKey = new ApiKeyCredential("YOUR-API-KEY");
var deploymentName = "text-embedding-ada-002"; // Or your configured deployment
```

## 🦙 Offline Mode Setup

Make sure Ollama is running locally:
```bash
ollama run llama3.1:8b
ollama run all-minilm:33m
```

## Project Structure

- `Program.cs` - Main entry point, agent setup, and chat loop.
- `IncidentData/` - Markdown files for each incident.
- `Models/IncidentVectorStoreRecord.cs` - Incident data model.
- `Parsers/IncidentVectorStoreRecordParser.cs` - Parses markdown into model.
- `Tools/SearchTool.cs` - Vector search tool for incidents.
- `Middlewares/FunctionCallMiddleware.cs` - Handles tool invocation logic.
- `Shared/` - Utility and extension methods.

## 📦 Dependencies

This project relies on the following NuGet packages:

- **[Microsoft.Agents.AI](https://www.nuget.org/packages/Microsoft.Agents.AI)**  
  `Version: 1.0.0-preview.251016.1`  
  Provides core abstractions and components for building AI-powered agents using Microsoft’s agent framework. *(Preview)*

- **[Microsoft.Extensions.AI.Ollama](https://www.nuget.org/packages/Microsoft.Extensions.AI.Ollama)**  
  `Version: 9.7.0-preview.1.25356.2`  
  Integration for using Ollama LLMs with .NET's AI extensibility framework. *(Preview)*

- **[Microsoft.Extensions.AI.OpenAI](https://www.nuget.org/packages/Microsoft.Extensions.AI.OpenAI)**  
  `Version: 9.9.1-preview.1.25474.6`  
  Connects OpenAI models to the Microsoft AI abstractions for seamless integration. *(Preview)*

- **[Azure.AI.OpenAI](https://www.nuget.org/packages/Azure.AI.OpenAI)**  
  `Version: 2.3.0-beta.2`  
  Azure SDK for accessing OpenAI models via the Azure OpenAI Service. *(Beta)*

- **[Microsoft.SemanticKernel.Connectors.InMemory](https://www.nuget.org/packages/Microsoft.SemanticKernel.Connectors.InMemory)**  
  `Version: 1.66.0-preview`  
  In-memory connector for Semantic Kernel used for lightweight, local memory storage. *(Preview)*

> ⚠️ **Note:** All packages are either in **preview** or **beta**, which may include breaking changes or limited support. Use with caution in production environments.

## License

MIT License
