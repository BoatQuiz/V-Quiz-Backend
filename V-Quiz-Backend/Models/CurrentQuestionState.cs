using MongoDB.Bson.Serialization.Attributes;

namespace V_Quiz_Backend.Models
{
    public class CurrentQuestionState
    {
        public string QuestionId { get; set; } = string.Empty;
        public string QuestionText { get; set; }
        public string Category { get; set; }
        public DateTime AskedAtUtc { get; set; }
        public int? TimeLimitMs { get; set; }

        public List<string> ShuffledOptions { get; set; } = [];

        public int CorrectIndex { get; set; }

        [BsonElement("explanation")]
        [BsonIgnoreIfNull]
        public string? Explanation { get; set; }
        }

}
