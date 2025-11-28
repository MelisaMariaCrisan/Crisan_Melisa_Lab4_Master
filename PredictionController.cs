using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System.IO;
using Crisan_Melisa_Lab4_Master;   // schimbă dacă numele tău de namespace e diferit
using static Crisan_Melisa_Lab4_Master.PricePredictionModel;

namespace Crisan_Melisa_Lab4_Master.Controllers
{
    public class PredictionController : Controller
    {
        // GET: /Prediction/Price
        public IActionResult Price()
        {
            return View();
        }

        // POST: /Prediction/Price
        [HttpPost]
        public IActionResult Price(ModelInput input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            // Creăm contextul ML.NET
            MLContext mlContext = new MLContext();

            // Cale corectă către modelul ML.NET
            string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "PricePredictionModel.mlnet");

            if (!System.IO.File.Exists(modelPath))
            {
                ViewBag.Price = "MODEL FILE NOT FOUND!";
                return View(input);
            }

            // Încărcăm modelul ML
            ITransformer mlModel = mlContext.Model.Load(modelPath, out var modelInputSchema);

            // Creăm PredictionEngine
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);

            // Facem predicția
            ModelOutput result = predEngine.Predict(input);

            // Trimitem rezultatul în view
            ViewBag.Price = result.Score;

            return View(input);
        }
    }
}
