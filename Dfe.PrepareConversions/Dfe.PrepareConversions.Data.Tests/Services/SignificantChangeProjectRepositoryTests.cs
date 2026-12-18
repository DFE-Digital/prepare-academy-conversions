using AutoFixture.Xunit2;
using Dfe.PrepareConversions.Data.Exceptions;
using Dfe.PrepareConversions.Data.Features;
using Dfe.PrepareConversions.Data.Models.SignificantChange;
using Dfe.PrepareConversions.Data.Services;
using Dfe.PrepareConversions.Data.Services.Interfaces;
using Dfe.PrepareConversions.Data.Tests.AutoFixture;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Dfe.PrepareConversions.Data.Tests.Services;

public class SignificantChangeProjectRepositoryTests
{
   [Theory]
   [AutoMoqData]
   public async Task SetSatelliteSiteArrangement_PutsToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      HttpClient client = new();
      SetSignificantChangeSatelliteSiteArrangementCommand command = new(YesNoNotApplicableAnswer.No, "Mitigation", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(client);
      httpClientService.Setup(x => x.Put<SetSignificantChangeSatelliteSiteArrangementCommand, object>(
            client, "/significant-change/82/SatelliteSiteArrangement", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetSatelliteSiteArrangement(82, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeSatelliteSiteArrangementCommand, object>(
         client, "/significant-change/82/SatelliteSiteArrangement", command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetSatelliteSiteArrangement_WhenApiFails_Throws(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      httpClientService.Setup(x => x.Put<SetSignificantChangeSatelliteSiteArrangementCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/82/SatelliteSiteArrangement",
            It.IsAny<SetSignificantChangeSatelliteSiteArrangementCommand>()))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetSatelliteSiteArrangement(82,
         new SetSignificantChangeSatelliteSiteArrangementCommand(YesNoNotApplicableAnswer.Yes, null, null)));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetClearance_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      string expectedPath = string.Format(PathFor.SetSignificantChangeClearance, id);
      HttpClient httpClient = new();
      SetSignificantChangeClearanceCommand command = new("Regions Group clearer", "Trust Regulation clearer");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeClearanceCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetClearance(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeClearanceCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetClearance_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeClearanceCommand, object>(
            It.IsAny<HttpClient>(), It.IsAny<string>(), It.IsAny<SetSignificantChangeClearanceCommand>()))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetClearance(82,
         new SetSignificantChangeClearanceCommand("Regions Group clearer", "Trust Regulation clearer")));
   }

   [Theory]
   [AutoMoqData]
   public async Task CreateProject_ShouldPostToApiAndReturnResponse(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      CreateSignificantProjectCommand command = new(123456, 2, "Route", "10000001", "ID_APP_123", "APP_REF_123");
      HttpClient httpClient = new();
      SignificantChangeProjectResponse expectedBody = new()
      {
         Id = 1,
         Urn = command.Urn,
         Tier = command.Tier,
         SchoolName = "Example School",
         TrustName = "Example Trust",
         TrustUkprn = command.TrustUkprn,
         TypeOfSignificantChange = "Fast track",
         Status = "Pre decision",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         LocalAuthorityName = "Test local authority"
      };

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Post<CreateSignificantProjectCommand, SignificantChangeProjectResponse>(
            httpClient,
            PathFor.CreateSignificantChangeProject,
            command))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.Created, expectedBody));

      ApiResponse<SignificantChangeProjectResponse> response = await sut.CreateProject(command);

      response.StatusCode.Should().Be(HttpStatusCode.Created);
      response.Body.Should().BeSameAs(expectedBody);

