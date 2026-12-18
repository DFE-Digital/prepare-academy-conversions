using AutoFixture;
using AutoFixture.Dsl;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models;
using Dfe.PrepareConversions.Data.Models.AcademisationApplication;
using Dfe.PrepareConversions.Data.Models.KeyStagePerformance;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Models.UserRole;
using Dfe.PrepareConversions.Data.Services;
using Dfe.PrepareConversions.Tests.Customisations;
using Dfe.PrepareTransfers.Data.Models.AdvisoryBoardDecision;
using Dfe.PrepareTransfers.Data.TRAMS.Models;
using Dfe.PrepareTransfers.Data.TRAMS.Models.AcademyTransferProject;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Trusts;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;

namespace Dfe.PrepareConversions.Tests.Pages;

public abstract partial class BaseIntegrationTests
{
   private readonly string[] _routes = [AcademyTypeAndRoutes.Voluntary, AcademyTypeAndRoutes.Sponsored];
   protected readonly decimal _revenueCarryForwardAtEndMarchCurrentYear = (decimal)8.00;

   protected IEnumerable<AcademyConversionProject> AddGetProjects(Action<AcademyConversionProject> postSetup = null,
      int? recordCount = null,
      AcademyConversionSearchModelV2 searchModel = null,
      bool isReadOnly = false)
   {
      List<AcademyConversionProject> projects = _fixture
         .Build<AcademyConversionProject>()
         .With(x => x.AcademyTypeAndRoute, _routes[Random.Shared.Next(0, _routes.Length)])
         .With(x => x.IsReadOnly, isReadOnly)
         .CreateMany()
         .Select(x =>
         {
            postSetup?.Invoke(x);
            return x;
         })
         .ToList();

      ApiV2Wrapper<IEnumerable<AcademyConversionProject>> response = new()
      {
         Data = projects, Paging = new ApiV2PagingInfo { RecordCount = recordCount ?? projects.Count, Page = 0 }
      };

      searchModel ??= new AcademyConversionSearchModelV2
      {
         Page = 1,
         Count = 10,
         TitleFilter = null,
         StatusQueryString = [],
         DeliveryOfficerQueryString = [],
         RegionQueryString = [],
         LocalAuthoritiesQueryString = [],
         AdvisoryBoardDatesQueryString = []
      };

      _factory.AddPostWithJsonRequest(PathFor.GetAllProjectsV2, searchModel, response);
      return projects;
   }

   protected IEnumerable<SignificantChangeProjectResponse> AddGetSignificantChangeProjects(
      Action<SignificantChangeProjectResponse> postSetup = null,
      int? recordCount = null,
      GetSignificantProjectsQuery searchModel = null,
      string nextPageUrl = null,
      int projectCount = 3)
   {
      List<SignificantChangeProjectResponse> projects = _fixture
         .Build<SignificantChangeProjectResponse>()
         .With(x => x.Status, "Pre decision")
         .CreateMany(projectCount)
         .Select(x =>
         {
            postSetup?.Invoke(x);
            return x;
         })
         .ToList();

      searchModel ??= new GetSignificantProjectsQuery(1, 10);

      ApiV2Wrapper<IEnumerable<SignificantChangeProjectResponse>> response = new()
      {
         Data = projects,
         Paging = new ApiV2PagingInfo
         {
            RecordCount = recordCount ?? projects.Count,
            Page = searchModel.Page,
            NextPageUrl = nextPageUrl
         }
      };

      _factory.AddPostWithJsonRequest(PathFor.GetAllSignificantChangeProjects, searchModel, response);
      return projects;
   }

   protected ProjectFilterParameters AddGetStatuses()
   {
      ProjectFilterParameters filterParameters = new() { Statuses = ["Accepted", "Accepted with Conditions", "Deferred", "Declined"], AssignedUsers = ["Bob"] };


      _factory.AddGetWithJsonResponse(PathFor.GetFilterParameters, filterParameters);

      return filterParameters;
   }

