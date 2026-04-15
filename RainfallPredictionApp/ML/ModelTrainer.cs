using Microsoft.ML;
using Microsoft.ML.Trainers.FastTree;
using RainfallPredictionApp.Models;

namespace RainfallPredictionApp.ML
{
    public class ModelTrainer
    {
        public static void Train(string csvPath, string modelPath)
        {
            var mlContext = new MLContext(seed: 42);

            var data = mlContext.Data.LoadFromTextFile<ModelInput>(
                path: csvPath,
                hasHeader: true,
                separatorChar: ',');

            var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            var pipeline = mlContext.Transforms.Concatenate("Features",
                    nameof(ModelInput.Temperature),
                    nameof(ModelInput.Humidity),
                    nameof(ModelInput.WindSpeed),
                    nameof(ModelInput.Pressure))
                .Append(mlContext.Regression.Trainers.FastTree(
                    labelColumnName: "Label",
                    featureColumnName: "Features",
                    numberOfTrees: 100,
                    numberOfLeaves: 20,
                    minimumExampleCountPerLeaf: 5));

            var model = pipeline.Fit(split.TrainSet);

            mlContext.Model.Save(model, data.Schema, modelPath);
        }
    }
}
