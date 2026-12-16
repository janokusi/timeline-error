using System.Collections.Generic;

public enum Choice
{
    Obey,
    Resist,
    Risk
}

public enum Ending
{
    None,
    Obeyed,
    Resisted,
    Escaped,
    Caught
}

public class Investigation
{
    private readonly HashSet<string> collected = new HashSet<string>();
    private readonly HashSet<string> remembered = new HashSet<string>();

    public int Loop { get; private set; } = 1;

    public bool TryCollect(string clueId)
    {
        if (string.IsNullOrEmpty(clueId))
        {
            return false;
        }

        bool exists = false;
        foreach (CaseFile.Document document in CaseFile.Documents)
        {
            foreach (CaseFile.Clue clue in document.Clues)
            {
                if (clue.Id == clueId)
                {
                    exists = true;
                    break;
                }
            }
            if (exists)
            {
                break;
            }
        }

        if (!exists)
        {
            return false;
        }

        if (collected.Contains(clueId))
        {
            return false;
        }

        collected.Add(clueId);
        return true;
    }

    public bool IsCollected(string clueId)
    {
        if (string.IsNullOrEmpty(clueId))
        {
            return false;
        }

        return collected.Contains(clueId);
    }

    public void ResetLoop()
    {
        foreach (string clueId in collected)
        {
            remembered.Add(clueId);
        }

        collected.Clear();
        Loop++;
    }

    public void FullRestart()
    {
        collected.Clear();
        remembered.Clear();
        Loop = 1;
    }

    public bool IsRemembered(string clueId)
    {
        if (string.IsNullOrEmpty(clueId))
        {
            return false;
        }

        return remembered.Contains(clueId);
    }

    public int KeyCluesFound
    {
        get
        {
            int count = 0;
            foreach (CaseFile.Document document in CaseFile.Documents)
            {
                foreach (CaseFile.Clue clue in document.Clues)
                {
                    if (clue.IsKey && collected.Contains(clue.Id))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }

    public bool CanResist => KeyCluesFound >= Tuning.KeyCluesNeeded;

        public static Ending Decide(Choice choice, int keyCluesFound, float suspicion)
    {
        switch (choice)
        {
            case Choice.Obey:
                return Ending.Obeyed;
            case Choice.Resist:
                return keyCluesFound >= Tuning.KeyCluesNeeded ? Ending.Resisted : Ending.None;
            case Choice.Risk:
                if (keyCluesFound < Tuning.RiskKeyCluesNeeded)
                {
                    return Ending.None;
                }
                return suspicion < Tuning.RiskEscapeMaxSuspicion ? Ending.Escaped : Ending.Caught;
            default:
                return Ending.None;
        }
    }
}