using System.IO;
using System.Xml.Serialization;

namespace DashboardAgent
{
    public static class ConfigLoader
    {
        public static Configuration Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Configuration file not found.", path);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(Configuration));
            using (StreamReader reader = new StreamReader(path))
            {
                var config = (Configuration?)serializer.Deserialize(reader);
                if (config == null)
                {
                    throw new InvalidOperationException("Failed to deserialize configuration XML.");
                }
                return config;
            }
        }
    }
}
