namespace ForexRealtimeApi.Models
{

    public interface ITokenService
    {
        string GenerateToken(string userId, string username);
    }
}

