using System;
using System.Text.RegularExpressions;
using RAG.AI.Demo.Console.Models;

internal static class IncidentVectorStoreRecordParser
{
    public static IncidentVectorStoreRecord Parse(string text)
    {
        // Pseudocode:
        // 1. Extract Title, Description, RootCause, Impact, Resolution using regex.
        // 2. Clean up extracted values.
        // 3. Generate a new Guid for Id.
        // 4. Return IncidentVectorStoreRecord.

        string title = Regex.Match(text, @"## Title\s*(.+)", RegexOptions.Singleline).Groups[1].Value.Trim();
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