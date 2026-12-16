public static class Tuning
{
    public const int KeyCluesNeeded = 3;
    public const int RiskKeyCluesNeeded = 1;
    public const int RiskEscapeMaxSuspicion = 50;

    public const float MinutesAwaySeconds = 6f;
    public const float MinutesWarningSeconds = 1f;
    public const float MinutesWatchingSeconds = 3f;

    public const int SuspicionPerClueWhileWatching = 40;
    public const float SuspicionPerSecondClassifiedWhileWatching = 15f;
    public const float SuspicionDecayPerSecond = 4f;

    public const int CaughtThreshold = 100;
}