   protected SignificantChangeFilterParameters AddGetSignificantChangeFilterParameters()
   {
      SignificantChangeFilterParameters filterParameters = new()
      {
         Statuses = [new FilterValueDisplay { Value = "PreDecision", Display = "Pre decision" }],
         AssignedUsers = [new FilterValueDisplay { Value = "Bob", Display = "Bob" }],
         Tiers =
         [
            new FilterValueDisplay { Value = "1", Display = "Tier 1" },
            new FilterValueDisplay { Value = "2", Display = "Tier 2" }
         ],
         Routes = [new FilterValueDisplay { Value = "Change of age range", Display = "Change of age range" }],
         LocalAuthorities = [new FilterValueDisplay { Value = "Kent", Display = "Kent" }],
         Regions = [new FilterValueDisplay { Value = "London", Display = "London" }]
      };

      _factory.AddGetWithJsonResponse(PathFor.GetSignificantChangeFilterParameters, filterParameters);

      return filterParameters;
   }
   public string SetFinancialDeficit(decimal? revenueCarryForwardAtEndMarchCurrentYear = null)
    => (revenueCarryForwardAtEndMarchCurrentYear ?? _revenueCarryForwardAtEndMarchCurrentYear) < 0
        ? "Yes"
        : "No";

   public AcademyConversionProject AddGetProject(Action<AcademyConversionProject> postSetup = null, bool isReadOnly = false)
   {
      AcademyConversionProject project = _fixture
         .Build<AcademyConversionProject>()
         .With(x => x.AcademyTypeAndRoute, AcademyTypeAndRoutes.Voluntary)
         .With(x => x.ProjectStatus, "Pre advisory board")
         .With(x => x.IsReadOnly, isReadOnly)
         .With(x => x.HeadTeacherBoardDate, DateTime.Now.AddDays(-1))
         .With(x => x.AssignedUser, _fixture.Create<User>())
         .With(x=> x.RevenueCarryForwardAtEndMarchCurrentYear, _revenueCarryForwardAtEndMarchCurrentYear)
         .With(x => x.FinancialDeficit, SetFinancialDeficit())
         .Create();

      postSetup?.Invoke(project);

      _factory.AddGetWithJsonResponse(string.Format(PathFor.GetProjectById, project.Id), project);

      return project;
   }

   public KeyStagePerformanceResponse AddGetKeyStagePerformance(int urn, Action<KeyStagePerformanceResponse> postSetup = null)
   {
      KeyStagePerformanceResponse keyStagePerformance = _fixture.Create<KeyStagePerformanceResponse>();
      postSetup?.Invoke(keyStagePerformance);

      _factory.AddGetWithJsonResponse($"/educationPerformance/{urn}", keyStagePerformance);
      return keyStagePerformance;
   }

   public IEnumerable<ProjectNote> AddGetProjectNotes(int academyConversionProjectId, Action<IEnumerable<ProjectNote>> postSetup = null)
   {
      List<ProjectNote> projectNotes = _fixture.CreateMany<ProjectNote>().ToList();
      postSetup?.Invoke(projectNotes);

      _factory.AddGetWithJsonResponse($"/project-notes/{academyConversionProjectId}", projectNotes);

      return projectNotes;
   }

   public UpdateAcademyConversionProject AddPatchProject<TProperty>(AcademyConversionProject project,
      Expression<Func<UpdateAcademyConversionProject, TProperty>> propertyThatWillChange,
      TProperty expectedNewValue)
   {
      UpdateAcademyConversionProject request = _fixture
         .Build<UpdateAcademyConversionProject>()
         .OmitAutoProperties()
         .With(propertyThatWillChange, expectedNewValue)
         .Create();

      _factory.AddPatchWithJsonRequest(string.Format(PathFor.UpdateProject, project.Id), request, project);
      return request;
   }

   public void GetRoleCapabilities(List<string> roles)
   {
      RoleCapabilitiesModel response = new()
      {
         Capabilities =
         [
            RoleCapability.CreateConversionProject,
            RoleCapability.CreateTransferProject
         ]
      };
      _factory.AddPostWithJsonRequest(PathFor.GetRoleCapabilities, roles, response);
   }

   public UpdateAcademyConversionProject AddPatchConfiguredProject(AcademyConversionProject project, Action<UpdateAcademyConversionProject> configure = null)
   {
      UpdateAcademyConversionProject request = _fixture
         .Build<UpdateAcademyConversionProject>()
         .OmitAutoProperties()
         .Create();

      configure?.Invoke(request);

      _factory.AddPatchWithJsonRequest(string.Format(PathFor.UpdateProject, project.Id), request, project);
      return request;
   }

