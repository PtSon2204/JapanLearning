namespace JapanLearning.Domain.Enums
{
    public enum SubscriptionPlan //gói dịch vụ
    {
        Free    = 1,  
        Premium = 2   
    }

    public enum PaymentStatus
    {
        Pending   = 1,  
        Completed = 2,  
        Failed    = 3,  
        Refunded  = 4  
    }
}
