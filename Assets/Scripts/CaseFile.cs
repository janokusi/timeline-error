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
            "Timeline 7749 has branched from the approved path. One variant is living a life that was never authorised. Branches like this one caused the collapse of Timeline 7748. The TVA recognises only one true timeline. Review the case, then prune the branch at the terminal.",
            false,
            new List<Clue>
            {
                new Clue("C1", "This order was signed before the case was even opened.", false)
            }),
        new Document(
            "D2",
            "Variant Profile",
            "Name and face: identical to yours. The variant left the office, moved to the coast and opened a small bakery. Happy, by every measure we have. It is the life you always wanted. Charge: living against the ideals of the TVA.",
            false,
            new List<Clue>
            {
                new Clue("C2", "The branch is stable. It has never harmed another timeline.", true),
                new Clue("C3", "Key lime pie, every Sunday. Same as the pie on your desk.", false)
            }),
        new Document(
            "D3",
            "Analyst Personnel File",
            "Employee: you. Performance excellent, obedience under review. The analyst keeps asking if more than one timeline can exist. Official answer: no. Memory adjusted after each request.",
            true,
            new List<Clue>
            {
                new Clue("C4", "Real answer, restricted: many timelines can live side by side.", true)
            }),
        new Document(
            "D4",
            "Incident Report",
            "The collapse of Timeline 7748 was blamed on a variant. Our records show that no variant was there that day, only a pruning team. Staff must repeat the official version: there is one truth, and it is ours.",
            true,
            new List<Clue>
            {
                new Clue("C5", "Cause of the collapse: the TVA. Timeline 7748 was safe until we came.", true)
            })
    };
}