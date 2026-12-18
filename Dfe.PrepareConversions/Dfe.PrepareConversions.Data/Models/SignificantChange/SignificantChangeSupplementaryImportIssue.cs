#nullable enable

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public sealed record SignificantChangeSupplementaryImportIssue(
   string PropertyName,
   string ErrorCode,
   string ErrorMessage);
