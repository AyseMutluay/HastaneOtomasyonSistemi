using System.Threading.Tasks;

namespace HospitalAutomation.Services
{
    public interface IAIService
    {
        Task<string> AnalyzeAsync(string prompt);
    }
}
