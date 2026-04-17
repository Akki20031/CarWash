namespace OnDemandCarWash.Api.Admin
{
    public class AdminService : IAdminService
    {
        public string Dashboard() => "Admin dashboard";
    }

    public interface IAdminService
    {
        string Dashboard();
    }
}

