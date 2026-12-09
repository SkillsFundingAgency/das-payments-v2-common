namespace SFA.DAS.Payments.Model.Core.Entities
{
    public enum EmploymentValidationStatus : byte
    {
        NotChecked = 1,
        Pending,
        Employed,
        NotEmployed,
        Failed
    }
}