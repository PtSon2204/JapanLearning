namespace JapanLearning.Application.Interfaces
{
    // ─── AI Conversation (thi nói, chat với AI) ──────────────────────────────
    public interface IAiConversationService
    {
        /// <summary>
        /// Gửi tin nhắn và nhận phản hồi từ AI, đã được điều chỉnh theo level JLPT
        /// </summary>
        Task<AiChatResponse> ChatAsync(AiConversationContext context, string userMessage, CancellationToken ct = default);

        /// <summary>
        /// Đánh giá level JLPT của người dùng qua bộ câu hỏi assessment ban đầu
        /// </summary>
        Task<LevelAssessmentResult> AssessJlptLevelAsync(IEnumerable<AssessmentAnswer> answers, CancellationToken ct = default);
    }

    // ─── AI Exam Generator (tạo đề thi JLPT) ────────────────────────────────
    public interface IAiExamGeneratorService
    {
        /// <summary>
        /// Tạo bộ đề thi JLPT theo level và loại section (Vocabulary, Grammar, Listening)
        /// </summary>
        Task<GeneratedExamSection> GenerateExamSectionAsync(GenerateExamRequest request, CancellationToken ct = default);
    }

    // ─── Speech Service (nhận diện & đánh giá phát âm) ──────────────────────
    public interface ISpeechService
    {
        /// <summary>Chuyển audio → text (Speech-to-Text)</summary>
        Task<string> SpeechToTextAsync(Stream audioStream, string languageCode = "ja-JP", CancellationToken ct = default);

        /// <summary>Chuyển text → audio (Text-to-Speech, giọng native)</summary>
        Task<Stream> TextToSpeechAsync(string text, string voiceId = "ja-JP-NanamiNeural", CancellationToken ct = default);

        /// <summary>Đánh giá độ chính xác phát âm so với câu mẫu</summary>
        Task<PronunciationScore> EvaluatePronunciationAsync(Stream audioStream, string referenceText, CancellationToken ct = default);
    }

    // ─── DTOs ────────────────────────────────────────────────────────────────
    public record AiConversationContext(
        Guid ConversationId,
        string JlptLevel,          // "N5", "N4", "N3", "N2", "N1"
        string Topic,
        IEnumerable<ChatMessage> History);

    public record ChatMessage(string Role, string Content, DateTime Timestamp);

    public record AiChatResponse(
        string Message,
        string? AudioUrl,          // TTS audio nếu cần
        IEnumerable<string>? SuggestedReplies);

    public record AssessmentAnswer(int QuestionId, string SelectedOption);

    public record LevelAssessmentResult(string DetectedLevel, double ConfidenceScore, string Summary);

    public record GenerateExamRequest(
        string JlptLevel,
        string SectionType,        // "Vocabulary" | "Grammar" | "Listening"
        int QuestionCount);

    public record GeneratedExamSection(
        string SectionType,
        IEnumerable<ExamQuestion> Questions);

    public record ExamQuestion(
        string QuestionText,
        string? AudioUrl,
        IEnumerable<string> Options,
        int CorrectOptionIndex,
        string Explanation);

    public record PronunciationScore(
        double AccuracyScore,
        double FluencyScore,
        double CompletenessScore,
        IEnumerable<WordScore> WordDetails);

    public record WordScore(string Word, double Score, string ErrorType);
}
