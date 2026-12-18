using Dfe.PrepareConversions.Data.Models.SignificantChange;
using System.Collections.Generic;

namespace Dfe.PrepareConversions.ViewModels;

public sealed record SignificantChangeTaskApplicationInformationViewModel(
   SignificantChangeApplicationImportGroupStatus ImportStatus,
   IReadOnlyList<SignificantChangeApplicationInformationFieldViewModel> Fields);
