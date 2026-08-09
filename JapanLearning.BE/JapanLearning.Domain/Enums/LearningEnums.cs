namespace JapanLearning.Domain.Enums
{
    /// <summary>Trạng thái bài học của người dùng</summary>
    public enum LessonStatus
    {
        NotStarted  = 1,
        InProgress  = 2,
        Completed   = 3
    }

    /// <summary>Loại câu hỏi trong bài học / bài thi</summary>
    public enum QuestionType
    {
        MultipleChoice   = 1,  
        FillInTheBlank   = 2,  
        Matching         = 3,  
        ListeningChoice  = 4,  
        SpeakingPrompt   = 5   
    }
}
