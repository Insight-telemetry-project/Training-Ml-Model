using MongoDB.Bson.Serialization.Attributes;

namespace Training_ML_Model.Models.Schema
{
    public class TelemetrySensorFields
    {

        [BsonElement("Fields")]
        public Dictionary<string, double> Fields { get; set; } = new();

        [BsonElement("timestep")]
        public int Timestep { get; set; }

        [BsonElement("Master Index")]
        public int MasterIndex { get; set; }
    }
}
