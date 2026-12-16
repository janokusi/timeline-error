using NUnit.Framework;

public class DecisionTests
{
    [Test]
    public void ObeyGivesObeyed()
    {
        Assert.AreEqual(Ending.Obeyed, Investigation.Decide(Choice.Obey, 0, 100f));
    }

    [Test]
    public void ResistWithTwoKeyCluesGivesNone()
    {
        Assert.AreEqual(Ending.None, Investigation.Decide(Choice.Resist, 2, 0f));
    }

    [Test]
    public void ResistWithThreeKeyCluesGivesResisted()
    {
        Assert.AreEqual(Ending.Resisted, Investigation.Decide(Choice.Resist, 3, 100f));
    }

    [Test]
    public void RiskAtSuspicion49GivesEscaped()
    {
        Assert.AreEqual(Ending.Escaped, Investigation.Decide(Choice.Risk, 1, 49f));
    }

    [Test]
    public void RiskAtSuspicion50GivesCaught()
    {
        Assert.AreEqual(Ending.Caught, Investigation.Decide(Choice.Risk, 1, 50f));
    }

    [Test]
    public void RiskWithNoKeyCluesGivesNone()
    {
        Assert.AreEqual(Ending.None, Investigation.Decide(Choice.Risk, 0, 0f));
    }
}
