using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Crisan_Melisa_Lab4_Master.Models;

namespace Crisan_Melisa_Lab4_Master.Controllers
{
    public class TripDurationController : Controller
    {
        public IActionResult Duration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Duration(DurationInput input)
        {
            MLContext mlContext = new MLContext();

            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels", "TripDurationModel.mlnet");

            ITransformer mlModel = mlContext.Model.Load(modelPath, out var schema);


            var predEngine = mlContext.Model.CreatePredictionEngine<DurationInput, DurationPrediction>(mlModel);

            var result = predEngine.Predict(input);

            ViewBag.Duration = result.PredictedDuration;

            return View(input);
        }
    }
}
