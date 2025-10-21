using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using RAG.AI.Demo.Console.Models;

namespace RAG.AI.Demo.Console.Tools;

internal class SearchTool
{
    private readonly InMemoryCollection<Guid, IncidentVectorStoreRecord> _collection;

    public SearchTool(InMemoryCollection<Guid, IncidentVectorStoreRecord> collection)
    {
        _collection = collection;
    }

    public async Task<List<string>> SearchVectorStore(string question)
    {
        List<string> result = [];
        await foreach (VectorSearchResult<IncidentVectorStoreRecord> searchResult in _collection.SearchAsync(question, 3,
                           new VectorSearchOptions<IncidentVectorStoreRecord>
                           {
                               IncludeVectors = false
                           }))
        {
            IncidentVectorStoreRecord record = searchResult.Record;
            result.Add(record.ToString());
        }

        return result;
    }
}