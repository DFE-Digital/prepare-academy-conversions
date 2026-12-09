using Microsoft.FeatureManagement;

namespace Dfe.PrepareConversions.Data.Features;

public class PathFor
{
   private readonly bool _useAcademisationApplication;

   public PathFor(IFeatureManager features)
   {
      _useAcademisationApplication = features.IsEnabledAsync(FeatureFlags.UseAcademisationApplication).Result;
   }
   public string GetApplicationByReference => _useAcademisationApplication ? "/application/{0}/applicationReference" : "/v2/apply-to-become/application/{0}";
   public static string GetAllProjects => "/legacy/projects";
   public static string DownloadProjectExport => "/export/export-projects";
   public static string GetProjectById => "/legacy/project/{0}";
   public static string GetFormAMatProjectById => "/conversion-project/formamatproject/{0}";
   public static string UpdateProject => "/legacy/project/{0}";

   public static string GetProjectsForGroup => "/conversion-project/projects-for-group/{0}";
   public static string GetFilterParameters => "/legacy/projects/status";
   public static string AddProjectNote => "/legacy/project/{0}/notes";
   public static string AddSchoolImprovementPlan => "/conversion-project/{0}/school-improvement-plans";
   public static string UpdateSchoolImprovementPlan => "/conversion-project/{0}/school-improvement-plans/{1}";
   public static string GetSchoolImprovementPlans => "/conversion-project/{0}/school-improvement-plans";
   public static string SetExternalApplicationForm => "/conversion-project/{0}/setExternalApplicationForm";
   public static string SetPerformanceData => "/conversion-project/{0}/SetPerformanceData";
   public static string SetIncomingTrust => "/conversion-project/{0}/SetIncomingTrust";
   public static string SetSchoolOverview => "/conversion-project/{0}/SetSchoolOverview";
   public static string SetConversionPublicEqualityDuty => "/conversion-project/{0}/public-equality-duty";

   public static string SetTransferPublicEqualityDuty => "/transfer-project/{0}/public-equality-duty";
   public static string SetAssignedUser => "/conversion-project/{0}/SetAssignedUser";
   public static string SetFormAMatAssignedUser => "/conversion-project/{0}/SetFormAMatAssignedUser";
   public static string DeleteConversionProject => "/conversion-project/{0}/delete";
   public static string GetRoleCapabilities => "/role-capabilities/capabilities";
   public static string GetAllProjectsV2 => "/conversion-project/projects";
   public static string GetFormAMatProjects => "/conversion-project/FormAMatProjects";
   public static string SearchFormAMatProjects => "/conversion-project/search-formamatprojects";
   public static string SetFormAMatProjectReference => "/conversion-project/{0}/SetFormAMatProjectReference";
   public static string SetProjectDates => "/conversion-project/{0}/SetProjectDates";
   public static string SetSfsoCommissioning => "/conversion-project/{0}/sfso-commissioning";
   public static string GetOpeningDateHistoryForConversionProject => "/conversion-project/{0}/conversion-date-history";
   public static string CreateNewProjectGroup => "/project-group/create-project-group";
   public static string GetProjectGroups => "/project-group/get-project-groups";
   public static string CreateSignificantChangeProject => "/significant-change";
   public static string GetSignificantChangeProjectById => "/significant-change/{0}";
   public static string GetAllSignificantChangeProjects => "/significant-change/search";
   public static string GetSignificantChangeFilterParameters => "/significant-change/filter-parameters";
   public static string SetSignificantChangeAssignedUser => "/significant-change/{0}/SetAssignedUser";
   public static string RecordSignificantChangeDecision => "/significant-change/decision";
   public static string GetSignificantChangeDecision => "/significant-change/decision/{0}";
   public static string SetSignificantChangeOtherStakeholderEngagement => "/significant-change/{0}/SetOtherStakeholderEngagement";
   public static string SetSignificantChangeConsultationDuration => "/significant-change/{0}/SetConsultationDuration";
   public static string SetSignificantChangeEqualitiesImpactAssessment => "/significant-change/{0}/SetEqualitiesImpactAssessment";
   public static string SetSignificantChangeReligiousBodyConsultation => "/significant-change/{0}/SetReligiousBodyConsultation";
   public static string SetSignificantChangeLocalAuthorityObjections => "/significant-change/{0}/SetLocalAuthorityObjections";
   public static string SetSignificantChangeProjectDates => "/significant-change/{0}/SetSignificantChangeProjectDates";
   public static string SetSignificantChangeLandTransaction => "/significant-change/{0}/SetSignificantChangeLandTransaction";
   public static string SetSignificantChangeFunding => "/significant-change/{0}/SetFunding";
   public static string SetSignificantChangePlanningPermission => "/significant-change/{0}/SetPlanningPermission";
   public static string SetSignificantChangeOfstedInspection => "/significant-change/{0}/SetOfstedInspection";
   public static string AdmissionsVariationRecommendation => "/significant-change/{0}/AdmissionsVariationRecommendation";
   public static string SetSignificantChangeRecommendation => "/significant-change/{0}/SetRecommendation";
   public static string SetSignificantChangeClearance => "/significant-change/{0}/SetClearance";
   public static string SetSignificantChangeHqtfConsideration => "/significant-change/{0}/SetHQTFConsideration";
   public static string SetSignificantChangeFhaRisksOrIssuesRaised => "/significant-change/{0}/SetFHARisksOrIssuesRaised";
   public static string SetSignificantChangeAdmissionsVariation => "/significant-change/{0}/SetAdmissionsVariation";
   public static string SetSignificantChangeSpecialSchoolSatelliteConsiderations => "/significant-change/{0}/SpecialSchoolSatelliteConsiderations";
   public static string SetSignificantChangeSatelliteSiteArrangement => "/significant-change/{0}/SatelliteSiteArrangement";
   public static string SetSignificantChangeMainstreamSchoolSatelliteConsiderations => "/significant-change/{0}/MainstreamSchoolSatelliteConsiderations";
   public static string SetSignificantChangeSpecialistBaseConsiderations => "/significant-change/{0}/SpecialistBaseConsiderations";
   public static string SetSignificantChangeTrustExperienceAndGovernance => "/significant-change/{0}/TrustExperienceAndGovernance";
   public static string SetSignificantChangeImpactOnSenProvision => "/significant-change/{0}/ImpactOnSenProvision";
   public static string SetSignificantChangeSubtype => "/significant-change/{0}/Subtype";
   public static string SetSignificantChangeLocalSenPlans => "/significant-change/{0}/LocalSenPlans";
   public static string SetSignificantChangeAcademyPerformanceConcerns => "/significant-change/{0}/AcademyPerformanceConcerns";

}
