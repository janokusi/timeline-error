public enum MinutesPhase
{
    Away,
    Warning,
    Watching,
    Caught
}

public struct MinutesState
{
    public MinutesPhase Phase;
    public float PhaseTimer;
    public float Suspicion;
}

public struct Senses
{
    public bool CollectedClue;
    public bool ReadingClassified;
}

public static class MissMinutesBrain
{
    public static MinutesState Start()
    {
        return new MinutesState
        {
            Phase = MinutesPhase.Away,
            PhaseTimer = 0f,
            Suspicion = 0f
        };
    }

    public static MinutesState Step(MinutesState s, Senses senses, float dt)
    {
        // Rule 1: Caught is sticky.
        if (s.Phase == MinutesPhase.Caught)
        {
            return s;
        }

        // Rule 2: advance the timer and cycle Away (6 s) -> Warning (1 s) -> Watching (3 s) -> Away.
        float timer = s.PhaseTimer + dt;
        MinutesPhase phase = s.Phase;

        switch (s.Phase)
        {
            case MinutesPhase.Away:
                if (timer >= Tuning.MinutesAwaySeconds)
                {
                    phase = MinutesPhase.Warning;
                    timer = 0f;
                }
                break;
            case MinutesPhase.Warning:
                if (timer >= Tuning.MinutesWarningSeconds)
                {
                    phase = MinutesPhase.Watching;
                    timer = 0f;
                }
                break;
            case MinutesPhase.Watching:
                if (timer >= Tuning.MinutesWatchingSeconds)
                {
                    phase = MinutesPhase.Away;
                    timer = 0f;
                }
                break;
        }

        float suspicion = s.Suspicion;

        // Rule 3: while Watching, a collected clue adds 40 and reading classified adds 15 * dt.
        if (phase == MinutesPhase.Watching)
        {
            if (senses.CollectedClue)
            {
                suspicion += Tuning.SuspicionPerClueWhileWatching;
            }

            if (senses.ReadingClassified)
            {
                suspicion += Tuning.SuspicionPerSecondClassifiedWhileWatching * dt;
            }
        }

        // Rule 4: while Away or Warning, suspicion decays by 4 * dt, never below zero.
        if (phase == MinutesPhase.Away || phase == MinutesPhase.Warning)
        {
            suspicion -= Tuning.SuspicionDecayPerSecond * dt;
            if (suspicion < 0f)
            {
                suspicion = 0f;
            }
        }

        // Rule 5: reaching the threshold makes the phase Caught in the same step.
        if (suspicion >= Tuning.CaughtThreshold)
        {
            phase = MinutesPhase.Caught;
        }

        return new MinutesState
        {
            Phase = phase,
            PhaseTimer = timer,
            Suspicion = suspicion
        };
    }
}
