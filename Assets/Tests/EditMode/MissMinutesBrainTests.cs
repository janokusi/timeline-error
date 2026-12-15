using NUnit.Framework;

public class MissMinutesBrainTests
{
    private const float Dt = 1f / 60f;

    private static MinutesState StepNTimes(MinutesState state, int count, Senses senses)
    {
        for (int i = 0; i < count; i++)
        {
            state = MissMinutesBrain.Step(state, senses, Dt);
        }

        return state;
    }

    [Test]
    public void PhasesChangeAtSixSevenAndTenSeconds()
    {
        MinutesState state = MissMinutesBrain.Start();

        // Away for roughly 6 s (360 frames): check a few frames before and after.
        state = StepNTimes(state, 355, default);
        Assert.AreEqual(MinutesPhase.Away, state.Phase);

        state = StepNTimes(state, 15, default); // 370 frames total: past 6 s, still within the 1 s warning
        Assert.AreEqual(MinutesPhase.Warning, state.Phase);

        state = StepNTimes(state, 45, default); // 415 frames total: still warning
        Assert.AreEqual(MinutesPhase.Warning, state.Phase);

        state = StepNTimes(state, 15, default); // 430 frames total: past 7 s
        Assert.AreEqual(MinutesPhase.Watching, state.Phase);

        state = StepNTimes(state, 165, default); // 595 frames total: still watching
        Assert.AreEqual(MinutesPhase.Watching, state.Phase);

        state = StepNTimes(state, 10, default); // 605 frames total: past 10 s
        Assert.AreEqual(MinutesPhase.Away, state.Phase);
    }

    [Test]
    public void ClueWhileAwayLeavesSuspicionAtZero()
    {
        MinutesState state = MissMinutesBrain.Start();
        state = MissMinutesBrain.Step(state, new Senses { CollectedClue = true, ReadingClassified = false }, Dt);

        Assert.AreEqual(MinutesPhase.Away, state.Phase);
        Assert.AreEqual(0f, state.Suspicion);
    }

    [Test]
    public void ClueWhileWatchingAddsForty()
    {
        MinutesState state = new MinutesState
        {
            Phase = MinutesPhase.Watching,
            PhaseTimer = 0f,
            Suspicion = 0f
        };
        state = MissMinutesBrain.Step(state, new Senses { CollectedClue = true, ReadingClassified = false }, Dt);

        Assert.AreEqual(MinutesPhase.Watching, state.Phase);
        Assert.AreEqual(40f, state.Suspicion);
    }

    [Test]
    public void ReadingClassifiedWhileWatchingForOneSecondAddsAboutFifteen()
    {
        MinutesState state = new MinutesState
        {
            Phase = MinutesPhase.Watching,
            PhaseTimer = 0f,
            Suspicion = 0f
        };
        Senses senses = new Senses { CollectedClue = false, ReadingClassified = true };

        state = StepNTimes(state, 60, senses);

        Assert.Greater(state.Suspicion, 14f);
        Assert.Less(state.Suspicion, 16f);
    }

    [Test]
    public void SuspicionDecaysWhileAway()
    {
        MinutesState state = new MinutesState
        {
            Phase = MinutesPhase.Away,
            PhaseTimer = 0f,
            Suspicion = 30f
        };

        state = StepNTimes(state, 120, default); // 2 s away

        Assert.Greater(state.Suspicion, 21f);
        Assert.Less(state.Suspicion, 23f);
    }

    [Test]
    public void HighSuspicionPlusClueWhileWatchingGetsCaughtAndStaysCaught()
    {
        MinutesState state = new MinutesState
        {
            Phase = MinutesPhase.Watching,
            PhaseTimer = 0f,
            Suspicion = 70f
        };

        state = MissMinutesBrain.Step(state, new Senses { CollectedClue = true, ReadingClassified = false }, Dt);
        Assert.AreEqual(MinutesPhase.Caught, state.Phase);

        state = StepNTimes(state, 600, default); // 10 more seconds
        Assert.AreEqual(MinutesPhase.Caught, state.Phase);
    }
}