   protected void ExpectPatchProjectMatching(AcademyConversionProject project, Func<UpdateAcademyConversionProject, bool> matcher)
   {
      _factory.AddApiCallWithBodyDelegate(
         string.Format(PathFor.UpdateProject, project.Id),
         x => x?.BodyAsString != null && matcher(JsonConvert.DeserializeObject<UpdateAcademyConversionProject>(x.BodyAsString)),
         project,
         HttpMethod.Patch
      );
   }

   public ProjectNote AddPostProjectNote(int id, AddProjectNote request)
   {
      ProjectNote response = new() { Subject = request.Subject, Note = request.Note, Author = request.Author, Date = request.Date };
      _factory.AddPostWithJsonRequest(string.Format(PathFor.AddProjectNote, id), request, response);
      return response;
   }

   public SetPerformanceDataModel AddPutPerformanceData(AcademyConversionProject project)
   {
      SetPerformanceDataModel request = _fixture
         .Build<SetPerformanceDataModel>()
         .OmitAutoProperties()
         .With(x => x.Id, project.Id)
         .With(x => x.KeyStage2PerformanceAdditionalInformation, project.KeyStage2PerformanceAdditionalInformation)
         .With(x => x.KeyStage4PerformanceAdditionalInformation, project.KeyStage4PerformanceAdditionalInformation)
         .With(x => x.KeyStage5PerformanceAdditionalInformation, project.KeyStage5PerformanceAdditionalInformation)
         .With(x => x.EducationalAttendanceAdditionalInformation, project.EducationalAttendanceAdditionalInformation)
         .Create();

      _factory.AddPutWithJsonRequest(string.Format(PathFor.SetPerformanceData, project.Id), request, project);
      return request;
   }

   public SetAssignedUserModel AddSetAssignUser(AcademyConversionProject project, string fullName)
   {
      IEnumerable<User> deliveryOfficers = _factory.UserRepository.GetAllUsers().Result;
      User assignedUser = deliveryOfficers.SingleOrDefault(u => u.FullName == fullName);
      SetAssignedUserModel request;

      if (assignedUser == null)
      {
         request = _fixture
            .Build<SetAssignedUserModel>()
            .OmitAutoProperties()
            .With(x => x.Id, project.Id)
            .With(x => x.UserId, Guid.Empty)
            .With(x => x.FullName, string.Empty)
            .With(x => x.EmailAddress, string.Empty)
            .Create();
      }
      else
      {
         request = _fixture
            .Build<SetAssignedUserModel>()
            .OmitAutoProperties()
            .With(x => x.Id, project.Id)
            .With(x => x.UserId, Guid.Parse(assignedUser.Id))
            .With(x => x.FullName, fullName)
            .With(x => x.EmailAddress, assignedUser.EmailAddress)
            .Create();
      }

      _factory.AddPutWithJsonRequest(string.Format(PathFor.SetAssignedUser, project.Id), request, project);
      return request;
   }


   public UpdateAcademyConversionProject AddPatchProjectMany(AcademyConversionProject project,
      Func<IPostprocessComposer<UpdateAcademyConversionProject>, IPostprocessComposer<UpdateAcademyConversionProject>>
         postProcess)
   {
      IPostprocessComposer<UpdateAcademyConversionProject> composer = _fixture
         .Build<UpdateAcademyConversionProject>()
         .OmitAutoProperties();

      UpdateAcademyConversionProject request = postProcess(composer)
         .Create();

      _factory.AddPatchWithJsonRequest(string.Format(PathFor.UpdateProject, project.Id), request, project);
      return request;
   }

   public void AddPatchError(int id)
   {
      _factory.AddErrorResponse(string.Format(PathFor.UpdateProject, id), "patch");
   }

   public void AddProjectNotePostError(int id)
   {
      _factory.AddErrorResponse($"/project-notes/{id}", "post");
   }

