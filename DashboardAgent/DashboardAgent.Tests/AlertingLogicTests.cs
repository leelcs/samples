using NUnit.Framework;
using DashboardAgent;
using System.Collections.Generic;
using System.IO;
using System;

namespace DashboardAgent.Tests
{
    public class MockBacklogFetcher : IBacklogFetcher
    {
        private readonly int _backlogToReturn;
        public MockBacklogFetcher(int backlogToReturn)
        {
            _backlogToReturn = backlogToReturn;
        }
        public int Fetch(string systemId, string repo)
        {
            return _backlogToReturn;
        }
    }

    public class AlertingLogicTests
    {
        private StringWriter? _stringWriter;
        private TextWriter? _originalOutput;

        [SetUp]
        public void Setup()
        {
            _originalOutput = Console.Out;
            _stringWriter = new StringWriter();
            Console.SetOut(_stringWriter);
        }

        [TearDown]
        public void Teardown()
        {
            Console.SetOut(_originalOutput!);
            _stringWriter?.Dispose();
        }

        [Test]
        public void Alert_When_ThresholdExceeded_And_BacklogGreaterThanN()
        {
            var config = new Configuration();
            var state = new Dictionary<string, int> { { "SYS1_REPO1", 5000 } };
            var masterSetting = new Setting { Threshold = "200%", N = 5000 };
            var fetcher = new MockBacklogFetcher(15001);

            Program.ProcessSingleRepository(config, state, masterSetting, "SYS1", "REPO1", fetcher);

            var output = _stringWriter?.ToString();
            Assert.IsTrue(output?.Contains("ALERT"));
        }

        [Test]
        public void NoAlert_When_ThresholdExceeded_But_BacklogNotGreaterThanN()
        {
            var config = new Configuration();
            var state = new Dictionary<string, int> { { "SYS1_REPO1", 5 } };
            var masterSetting = new Setting { Threshold = "200%", N = 5000 };
            var fetcher = new MockBacklogFetcher(4500);

            Program.ProcessSingleRepository(config, state, masterSetting, "SYS1", "REPO1", fetcher);

            var output = _stringWriter?.ToString();
            Assert.IsFalse(output?.Contains("ALERT"));
        }

        [Test]
        public void Alert_When_LastBacklogIsZero_And_BacklogGreaterThanN()
        {
            var config = new Configuration();
            var state = new Dictionary<string, int> { { "SYS1_REPO1", 0 } };
            var masterSetting = new Setting { Threshold = "200%", N = 5000 };
            var fetcher = new MockBacklogFetcher(10000);

            Program.ProcessSingleRepository(config, state, masterSetting, "SYS1", "REPO1", fetcher);

            var output = _stringWriter?.ToString();
            Assert.IsTrue(output?.Contains("ALERT"));
        }

        [Test]
        public void NoAlert_When_LastBacklogIsZero_And_BacklogNotGreaterThanN()
        {
            var config = new Configuration();
            var state = new Dictionary<string, int> { { "SYS1_REPO1", 0 } };
            var masterSetting = new Setting { Threshold = "200%", N = 5000 };
            var fetcher = new MockBacklogFetcher(400);

            Program.ProcessSingleRepository(config, state, masterSetting, "SYS1", "REPO1", fetcher);

            var output = _stringWriter?.ToString();
            Assert.IsFalse(output?.Contains("ALERT"));
        }
    }
}
