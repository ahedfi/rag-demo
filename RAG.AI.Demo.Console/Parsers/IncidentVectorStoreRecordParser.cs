using RAG.AI.Demo.Console.Models;
using System.Text.RegularExpressions;

namespace RAG.AI.Demo.Console.Parsers;

internal static class IncidentVectorStoreRecordParser
{
    public static IncidentVectorStoreRecord Parse(string text)
    {
        string title = Regex.Match(text, @"## Title\s*(.+)", RegexOptions.Singleline).Groups[1].Value.Trim().Split("\n\n")[0];
        string description = Regex.Match(text, @"### Description\s*(.+?)(?=\n###|\Z)", RegexOptions.Singleline).Groups[1].Value.Trim();
        string rootCause = Regex.Match(text, @"### Root Cause\s*(.+?)(?=\n###|\Z)", RegexOptions.Singleline).Groups[1].Value.Trim();
        string impact = Regex.Match(text, @"### Impact\s*(.+?)(?=\n###|\Z)", RegexOptions.Singleline).Groups[1].Value.Trim();
        string resolution = Regex.Match(text, @"### Resolution\s*(.+?)(?=\n###|\Z)", RegexOptions.Singleline).Groups[1].Value.Trim();

        return new IncidentVectorStoreRecord
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            RootCause = rootCause,
            Impact = impact,
            Resolution = resolution
        };
    }
}
