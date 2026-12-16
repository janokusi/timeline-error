using NUnit.Framework;

public class InvestigationTests
{
    [Test]
    public void CollectingSameClueTwiceCountsOnce()
    {
        Investigation investigation = new Investigation();

        Assert.IsTrue(investigation.TryCollect("C2"));
        Assert.IsTrue(investigation.IsCollected("C2"));
        Assert.IsFalse(investigation.TryCollect("C2"));
        Assert.AreEqual(1, investigation.KeyCluesFound);
    }

    [Test]
    public void TwoKeyCluesMeansCannotResist()
    {
        Investigation investigation = new Investigation();

        investigation.TryCollect("C2");
        investigation.TryCollect("C4");

        Assert.AreEqual(2, investigation.KeyCluesFound);
        Assert.IsFalse(investigation.CanResist);
    }

    [Test]
    public void ThreeKeyCluesMeansCanResist()
    {
        Investigation investigation = new Investigation();

        investigation.TryCollect("C2");
        investigation.TryCollect("C4");
        investigation.TryCollect("C5");

        Assert.AreEqual(3, investigation.KeyCluesFound);
        Assert.IsTrue(investigation.CanResist);
    }

    [Test]
    public void CollectingNonKeyCluesDoesNotRaiseKeyCluesFound()
    {
        Investigation investigation = new Investigation();

        investigation.TryCollect("C1");
        investigation.TryCollect("C3");

        Assert.AreEqual(0, investigation.KeyCluesFound);
        Assert.IsFalse(investigation.CanResist);
    }

    [Test]
    public void LoopStartsAtOne()
    {
        Investigation investigation = new Investigation();
        Assert.AreEqual(1, investigation.Loop);
    }

    [Test]
    public void UnknownClueIsNotCollected()
    {
        Investigation investigation = new Investigation();

        Assert.IsFalse(investigation.TryCollect("C99"));
        Assert.IsFalse(investigation.IsCollected("C99"));
    }
    [Test]
    public void ResetLoopRemembersCollectedCluesAndBumpsLoop()
    {
        Investigation investigation = new Investigation();

        investigation.TryCollect("C2");
        investigation.TryCollect("C4");

        Assert.AreEqual(2, investigation.KeyCluesFound);
        Assert.AreEqual(1, investigation.Loop);
        Assert.IsTrue(investigation.IsCollected("C2"));
        Assert.IsTrue(investigation.IsCollected("C4"));

        investigation.ResetLoop();

        Assert.AreEqual(0, investigation.KeyCluesFound);
        Assert.AreEqual(2, investigation.Loop);
        Assert.IsFalse(investigation.IsCollected("C2"));
        Assert.IsFalse(investigation.IsCollected("C4"));
        Assert.IsTrue(investigation.IsRemembered("C2"));
        Assert.IsTrue(investigation.IsRemembered("C4"));
    }

    [Test]
    public void FullRestartClearsRememberedCluesAndResetsLoop()
    {
        Investigation investigation = new Investigation();

        investigation.TryCollect("C2");
        investigation.ResetLoop();

        Assert.AreEqual(2, investigation.Loop);
        Assert.IsTrue(investigation.IsRemembered("C2"));

        investigation.FullRestart();

        Assert.AreEqual(1, investigation.Loop);
        Assert.IsFalse(investigation.IsRemembered("C2"));
        Assert.IsFalse(investigation.IsCollected("C2"));
        Assert.AreEqual(0, investigation.KeyCluesFound);
    }
}
