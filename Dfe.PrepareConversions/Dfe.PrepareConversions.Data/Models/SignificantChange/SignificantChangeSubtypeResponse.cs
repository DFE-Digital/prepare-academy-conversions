namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public sealed record SignificantChangeSubtypeResponse
{
   public SignificantChangeSubtype? Subtype { get; init; }
   public SignificantChangeTaskStatus Status { get; init; } = SignificantChangeTaskStatus.NotStarted;
}
