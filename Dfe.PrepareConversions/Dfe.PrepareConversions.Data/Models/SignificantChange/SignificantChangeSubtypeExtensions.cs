using System.Collections.Generic;

namespace Dfe.PrepareConversions.Data.Models.SignificantChange;

public static class SignificantChangeSubtypeExtensions
{
   private static readonly Dictionary<SignificantChangeSubtype, string> DisplayText = new()
   {
      [SignificantChangeSubtype.AddSatelliteSite] = "Adding a satellite site",
      [SignificantChangeSubtype.AddSpecialistBase] = "Adding a specialist base to a mainstream academy",
      [SignificantChangeSubtype.AddBoardingProvision] = "Adding boarding provision (establish boarding provision)",
      [SignificantChangeSubtype.ChangeSenProvisionTypeInSpecialAcademy] = "Change in type of SEN (special educational needs) provision in a special academy (redesignation)",
      [SignificantChangeSubtype.DecreaseNurseryProvision] = "Change of age range to decrease nursery provision",
      [SignificantChangeSubtype.RemoveNursery] = "Change of age range to remove a nursery",
      [SignificantChangeSubtype.AddSixthForm] = "Change of age range to add a sixth form",
      [SignificantChangeSubtype.RemoveSixthForm] = "Change of age range to remove a sixth form",
      [SignificantChangeSubtype.CreateAllThroughSchool] = "Change of age range to create an all through school",
      [SignificantChangeSubtype.ChangeAgeRangeSpecialOrApAcademy] = "Change of age range at a Special/AP academy",
      [SignificantChangeSubtype.ChangeAgeRangeSameSchoolType] = "Change of age range without changing school type",
      [SignificantChangeSubtype.SingleSexToCoEducational] = "Change from single sex to co-educational",
      [SignificantChangeSubtype.CoEducationalToSingleSex] = "Change from co-educational to single sex",
      [SignificantChangeSubtype.ChangeSenProvisionTypeInSpecialistBase] = "Changing the type of SEN provision a specialist base offers",
      [SignificantChangeSubtype.ExpandSixthFormProvision] = "Expanding sixth form provision (by increasing the physical capacity)",
      [SignificantChangeSubtype.ExpandSpecialistBase] = "Expansion - increasing the number of pupils in a specialist base",
      [SignificantChangeSubtype.ExpandMainstreamCapacity] = "Expansion - increasing the physical capacity of a mainstream academy",
      [SignificantChangeSubtype.ExpandSpecialOrApPlannedPupils] = "Expansion - increasing the planned number of pupils in a special or alternative provision academy",
      [SignificantChangeSubtype.ThreeTierToTwoTier] = "Move from 3 tier (lower, middle and upper) to a 2 tier system (primary, secondary)",
      [SignificantChangeSubtype.TwoTierToThreeTier] = "Move from a 2 tier system (primary, secondary) to a 3 tier (lower, middle and upper)",
      [SignificantChangeSubtype.ReduceMainstreamCapacity] = "Reduction - decreasing the physical capacity from a mainstream academy",
      [SignificantChangeSubtype.ReduceMainstreamCapacityForNursery] = "Reduction - decreasing the physical capacity of a mainstream academy to accommodate a nursery",
      [SignificantChangeSubtype.ReduceSixthFormProvision] = "Reducing sixth form provision (by removing physical capacity) from a mainstream academy",
      [SignificantChangeSubtype.ReduceSpecialOrApPlannedPupils] = "Reduction - decreasing the planned number of pupils in a special or alternative provision academy",
      [SignificantChangeSubtype.ReduceSpecialistBase] = "Reduction - decreasing the number of pupils in a specialist base",
      [SignificantChangeSubtype.RemoveSatelliteSite] = "Removing a satellite site",
      [SignificantChangeSubtype.RemoveBoardingProvision] = "Removing boarding provision",
      [SignificantChangeSubtype.RemoveSpecialistBase] = "Removing a specialist base from a mainstream academy",
      [SignificantChangeSubtype.RemoveSixthFormProvision] = "Removing sixth form provision",
      [SignificantChangeSubtype.TransferAcademyToAnotherSite] = "Transfer academy to another site"
   };

   public static string ToDisplayText(this SignificantChangeSubtype subtype) =>
      DisplayText.TryGetValue(subtype, out string text) ? text : subtype.ToString();
}
