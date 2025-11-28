using Microsoft.ML.Data;

namespace Crisan_Melisa_Lab4_Master.Models
{
    public class DurationInput
    {
        [LoadColumn(0)]
        public string vendor_id;

        [LoadColumn(1)]
        public float rate_code;

        [LoadColumn(2)]
        public float passenger_count;

        [LoadColumn(3)]
        public float trip_time_in_secs;   // label

        [LoadColumn(4)]
        public float trip_distance;

        [LoadColumn(5)]
        public string payment_type;

        [LoadColumn(6)]
        public float fare_amount;
    }

    public class DurationPrediction
    {
        [ColumnName("Score")]
        public float PredictedDuration;
    }
}
