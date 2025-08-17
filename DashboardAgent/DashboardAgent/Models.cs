using System.Xml.Serialization;
using System.Collections.Generic;

namespace DashboardAgent
{
    [XmlRoot("Configuration")]
    public class Configuration
    {
        [XmlArray("SystemIDs")]
        [XmlArrayItem("ID")]
        public List<SystemID> SystemIDs { get; set; } = new List<SystemID>();

        [XmlArray("Repositories")]
        [XmlArrayItem("Repository")]
        public List<Repository> Repositories { get; set; } = new List<Repository>();

        [XmlArray("Settings")]
        [XmlArrayItem("Setting")]
        public List<Setting> Settings { get; set; } = new List<Setting>();
    }

    public class SystemID
    {
        [XmlAttribute("Name")]
        public string? Name { get; set; }

        [XmlText]
        public string? Value { get; set; }
    }

    public class Repository
    {
        [XmlAttribute("name")]
        public string? Name { get; set; }

        public string? SystemIDs { get; set; }
        public string? Repos { get; set; }
    }

    public class Setting
    {
        [XmlAttribute("name")]
        public string? Name { get; set; }

        public string? Threshold { get; set; }
        public int? N { get; set; }
        public int? DelayInDays { get; set; }
    }
}
