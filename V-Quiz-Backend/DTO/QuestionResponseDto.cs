
namespace V_Quiz_Backend.DTO
{
    public class QuestionResponseDto
    {
        public const int DefaultTimeLimitMs = 30000; // 30 seconds
        public string QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string Category { get; set; }
        public List<string> Options { get; set; }
        public int CorrectIndex { get; set; }
        public int? TimeLimitMs { get; set; }
        public string? Audience { get; set; }

        public static QuestionResponseDto ForClient(QuestionResponseDto q) => new()
        {
            QuestionId = q.QuestionId,
            QuestionText = q.QuestionText,
            Options = q.Options,
            Audience = q.Audience,
            TimeLimitMs = q.Audience == "SIRE" ? null : DefaultTimeLimitMs
        };
    }
}
