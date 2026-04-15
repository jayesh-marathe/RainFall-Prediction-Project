namespace RainfallPredictionApp.Models
{
    public class RainfallPrediction
    {
        public int Id { get; set; }
        public float Temperature { get; set; }
        public float Humidity { get; set; }
        public float WindSpeed { get; set; }
        public float Pressure { get; set; }
        public float PredictedRainfall { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
