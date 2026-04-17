namespace OnDemandCarWash.Api.Washers
{
    public class WasherService : IWasherService
    {
        public string GetJobs() => "Jobs loaded";
    }

    public interface IWasherService
    {
        string GetJobs();
    }

    public interface IWasherRepository { }
    public class WasherRepository : IWasherRepository { }
}