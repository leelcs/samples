namespace DashboardAgent
{
    public interface IBacklogFetcher
    {
        int Fetch(string systemId, string repo);
    }
}
