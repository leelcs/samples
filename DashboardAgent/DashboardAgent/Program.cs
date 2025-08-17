using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

namespace DashboardAgent
{
    public class Program
    {
        private const string StateFilePath = "backlog_state.json";

        public static void Main(string[] args)
        {
            try
            {
                var config = ConfigLoader.Load("Configuration.xml");
                var state = LoadState();
                var masterSetting = config.Settings.FirstOrDefault(s => "Master".Equals(s.Name, StringComparison.OrdinalIgnoreCase));

                if (masterSetting == null)
                {
                    Console.WriteLine("Master settings not found in configuration. Aborting.");
                    return;
                }

                IBacklogFetcher backlogFetcher = new RandomBacklogFetcher();
                ProcessRepositories(config, state, masterSetting, backlogFetcher);

                SaveState(state);
                Console.WriteLine("Dashboard Agent run completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        public static void ProcessRepositories(Configuration config, Dictionary<string, int> state, Setting masterSetting, IBacklogFetcher backlogFetcher)
        {
            foreach (var repoGroup in config.Repositories)
            {
                if (repoGroup.Name == null || repoGroup.Repos == null) continue;

                var systemIds = GetSystemIDsForRepoGroup(config, repoGroup);
                var repos = repoGroup.Repos.Split(';').Select(r => r.Trim()).Distinct();

                foreach (var systemId in systemIds)
                {
                    foreach (var repo in repos)
                    {
                        ProcessSingleRepository(config, state, masterSetting, systemId, repo, backlogFetcher);
                    }
                }
            }
        }

        public static void ProcessSingleRepository(Configuration config, Dictionary<string, int> state, Setting masterSetting, string systemId, string repo, IBacklogFetcher backlogFetcher)
        {
            string repoKey = $"{systemId}_{repo}";
            var setting = GetEffectiveSetting(config, masterSetting, repoKey);

            if (setting.N == null || setting.Threshold == null)
            {
                Console.WriteLine($"  - Skipping {repoKey} due to missing N or Threshold in effective settings.");
                return;
            }

            int lastBacklog = state.ContainsKey(repoKey) ? state[repoKey] : 0;
            int currentBacklog = backlogFetcher.Fetch(systemId, repo);

            Console.WriteLine($"Processing {repoKey}: LastBacklog={lastBacklog}, CurrentBacklog={currentBacklog}");

            double thresholdPercent = ParseThreshold(setting.Threshold);
            int n = setting.N.Value;

            bool isThresholdExceeded = false;
            if (lastBacklog == 0)
            {
                if (currentBacklog > 0)
                {
                    isThresholdExceeded = true;
                }
            }
            else
            {
                double increasePercentage = ((double)(currentBacklog - lastBacklog) / lastBacklog) * 100;
                if (increasePercentage > thresholdPercent)
                {
                    isThresholdExceeded = true;
                    Console.WriteLine($"  - Increase of {increasePercentage:F2}% exceeds threshold of {thresholdPercent}%.");
                }
            }

            if (isThresholdExceeded && currentBacklog > n)
            {
                Console.WriteLine($"  - ALERT! Threshold exceeded AND current backlog ({currentBacklog}) is greater than N ({n}).");
            }
            else
            {
                Console.WriteLine($"  - No alert.");
            }

            state[repoKey] = currentBacklog;
        }

        public static List<string> GetSystemIDsForRepoGroup(Configuration config, Repository repoGroup)
        {
            if (!string.IsNullOrEmpty(repoGroup.SystemIDs))
            {
                return repoGroup.SystemIDs.Split(',').Select(s => s.Trim()).ToList();
            }

            var systemIdGroup = config.SystemIDs.FirstOrDefault(sid => sid.Name != null && sid.Name.Equals(repoGroup.Name, StringComparison.OrdinalIgnoreCase));
            if (systemIdGroup != null && systemIdGroup.Value != null)
            {
                return systemIdGroup.Value.Split(',').Select(s => s.Trim()).ToList();
            }

            return new List<string>();
        }

        public static Setting GetEffectiveSetting(Configuration config, Setting masterSetting, string repoKey)
        {
            var specificSetting = config.Settings.FirstOrDefault(s => repoKey.Equals(s.Name, StringComparison.OrdinalIgnoreCase));

            return new Setting
            {
                Name = repoKey,
                Threshold = specificSetting?.Threshold ?? masterSetting.Threshold,
                N = specificSetting?.N ?? masterSetting.N,
                DelayInDays = specificSetting?.DelayInDays ?? masterSetting.DelayInDays
            };
        }

        public static double ParseThreshold(string threshold)
        {
            if (string.IsNullOrEmpty(threshold)) return 200.0;
            return double.Parse(threshold.Replace("%", ""));
        }

        public static Dictionary<string, int> LoadState()
        {
            if (!File.Exists(StateFilePath))
            {
                return new Dictionary<string, int>();
            }
            var json = File.ReadAllText(StateFilePath);
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
        }

        public static void SaveState(Dictionary<string, int> state)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(state, options);
            File.WriteAllText(StateFilePath, json);
        }
    }
}
