using Linca_David_Lab5_MasterEB.Models;

namespace Linca_David_Lab5_MasterEB.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
