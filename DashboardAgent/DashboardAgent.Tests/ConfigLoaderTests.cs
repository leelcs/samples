using NUnit.Framework;
using DashboardAgent;
using System.IO;
using System.Linq;

namespace DashboardAgent.Tests
{
    public class ConfigLoaderTests
    {
        private const string TestConfigPath = "test_config.xml";

        [SetUp]
        public void Setup()
        {
            string xmlContent = @"
<Configuration>
    <SystemIDs>
        <ID Name=""TestSys"">TS1,TS2</ID>
    </SystemIDs>
    <Repositories>
        <Repository name=""TestSys"">
            <Repos>R1;R2</Repos>
        </Repository>
    </Repositories>
    <Settings>
        <Setting name=""Master"">
            <Threshold>100%</Threshold>
            <N>1000</N>
            <DelayInDays>10</DelayInDays>
        </Setting>
        <Setting name=""TS1_R1"">
            <N>2000</N>
        </Setting>
    </Settings>
</Configuration>";
            File.WriteAllText(TestConfigPath, xmlContent);
        }

        [TearDown]
        public void Teardown()
        {
            if (File.Exists(TestConfigPath))
            {
                File.Delete(TestConfigPath);
            }
        }

        [Test]
        public void Load_ValidConfig_ShouldParseCorrectly()
        {
            var config = ConfigLoader.Load(TestConfigPath);

            Assert.IsNotNull(config);
            Assert.That(config.SystemIDs.Count, Is.EqualTo(1));
            Assert.That(config.SystemIDs.First().Name, Is.EqualTo("TestSys"));
            Assert.That(config.SystemIDs.First().Value, Is.EqualTo("TS1,TS2"));

            Assert.That(config.Repositories.Count, Is.EqualTo(1));
            Assert.That(config.Repositories.First().Repos, Is.EqualTo("R1;R2"));

            Assert.That(config.Settings.Count, Is.EqualTo(2));
            var master = config.Settings.First(s => s.Name == "Master");
            Assert.That(master.Threshold, Is.EqualTo("100%"));
            Assert.That(master.N, Is.EqualTo(1000));
        }

        [Test]
        public void Load_MissingFile_ShouldThrowFileNotFoundException()
        {
            Assert.Throws<FileNotFoundException>(() => ConfigLoader.Load("non_existent_file.xml"));
        }
    }
}
