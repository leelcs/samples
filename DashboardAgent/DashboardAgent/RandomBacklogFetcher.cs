using System;

namespace DashboardAgent
{
    public class RandomBacklogFetcher : IBacklogFetcher
    {
        public int Fetch(string systemId, string repo)
        {
            int hash = Math.Abs($"{systemId}_{repo}".GetHashCode());
            if ((DateTime.Now.Second + hash) % 10 == 0) return hash % 5000 + 10000;
            return hash % 6000;
        }
    }
}
