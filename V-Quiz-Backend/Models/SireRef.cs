using MongoDB.Bson.Serialization.Attributes;

namespace V_Quiz_Backend.Models
{
    public class SireRef
    {
        [BsonElement("id")]
        public string SireId { get; set; } = string.Empty;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("vesselTypes")]
        public List<string> VesselTypes { get; set; } = [];

        [BsonElement("libraryVersion")]
        public string? LibraryVersion { get; set;}

    }
}
