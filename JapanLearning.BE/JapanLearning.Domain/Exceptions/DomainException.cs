using System;

namespace JapanLearning.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message)
        {
        }
    }
    
    public class InvalidJlptLevelException : DomainException
    {
        public InvalidJlptLevelException(string level) 
            : base($"Cấp độ JLPT '{level}' không hợp lệ. Chỉ chấp nhận N5, N4, N3, N2, N1.")
        {
        }
    }
}
