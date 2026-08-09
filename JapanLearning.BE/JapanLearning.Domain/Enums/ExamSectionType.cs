namespace JapanLearning.Domain.Enums
{
    /// <summary>Các section trong bài thi JLPT</summary>
    public enum ExamSectionType
    {
        Vocabulary = 1,  // 語彙 — Từ vựng
        Grammar    = 2,  // 文法 — Ngữ pháp & đọc hiểu
        Listening  = 3,  // 聴解 — Nghe
        Speaking   = 4   // 話す — Nói (optional, không có trong JLPT chính thức)
    }
}
