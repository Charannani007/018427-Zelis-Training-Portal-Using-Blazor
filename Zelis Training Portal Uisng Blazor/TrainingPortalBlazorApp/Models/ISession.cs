namespace TrainingPortalBlazorApp.Models
{
    public interface ISession
    {
        Task SetToken(string token);
        Task<string> GetTokenAsync();
    }
}