      httpClientFactory.Verify(x => x.CreateAcademisationClient(), Times.Once);
      httpClientService.Verify(x => x.Post<CreateSignificantProjectCommand, SignificantChangeProjectResponse>(
         httpClient,
         PathFor.CreateSignificantChangeProject,
         command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task CreateProject_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      CreateSignificantProjectCommand command = new(123456, 2, "Route", "10000001", "ID_APP_123", "APP_REF_123");

      httpClientService
         .Setup(x => x.Post<CreateSignificantProjectCommand, SignificantChangeProjectResponse>(
            It.IsAny<HttpClient>(),
            PathFor.CreateSignificantChangeProject,
            command))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.CreateProject(command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task GetAllProjects_WhenApiCallSucceeds_ShouldReturnApiResponseBody(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int page = 3;
      const int count = 15;
      GetSignificantProjectsQuery expectedQuery = new(page, count);

      ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>> expectedBody = new()
      {
         Data =
         [
            new SignificantChangeProjectSearchResponse
            {
               Id = 99,
               Urn = 123456,
               Tier = 2,
               SchoolName = "Example School",
               TrustName = "Example Trust",
               TrustUkprn = "10000001",
               TypeOfSignificantChange = "Fast track",
               Status = "Pre decision",
               ApplicationId = "ID_APP_123",
               ApplicationReference = "APP_REF_123",
               LocalAuthorityName = "Test local authority"
            }
         ],
         Paging = new ApiV2PagingInfo { Page = page, RecordCount = 1, NextPageUrl = "https://example.org/next" }
      };

      httpClientService
         .Setup(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            It.IsAny<HttpClient>(),
            PathFor.GetAllSignificantChangeProjects,
            expectedQuery))
         .ReturnsAsync(new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(HttpStatusCode.OK, expectedBody));

      ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>> response = await sut.GetAllProjects(page, count);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      response.Body.Should().BeSameAs(expectedBody);

      httpClientService.Verify(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
         It.IsAny<HttpClient>(),
         PathFor.GetAllSignificantChangeProjects,
         expectedQuery), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task GetAllProjects_WhenApiCallFails_ShouldReturnEmptyDataAndDefaultPaging(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int page = 4;
      const int count = 20;
      GetSignificantProjectsQuery expectedQuery = new(page, count);

      httpClientService
         .Setup(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            It.IsAny<HttpClient>(),
            PathFor.GetAllSignificantChangeProjects,
            expectedQuery))
         .ReturnsAsync(new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(HttpStatusCode.BadRequest, null));

      ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>> response = await sut.GetAllProjects(page, count);

      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
      response.Body.Should().NotBeNull();
      response.Body.Data.Should().NotBeNull();
      response.Body.Data.Should().BeEmpty();
      response.Body.Paging.Should().NotBeNull();
      response.Body.Paging.Page.Should().Be(page);
      response.Body.Paging.RecordCount.Should().Be(0);
      response.Body.Paging.NextPageUrl.Should().BeNull();
   }

   [Theory]
   [AutoMoqData]
   public async Task GetProjectById_ShouldBuildPathWithIdAndReturnApiResponse(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 42;
      HttpClient httpClient = new();
      string expectedPath = string.Format(PathFor.GetSignificantChangeProjectById, id);

      SignificantChangeProjectResponse expectedBody = new()
      {
         Id = id,
         Urn = 123456,
         Tier = 2,
         SchoolName = "Example School",
         TrustName = "Example Trust",
         TrustUkprn = "10000001",
         TypeOfSignificantChange = "Fast track",
         ApplicationId = "ID_APP_123",
         ApplicationReference = "APP_REF_123",
         Status = "Pre decision",
         LocalAuthorityName = "Test local authority"
      };

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Get<SignificantChangeProjectResponse>(httpClient, expectedPath))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.OK, expectedBody));

      ApiResponse<SignificantChangeProjectResponse> response = await sut.GetProjectById(id);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      response.Body.Should().BeSameAs(expectedBody);

