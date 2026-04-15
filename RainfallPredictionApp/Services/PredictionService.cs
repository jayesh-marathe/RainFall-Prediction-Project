using Microsoft.ML;
using RainfallPredictionApp.Models;

namespace RainfallPredictionApp.Services
{
    public class PredictionService
    {
        private readonly PredictionEngine<ModelInput, ModelOutput> _engine;

        public PredictionService(IWebHostEnvironment env)
        {
            var mlContext = new MLContext(seed: 42);

            string contentRoot = env.ContentRootPath;
            string modelPath = Path.Combine(contentRoot, "ML", "model.zip");
            string csvPath = Path.Combine(contentRoot, "Data", "rainfall.csv");

            bool needsRetrain = !File.Exists(modelPath);

            if (!needsRetrain && File.Exists(csvPath))
            {
                var csvTime = File.GetLastWriteTimeUtc(csvPath);
                var modelTime = File.GetLastWriteTimeUtc(modelPath);
                if (csvTime > modelTime)
                    needsRetrain = true;
            }

            if (needsRetrain)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(modelPath)!);
                RainfallPredictionApp.ML.ModelTrainer.Train(csvPath, modelPath);
            }

            var model = mlContext.Model.Load(modelPath, out _);
            _engine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
        }

        public float Predict(ModelInput input)
        {
            var result = _engine.Predict(input);
            return MathF.Max(0f, result.Score);
        }
    }
}
