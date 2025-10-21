using Microsoft.Extensions.VectorData;

namespace RAG.AI.Demo.Console.Models;

internal class IncidentVectorStoreRecord
{
    [VectorStoreKey]
    public required Guid Id { get; set; }

    [VectorStoreData]
    public required string Title { get; set; }

    [VectorStoreData]
    public required string Description { get; set; }

    [VectorStoreData]
    public required string RootCause { get; set; }

    [VectorStoreData]
    public required string Impact { get; set; }

    [VectorStoreData]
    public required string Resolution { get; set; }

    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity, IndexKind = IndexKind.Hnsw)]
    public string? Embedding => $"Title: {Title} - Description: {Description} - RootCause: {RootCause} - Impact: {Impact} - Resolution: {Resolution}";
    
    override public string ToString()
    {
        return $"Title: {Title} - Description: {Description} - RootCause: {RootCause} - Impact: {Impact} - Resolution: {Resolution} ";
    }

}
