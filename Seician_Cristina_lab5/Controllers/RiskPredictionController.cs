using Microsoft.AspNetCore.Mvc;
using Seician_Cristina_lab5.Models;
using Seician_Cristina_lab5.Services;

namespace Seician_Cristina_lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;
        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }
        // GET: /RiskPrediction/Index
        [HttpGet]
        public IActionResult Index()
        {

            var model = new RiskPredictionViewModel();
            return View(model);
        }
        // POST: /RiskPrediction/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
           /* if (!ModelState.IsValid)
            {
                return View(model);
            }*/
            try
            {
                var input = new RiskInput
                {
                    InspectionType = model.InspectionType,
                    ViolationDescription = model.ViolationDescription
                };

                var prediction = await _riskService.PredictRiskAsync(input);
                model.PredictedRisk = prediction;
            }
            catch (Exception ex)
            {
                // Prindem orice eroare de la API și afișăm mesaj în UI
                ModelState.AddModelError("", "An error occurred while calling the prediction API: " + ex.Message);
            }

            return View(model);
        }
    }
}