      httpClientService.Verify(x => x.Get<SignificantChangeProjectResponse>(httpClient, expectedPath), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task GetProjectById_WhenApiCallFails_ShouldReturnStatusCodeAndNullBody(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 42;
      string expectedPath = string.Format(PathFor.GetSignificantChangeProjectById, id);

      httpClientService
         .Setup(x => x.Get<SignificantChangeProjectResponse>(It.IsAny<HttpClient>(), expectedPath))
         .ReturnsAsync(new ApiResponse<SignificantChangeProjectResponse>(HttpStatusCode.NotFound, null));

      ApiResponse<SignificantChangeProjectResponse> response = await sut.GetProjectById(id);

      response.StatusCode.Should().Be(HttpStatusCode.NotFound);
      response.Body.Should().BeNull();
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAssignedUser_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 42;
      string expectedPath = string.Format(PathFor.SetSignificantChangeAssignedUser, id);
      HttpClient httpClient = new();
      SetAssignedUserSignificantChangeCommand command = new(Guid.NewGuid(), "Delivery Officer", "delivery.officer@test.local");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetAssignedUserSignificantChangeCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetAssignedUser(id, command);

      httpClientService.Verify(
         x => x.Put<SetAssignedUserSignificantChangeCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAssignedUser_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 42;
      string expectedPath = string.Format(PathFor.SetSignificantChangeAssignedUser, id);
      SetAssignedUserSignificantChangeCommand command = new(Guid.NewGuid(), "Delivery Officer", "delivery.officer@test.local");

      httpClientService
         .Setup(x => x.Put<SetAssignedUserSignificantChangeCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetAssignedUser(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task RecordDecision_ShouldPostDecisionToApi(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      SignificantChangeDecision decision = new()
      {
         SignificantChangeProjectId = 123,
         Decision = SignificantChangeDecisions.Approved,
         ApprovedConditionsSet = false,
         DecisionDate = new DateTime(2026, 3, 27, 0, 0, 0, DateTimeKind.Utc),
         DecisionMakerName = "Jane Smith"
      };

      HttpClient httpClient = new();

      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);

      httpClientService
         .Setup(x => x.Post<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient, PathFor.RecordSignificantChangeDecision, decision))
         .ReturnsAsync(new ApiResponse<SignificantChangeDecision>(HttpStatusCode.Created, decision));

      await sut.RecordDecision(decision);

      httpClientService.Verify(
         x => x.Post<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient, PathFor.RecordSignificantChangeDecision, decision),
            Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task UpdateDecision_ShouldPutDecisionToApi(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      SignificantChangeDecision decision = new()
      {
         SignificantChangeProjectId = 123,
         Decision = SignificantChangeDecisions.Declined
      };

      HttpClient httpClient = new();

      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient, PathFor.RecordSignificantChangeDecision, decision))
         .ReturnsAsync(new ApiResponse<SignificantChangeDecision>(HttpStatusCode.OK, decision));

      await sut.UpdateDecision(decision);

      httpClientService.Verify(
         x => x.Put<SignificantChangeDecision, SignificantChangeDecision>(
            httpClient, PathFor.RecordSignificantChangeDecision, decision),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task GetDecision_ShouldGetDecisionByProjectId(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int projectId = 123;
      SignificantChangeDecision expectedDecision = new() { SignificantChangeProjectId = projectId };
      HttpClient httpClient = new();
      string expectedPath = string.Format(PathFor.GetSignificantChangeDecision, projectId);

      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Get<SignificantChangeDecision>(httpClient, expectedPath))
         .ReturnsAsync(new ApiResponse<SignificantChangeDecision>(HttpStatusCode.OK, expectedDecision));

      ApiResponse<SignificantChangeDecision> response = await sut.GetDecision(projectId);

      response.Body.Should().BeSameAs(expectedDecision);
      response.StatusCode.Should().Be(HttpStatusCode.OK);
      httpClientService.Verify(x => x.Get<SignificantChangeDecision>(httpClient, expectedPath), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task RecordDecision_ShouldThrow_WhenApiCallFails(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      SignificantChangeDecision decision = new() { SignificantChangeProjectId = 123 };
      HttpClient httpClient = new();

      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);

      httpClientService
         .Setup(x => x.Post<SignificantChangeDecision, SignificantChangeDecision>(
            It.IsAny<HttpClient>(), It.IsAny<string>(), It.IsAny<SignificantChangeDecision>()))
         .ReturnsAsync(new ApiResponse<SignificantChangeDecision>(HttpStatusCode.BadRequest, null));

      await sut.Invoking(s => s.RecordDecision(decision))
         .Should().ThrowAsync<ApiResponseException>();
   }

   [Theory]
   [AutoMoqData]
   public async Task SetEqualitiesImpactAssessment_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangeEqualitiesImpactAssessment, id);
      HttpClient httpClient = new();
      SetSignificantChangeEqualitiesImpactAssessmentCommand command = new(true, null, EqualitiesImpact.Likely, "Affected group and mitigation", null, "sharepoint.edu.gov.uk/evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeEqualitiesImpactAssessmentCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetEqualitiesImpactAssessment(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeEqualitiesImpactAssessmentCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetEqualitiesImpactAssessment_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangeEqualitiesImpactAssessment, id);
      SetSignificantChangeEqualitiesImpactAssessmentCommand command = new(true, null, EqualitiesImpact.Unlikely, null, null, "sharepoint.edu.gov.uk/evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeEqualitiesImpactAssessmentCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetEqualitiesImpactAssessment(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetReligiousBodyConsultation_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 78;
      string expectedPath = string.Format(PathFor.SetSignificantChangeReligiousBodyConsultation, id);
      HttpClient httpClient = new();
      SetSignificantChangeReligiousBodyConsultationCommand command = new(
         YesNoNotApplicableAnswer.No,
         "Further evidence is being gathered",
         YesNoNotApplicableAnswer.Yes,
         null,
         YesNoNotApplicableAnswer.NotApplicable,
         null,
         "https://example.test/evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeReligiousBodyConsultationCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetReligiousBodyConsultation(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeReligiousBodyConsultationCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetReligiousBodyConsultation_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 78;
      string expectedPath = string.Format(PathFor.SetSignificantChangeReligiousBodyConsultation, id);
      SetSignificantChangeReligiousBodyConsultationCommand command = new(
         YesNoNotApplicableAnswer.No,
         "Reason",
         YesNoNotApplicableAnswer.Yes,
         null,
         YesNoNotApplicableAnswer.NotApplicable,
         null,
         string.Empty);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeReligiousBodyConsultationCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetReligiousBodyConsultation(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

      [Theory]
   [AutoMoqData]
   public async Task SetOtherStakeholderEngagement_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 88;
      string expectedPath = string.Format(PathFor.SetSignificantChangeOtherStakeholderEngagement, id);
      HttpClient httpClient = new();
      SetSignificantChangeOtherStakeholderEngagementCommand command = new(
         false,
         "Consultation details",
         true,
         "Objection details",
         YesNoNotApplicableAnswer.No,
         "Notification details",
         "https://example.test/evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeOtherStakeholderEngagementCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetOtherStakeholderEngagement(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeOtherStakeholderEngagementCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetOtherStakeholderEngagement_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 88;
      string expectedPath = string.Format(PathFor.SetSignificantChangeOtherStakeholderEngagement, id);
      SetSignificantChangeOtherStakeholderEngagementCommand command = new(
         false,
         "Consultation details",
         true,
         "Objection details",
         YesNoNotApplicableAnswer.No,
         "Notification details",
         "https://example.test/evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeOtherStakeholderEngagementCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetOtherStakeholderEngagement(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLocalAuthorityObjections_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeLocalAuthorityObjections, id);
      HttpClient httpClient = new();
      SetSignificantChangeLocalAuthorityObjectionsCommand command = new(true, "Objection details", "https://example.org/evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLocalAuthorityObjectionsCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetLocalAuthorityObjections(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeLocalAuthorityObjectionsCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLocalAuthorityObjections_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeLocalAuthorityObjections, id);
      SetSignificantChangeLocalAuthorityObjectionsCommand command = new(false, null, null);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLocalAuthorityObjectionsCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetLocalAuthorityObjections(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task GetAllProjects_WithNoFilters_ShouldSendNullForEveryFilterMember(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      GetSignificantProjectsQuery capturedQuery = null;

      httpClientService
         .Setup(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            It.IsAny<HttpClient>(),
            PathFor.GetAllSignificantChangeProjects,
            It.IsAny<GetSignificantProjectsQuery>()))
         .Callback<HttpClient, string, GetSignificantProjectsQuery>((_, _, query) => capturedQuery = query)
         .ReturnsAsync(new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(HttpStatusCode.OK, null));

      await sut.GetAllProjects(1, 10);

      capturedQuery.Should().NotBeNull();
      capturedQuery.Keyword.Should().BeNull();
      capturedQuery.Status.Should().BeNull();
      capturedQuery.Assignee.Should().BeNull();
      capturedQuery.Tier.Should().BeNull();
      capturedQuery.Route.Should().BeNull();
      capturedQuery.LocalAuthority.Should().BeNull();
      capturedQuery.Region.Should().BeNull();
   }

   [Theory]
   [AutoMoqData]
   public async Task GetAllProjects_WithEmptyFilters_ShouldNormaliseThemToNull(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      GetSignificantProjectsQuery capturedQuery = null;

      httpClientService
         .Setup(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            It.IsAny<HttpClient>(),
            PathFor.GetAllSignificantChangeProjects,
            It.IsAny<GetSignificantProjectsQuery>()))
         .Callback<HttpClient, string, GetSignificantProjectsQuery>((_, _, query) => capturedQuery = query)
         .ReturnsAsync(new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(HttpStatusCode.OK, null));

      // Empty arrays and a whitespace-only keyword must not become empty lists — record equality on
      // List<T> is reference equality, so an empty list breaks request-body matching downstream.
      await sut.GetAllProjects(
         1,
         10,
         new ISignificantChangeProjectRepository.SignificantChangeFilterOptions(
         "   ",
         [],
         [],
         [],
         [],
         [],
         []));

      capturedQuery.Keyword.Should().BeNull();
      capturedQuery.Status.Should().BeNull();
      capturedQuery.Assignee.Should().BeNull();
      capturedQuery.Tier.Should().BeNull();
      capturedQuery.Route.Should().BeNull();
      capturedQuery.LocalAuthority.Should().BeNull();
      capturedQuery.Region.Should().BeNull();
   }

   [Theory]
   [AutoMoqData]
   public async Task GetAllProjects_WithFilters_ShouldSendTrimmedKeywordAndPopulatedLists(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      GetSignificantProjectsQuery capturedQuery = null;

      httpClientService
         .Setup(x => x.Post<GetSignificantProjectsQuery, ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(
            It.IsAny<HttpClient>(),
            PathFor.GetAllSignificantChangeProjects,
            It.IsAny<GetSignificantProjectsQuery>()))
         .Callback<HttpClient, string, GetSignificantProjectsQuery>((_, _, query) => capturedQuery = query)
         .ReturnsAsync(new ApiResponse<ApiV2Wrapper<IEnumerable<SignificantChangeProjectSearchResponse>>>(HttpStatusCode.OK, null));

      await sut.GetAllProjects(
         2,
         20,
         new ISignificantChangeProjectRepository.SignificantChangeFilterOptions(
            "  Example School  ",
            ["PreDecision"],
            ["Assigned User", "Not assigned"],
            [1, 3],
            ["Change of age range"],
            ["Kent", "Bristol"],
            ["London", "North West"]));

      capturedQuery.Page.Should().Be(2);
      capturedQuery.Count.Should().Be(20);
      capturedQuery.Keyword.Should().Be("Example School");
      capturedQuery.Status.Should().BeEquivalentTo("PreDecision");
      capturedQuery.Assignee.Should().BeEquivalentTo("Assigned User", "Not assigned");
      capturedQuery.Tier.Should().BeEquivalentTo([(byte)1, (byte)3]);
      capturedQuery.Route.Should().BeEquivalentTo("Change of age range");
      capturedQuery.LocalAuthority.Should().BeEquivalentTo("Kent", "Bristol");
      capturedQuery.Region.Should().BeEquivalentTo("London", "North West");
   }

   [Theory]
   [AutoMoqData]
   public async Task GetFilterParameters_WhenApiCallSucceeds_ShouldReturnApiResponseBody(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      HttpClient httpClient = new();
      SignificantChangeFilterParameters expectedBody = new()
      {
         Statuses = [new FilterValueDisplay { Value = "PreDecision", Display = "Pre decision" }],
         Tiers = [new FilterValueDisplay { Value = "1", Display = "Tier 1" }],
         AssignedUsers = [new FilterValueDisplay { Value = "Bob", Display = "Bob" }],
         Routes = [new FilterValueDisplay { Value = "Other", Display = "Other" }],
         LocalAuthorities = [new FilterValueDisplay { Value = "Kent", Display = "Kent" }],
         Regions = [new FilterValueDisplay { Value = "London", Display = "London" }]
      };

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Get<SignificantChangeFilterParameters>(httpClient, PathFor.GetSignificantChangeFilterParameters))
         .ReturnsAsync(new ApiResponse<SignificantChangeFilterParameters>(HttpStatusCode.OK, expectedBody));

      ApiResponse<SignificantChangeFilterParameters> response = await sut.GetFilterParameters();

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      response.Body.Should().BeSameAs(expectedBody);
   }

   [Theory]
   [AutoMoqData]
   public async Task GetFilterParameters_WhenApiCallFails_ShouldReturnEmptyBodyNotNull(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      httpClientService
         .Setup(x => x.Get<SignificantChangeFilterParameters>(
            It.IsAny<HttpClient>(),
            PathFor.GetSignificantChangeFilterParameters))
         .ReturnsAsync(new ApiResponse<SignificantChangeFilterParameters>(HttpStatusCode.NotFound, null));

      ApiResponse<SignificantChangeFilterParameters> response = await sut.GetFilterParameters();

      // Fail soft: a missing endpoint must give an empty panel, never a null-reference on the page.
      response.StatusCode.Should().Be(HttpStatusCode.NotFound);
      response.Body.Should().NotBeNull();
      response.Body.Statuses.Should().BeEmpty();
      response.Body.Tiers.Should().BeEmpty();
      response.Body.AssignedUsers.Should().BeEmpty();
      response.Body.Routes.Should().BeEmpty();
      response.Body.LocalAuthorities.Should().BeEmpty();
      response.Body.Regions.Should().BeEmpty();
   }

   [Theory]
   [AutoMoqData]
   public async Task SetProjectDates_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangeProjectDates, id);
      HttpClient httpClient = new();
      SetSignificantChangeProjectDatesCommand command = new(DateTime.UtcNow, null);

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeProjectDatesCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetProjectDates(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeProjectDatesCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetProjectDates_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangeProjectDates, id);
      SetSignificantChangeProjectDatesCommand command = new(DateTime.UtcNow, DateTime.UtcNow);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeProjectDatesCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetProjectDates(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetPlanningPermission_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangePlanningPermission, id);
      HttpClient httpClient = new();
      SetSignificantChangePlanningPermissionCommand command = new(PlanningPermissionAnswer.No, "Pending decision", "Planning reference 12345");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangePlanningPermissionCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetPlanningPermission(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangePlanningPermissionCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetPlanningPermission_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 77;
      string expectedPath = string.Format(PathFor.SetSignificantChangePlanningPermission, id);
      SetSignificantChangePlanningPermissionCommand command = new(PlanningPermissionAnswer.Yes, null, "Planning reference 12345");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangePlanningPermissionCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetPlanningPermission(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetOfstedInspection_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeOfstedInspection, id);
      HttpClient httpClient = new();
      SetSignificantChangeOfstedInspectionCommand command =
         new(new DateTime(2025, 9, 19), false, "Improvement needed", null);

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeOfstedInspectionCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetOfstedInspection(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeOfstedInspectionCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetOfstedInspection_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeOfstedInspection, id);
      SetSignificantChangeOfstedInspectionCommand command =
         new(new DateTime(2025, 9, 19), true, null, null);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeOfstedInspectionCommand, object>(
            It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(
         () => sut.SetOfstedInspection(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetConsultationDuration_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 78;
      string expectedPath = string.Format(PathFor.SetSignificantChangeConsultationDuration, id);
      HttpClient httpClient = new();
      SetSignificantChangeConsultationDurationCommand command = new(ConsultationDurationAnswer.No, "Consultation ran for two weeks only", "https://educationgovuk.sharepoint.com/sites/consultation/evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeConsultationDurationCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetConsultationDuration(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeConsultationDurationCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetConsultationDuration_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 78;
      string expectedPath = string.Format(PathFor.SetSignificantChangeConsultationDuration, id);
      SetSignificantChangeConsultationDurationCommand command = new(ConsultationDurationAnswer.No, "Reason", null);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeConsultationDurationCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetConsultationDuration(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLandTransaction_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 67;
      string expectedPath = string.Format(PathFor.SetSignificantChangeLandTransaction, id);
      HttpClient httpClient = new();
      SetSignificantChangeLandTransactionCommand command = new(
         null,
         "Application additional information",
         null,
         "Consent additional information",
         "Supporting evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLandTransactionCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetLandTransaction(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeLandTransactionCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLandTransaction_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 67;
      string expectedPath = string.Format(PathFor.SetSignificantChangeLandTransaction, id);
      SetSignificantChangeLandTransactionCommand command = new(
         null,
         "Application additional information",
         null,
         "Consent additional information",
         "Supporting evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLandTransactionCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(
         () => sut.SetLandTransaction(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetFunding_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeFunding, id);
      HttpClient httpClient = new();
      SetSignificantChangeFundingCommand command = new(FundingAnswer.No, "Additional information", "Supporting evidence");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeFundingCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetFunding(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeFundingCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetFunding_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 79;
      string expectedPath = string.Format(PathFor.SetSignificantChangeFunding, id);
      SetSignificantChangeFundingCommand command = new(FundingAnswer.No, "Additional information", "Supporting evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeFundingCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetFunding(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetHQTFConsideration_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 80;
      string expectedPath = string.Format(PathFor.SetSignificantChangeHqtfConsideration, id);
      HttpClient httpClient = new();
      SetSignificantChangeHqtfConsiderationCommand command = new(HqtfConsiderationAnswer.Yes, "Workforce risk", "Board minutes");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeHqtfConsiderationCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetHQTFConsideration(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeHqtfConsiderationCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetHQTFConsideration_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 80;
      string expectedPath = string.Format(PathFor.SetSignificantChangeHqtfConsideration, id);
      SetSignificantChangeHqtfConsiderationCommand command = new(HqtfConsiderationAnswer.No, null, "Evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeHqtfConsiderationCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetHQTFConsideration(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAdmissionsVariation_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 81;
      string expectedPath = string.Format(PathFor.SetSignificantChangeAdmissionsVariation, id);
      HttpClient httpClient = new();
      SetSignificantChangeAdmissionsVariationCommand command = new(true, "Admissions policy", true, false, true, null, null, null);

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeAdmissionsVariationCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetAdmissionsVariation(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeAdmissionsVariationCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAdmissionsVariation_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 81;
      string expectedPath = string.Format(PathFor.SetSignificantChangeAdmissionsVariation, id);
      SetSignificantChangeAdmissionsVariationCommand command = new(true, "Admissions policy", true, false, true, null, null, null);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeAdmissionsVariationCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(
         () => sut.SetAdmissionsVariation(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAdmissionsVariationRecommendation_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 80;
      string expectedPath = string.Format(PathFor.AdmissionsVariationRecommendation, id);
      HttpClient httpClient = new();
      SetAdmissionsVariationRecommendationCommand command = new(AdmissionsVariationRecommendationAnswer.Approve);

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetAdmissionsVariationRecommendationCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetAdmissionsVariationRecommendation(id, command);

      httpClientService.Verify(
         x => x.Put<SetAdmissionsVariationRecommendationCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAdmissionsVariationRecommendation_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 80;
      string expectedPath = string.Format(PathFor.AdmissionsVariationRecommendation, id);
      SetAdmissionsVariationRecommendationCommand command = new(AdmissionsVariationRecommendationAnswer.Approve);

      httpClientService
         .Setup(x => x.Put<SetAdmissionsVariationRecommendationCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetAdmissionsVariationRecommendation(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetFhaRisksOrIssuesRaised_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 81;
      string expectedPath = string.Format(PathFor.SetSignificantChangeFhaRisksOrIssuesRaised, id);
      HttpClient httpClient = new();
      SetSignificantChangeFhaRisksOrIssuesRaisedCommand command = new(true, "Cashflow risk", "FHA report");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeFhaRisksOrIssuesRaisedCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetFhaRisksOrIssuesRaised(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeFhaRisksOrIssuesRaisedCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetFhaRisksOrIssuesRaised_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 81;
      string expectedPath = string.Format(PathFor.SetSignificantChangeFhaRisksOrIssuesRaised, id);
      SetSignificantChangeFhaRisksOrIssuesRaisedCommand command = new(false, null, "Evidence");

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeFhaRisksOrIssuesRaisedCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetFhaRisksOrIssuesRaised(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }

   [Theory]
   [AutoMoqData]
   public async Task SetSpecialistBaseConsiderations_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      const string expectedPath = "/significant-change/82/SpecialistBaseConsiderations";
      HttpClient httpClient = new();
      SetSignificantChangeSpecialistBaseConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.No, "Requirements gap", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeSpecialistBaseConsiderationsCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetSpecialistBaseConsiderations(id, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeSpecialistBaseConsiderationsCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetSpecialistBaseConsiderations_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeSpecialistBaseConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.Yes, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeSpecialistBaseConsiderationsCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/82/SpecialistBaseConsiderations", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetSpecialistBaseConsiderations(82, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetMainstreamSchoolSatelliteConsiderations_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      const string expectedPath = "/significant-change/82/MainstreamSchoolSatelliteConsiderations";
      HttpClient httpClient = new();
      SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.No, "Requirements gap", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetMainstreamSchoolSatelliteConsiderations(id, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetMainstreamSchoolSatelliteConsiderations_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.Yes, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/82/MainstreamSchoolSatelliteConsiderations", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetMainstreamSchoolSatelliteConsiderations(82, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetTrustExperienceAndGovernance_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      const string expectedPath = "/significant-change/82/TrustExperienceAndGovernance";
      HttpClient httpClient = new();
      SetSignificantChangeTrustExperienceAndGovernanceCommand command = new(
         YesNoNotApplicableAnswer.No, "Governance gap", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeTrustExperienceAndGovernanceCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetTrustExperienceAndGovernance(id, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeTrustExperienceAndGovernanceCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetTrustExperienceAndGovernance_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeTrustExperienceAndGovernanceCommand command = new(
         YesNoNotApplicableAnswer.Yes, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeTrustExperienceAndGovernanceCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/82/TrustExperienceAndGovernance", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetTrustExperienceAndGovernance(82, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetImpactOnSenProvision_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 83;
      const string expectedPath = "/significant-change/83/ImpactOnSenProvision";
      HttpClient httpClient = new();
      SetSignificantChangeImpactOnSenProvisionCommand command = new(
         YesNoNotApplicableAnswer.No, "Provision reduced", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeImpactOnSenProvisionCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetImpactOnSenProvision(id, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeImpactOnSenProvisionCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetImpactOnSenProvision_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeImpactOnSenProvisionCommand command = new(
         YesNoNotApplicableAnswer.Yes, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeImpactOnSenProvisionCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/83/ImpactOnSenProvision", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetImpactOnSenProvision(83, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLocalSenPlans_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const string expectedPath = "/significant-change/83/LocalSenPlans";
      HttpClient httpClient = new();
      SetSignificantChangeLocalSenPlansCommand command = new(YesNoNotApplicableAnswer.Yes, "Conflicts with plan", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLocalSenPlansCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetLocalSenPlans(83, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeLocalSenPlansCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetLocalSenPlans_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeLocalSenPlansCommand command = new(YesNoNotApplicableAnswer.No, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeLocalSenPlansCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/83/LocalSenPlans", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetLocalSenPlans(83, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAcademyPerformanceConcerns_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const string expectedPath = "/significant-change/84/AcademyPerformanceConcerns";
      HttpClient httpClient = new();
      SetSignificantChangeAcademyPerformanceConcernsCommand command = new(YesNoNotApplicableAnswer.Yes, "Performance concerns", "Evidence");
      httpClientFactory.Setup(x => x.CreateAcademisationClient()).Returns(httpClient);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeAcademyPerformanceConcernsCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetAcademyPerformanceConcerns(84, command);

      httpClientService.Verify(x => x.Put<SetSignificantChangeAcademyPerformanceConcernsCommand, object>(
         httpClient, expectedPath, command), Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetAcademyPerformanceConcerns_WhenApiCallFails_ShouldThrow(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      SetSignificantChangeAcademyPerformanceConcernsCommand command = new(YesNoNotApplicableAnswer.No, null, null);
      httpClientService
         .Setup(x => x.Put<SetSignificantChangeAcademyPerformanceConcernsCommand, object>(
            It.IsAny<HttpClient>(), "/significant-change/84/AcademyPerformanceConcerns", command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      await Assert.ThrowsAsync<ApiResponseException>(() => sut.SetAcademyPerformanceConcerns(84, command));
   }

   [Theory]
   [AutoMoqData]
   public async Task SetSpecialSchoolSatelliteConsiderations_WhenApiCallSucceeds_ShouldPutToExpectedPath(
      [Frozen] Mock<IHttpClientService> httpClientService,
      [Frozen] Mock<IDfeHttpClientFactory> httpClientFactory,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      string expectedPath = string.Format(PathFor.SetSignificantChangeSpecialSchoolSatelliteConsiderations, id);
      HttpClient httpClient = new();
      SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.No,
         "Requirements gap identified",
         "Satellite site review");

      httpClientFactory
         .Setup(x => x.CreateAcademisationClient())
         .Returns(httpClient);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand, object>(httpClient, expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.OK, new object()));

      await sut.SetSpecialSchoolSatelliteConsiderations(id, command);

      httpClientService.Verify(
         x => x.Put<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand, object>(httpClient, expectedPath, command),
         Times.Once);
   }

   [Theory]
   [AutoMoqData]
   public async Task SetSpecialSchoolSatelliteConsiderations_WhenApiCallFails_ShouldThrowApiResponseException(
      [Frozen] Mock<IHttpClientService> httpClientService,
      SignificantChangeProjectRepository sut)
   {
      const int id = 82;
      string expectedPath = string.Format(PathFor.SetSignificantChangeSpecialSchoolSatelliteConsiderations, id);
      SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand command = new(
         YesNoNotApplicableAnswer.Yes,
         string.Empty,
         string.Empty);

      httpClientService
         .Setup(x => x.Put<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand, object>(It.IsAny<HttpClient>(), expectedPath, command))
         .ReturnsAsync(new ApiResponse<object>(HttpStatusCode.InternalServerError, null));

      ApiResponseException exception = await Assert.ThrowsAsync<ApiResponseException>(
         () => sut.SetSpecialSchoolSatelliteConsiderations(id, command));

      exception.Message.Should().Be("Request to Api failed | StatusCode - InternalServerError");
   }
}
