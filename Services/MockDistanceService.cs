using System;
using System.Threading.Tasks;

namespace LogAI.Services
{
    public class MockDistanceService : IDistanceService
    {
        public Task<decimal> GetDistanceAsync(string origin, string destination)
        {
            
            int hash1 = origin?.ToLower().GetHashCode() ?? 0;
            int hash2 = destination?.ToLower().GetHashCode() ?? 0;
            
            
            Random rnd = new Random(Math.Abs(hash1 ^ hash2));
            decimal distance = rnd.Next(50, 1201);

            return Task.FromResult(distance);
        }
    }
}
