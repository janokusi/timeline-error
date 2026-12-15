using System.Collections.Generic;

public static class CaseFile
{
    public sealed class Clue
    {
        public string Id { get; }
        public string Text { get; }
        public bool IsKey { get; }

        public Clue(string id, string text, bool isKey)
        {
            Id = id;
            Text = text;
            IsKey = isKey;
        }
    }

    public sealed class Document
    {
        public string Id { get; }
        public string Title { get; }
        public string Body { get; }
        public bool IsClassified { get; }
        public IReadOnlyList<Clue> Clues { get; }

        public Document(string id, string title, string body, bool isClassified, IReadOnlyList<Clue> clues)
        {
            Id = id;
            Title = title;
            Body = body;
            IsClassified = isClassified;
            Clues = clues;
        }
    }

    public static IReadOnlyList<Document> Documents { get; } = new List<Document>
    {
        new Document(
            "D1",
            "Pruning Order",
            "[PLACEHOLDER] D1 body",
            false,
            new List<Clue>
            {
                new Clue("C1", "[PLACEHOLDER] C1 clue", false)
            }),
        new Document(
            "D2",
            "Variant Profile",
            "[PLACEHOLDER] D2 body",
            false,
            new List<Clue>
            {
                new Clue("C2", "[PLACEHOLDER] C2 clue", true),
                new Clue("C3", "[PLACEHOLDER] C3 clue", false)
            }),
        new Document(
            "D3",
            "Analyst Personnel File",
            "[PLACEHOLDER] D3 body",
            true,
            new List<Clue>
            {
                new Clue("C4", "[PLACEHOLDER] C4 clue", true)
            }),
        new Document(
            "D4",
            "Incident Report",
            "[PLACEHOLDER] D4 body",
            true,
            new List<Clue>
            {
                new Clue("C5", "[PLACEHOLDER] C5 clue", true)
            })
    };
}