   public EstablishmentDto AddGetEstablishmentDto(string urn, bool empty = false)
   {
      EstablishmentDto EstablishmentDto;
      if (empty)
      {
         EstablishmentDto = _fixture.Build<EstablishmentDto>().OmitAutoProperties().Create();
      }
      else
      {
         _fixture.Customizations.Add(new OfstedRatingSpecimenBuilder());
         EstablishmentDto = _fixture.Build<EstablishmentDto>().Create();
         EstablishmentDto.Census.NumberOfPupils = _fixture.Create<int>().ToString();
         EstablishmentDto.SchoolCapacity = _fixture.Create<int>().ToString();
      }

      _factory.AddGetWithJsonResponse($"/v4/establishment/urn/{urn}", EstablishmentDto);
      return EstablishmentDto;
   }

   public AcademisationApplication AddGetApplication(Action<AcademisationApplication> postSetup = null)
   {
      // create just 1 applying school as that's all we accept so far
      _fixture.Customize<AcademisationApplication>(a => a.With(s => s.Schools, () => new List<School> { _fixture.Create<School>() }));
      AcademisationApplication application = _fixture.Create<AcademisationApplication>();
      postSetup?.Invoke(application);

      _factory.AddGetWithJsonResponse(string.Format(_pathFor.GetApplicationByReference, application.ApplicationReference), application);
      return application;
   }

   public void ResetServer()
   {
      _factory.Reset();
   }

   /// <summary>
   /// Stubs academisation and TRAMS APIs required to load a transfer project by URN (e.g. approved-info page).
   /// </summary>
   /// <returns>The internal transfer project id used in Complete handover links.</returns>
   protected int AddGetTransferProject(string urn, int? projectId = null, string incomingTrustName = "Incoming trust")
   {
      const string outgoingTrustUkprn = "10000001";
      const string outgoingAcademyUkprn = "10000002";
      int id = projectId ?? _fixture.Create<int>();

      var apiProject = new AcademisationProject
      {
         Id = id,
         ProjectUrn = urn,
         OutgoingTrustUkprn = outgoingTrustUkprn,
         Features = new AcademyTransferProjectFeatures
         {
            SpecificReasonsForTransfer = [],
            TypeOfTransfer = "MatToMat",
            WhoInitiatedTheTransfer = "Dfe"
         },
         GeneralInformation = new AcademyTransferProjectAcademyAndTrustInformation
         {
            Recommendation = "Approve"
         },
         Benefits = new AcademyTransferProjectBenefits
         {
            IntendedTransferBenefits = new IntendedTransferBenefits { SelectedBenefits = [] },
            OtherFactorsToConsider = new OtherFactorsToConsider
            {
               HighProfile = new OtherFactor(),
               ComplexLandAndBuilding = new OtherFactor(),
               FinanceAndDebt = new OtherFactor(),
               OtherRisks = new OtherFactor()
            }
         },
         TransferringAcademies =
         [
            new TransferringAcademy
            {
               IncomingTrustName = incomingTrustName,
               IncomingTrustUkprn = string.Empty,
               OutgoingAcademyUkprn = outgoingAcademyUkprn
            }
         ]
      };

      _factory.AddGetWithJsonResponse($"/transfer-project/{urn}", apiProject);

      TrustDto trust = new()
      {
         Ukprn = outgoingTrustUkprn,
         Name = "Outgoing trust",
         Address = new AddressDto { Street = "Street", Town = "Town", County = "County", Postcode = "POST CODE" }
      };
      _factory.AddGetWithJsonResponse($"/v4/trust/{outgoingTrustUkprn}", trust);

      _fixture.Customizations.Add(new OfstedRatingSpecimenBuilder());
      EstablishmentDto establishment = _fixture.Build<EstablishmentDto>()
         .With(e => e.Ukprn, outgoingAcademyUkprn)
         .With(e => e.Urn, urn)
         .Create();
      establishment.Census.NumberOfPupils = "100";
      _factory.AddGetWithJsonResponse($"/v4/establishment/{outgoingAcademyUkprn}", establishment);

      _factory.AddGetWithJsonResponse(
         $"/transfer-project/advisory-board-decision/{id}",
         new AdvisoryBoardDecision { Decision = AdvisoryBoardDecisions.Approved, TransferProjectId = id });

      return id;
   }
}