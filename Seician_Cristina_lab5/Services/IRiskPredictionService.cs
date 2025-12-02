using System.Threading.Tasks;
using Seician_Cristina_lab5.Models;

namespace Seician_Cristina_lab5.Services
{
        public interface IRiskPredictionService
        {
            Task<string> PredictRiskAsync(RiskInput input);
        }

}
