using NUnit.Framework;

public class SetupTests
{
    [Test]
    public void TuningIsCompiledIntoTimelineErrorAssembly()
    {
        string assemblyName = typeof(Tuning).Assembly.GetName().Name;
        Assert.AreEqual("TimelineError", assemblyName);
    }
}
