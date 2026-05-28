using Microsoft.AspNetCore.Http;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TrainingModule.Models;

namespace TrainingModule.Interface
{
    public interface ITrainingModule
    {
        Result<string> GetPlanEventDetails(TrainingModuleModel obj);
        Result<string> GetAllDropDownForTrainingModule(DropDownModule obj);
        Result<DataTable> AddUpdatePlanEvent(TrainingModuleModel obj);
        Result<DataTable> DeletePlanEvent(TrainingModuleModel obj);
        Result<DataTable> AddScheduleOfPlannedEvent(ViewPlannedEventModel obj);

        Result<string> GetScheduledEventDashboardCount(TrainingModuleModel obj);
        Result<string> GetScheduledEventDetails(TrainingModuleModel obj);
        Result<DataTable> CancelScheduleEvent(ViewPlannedEventModel obj);
        #region Add Nominee
        Result<DataTable> AddParticipantDetail(Nomination obj);

        Result<DataTable> ReplaceParticipantDetail(Nomination obj);

        Result<string> GetScheduleEventWiseParticipantDetail(Nomination obj);
        Result<string> GetNominationList(Nomination obj);
        Result<DataTable> RemoveNomination(ParticipantDetail obj);

        Result<string> GetImplementingUnitWiseAccountCenter(Nomination obj);
        Result<DataTable> AddEventImplementUnitAccountCenterMapping(Nomination obj);
        #endregion

        Result<DataTable> GetImplementationUnitList(bool iscbotype);

        Result<DataTable> GetImplementAgencyWithEventTitle();
        Result<DataTable> GetDesignationListBasedonImplementationUnit(ImplementationUnitDetails obj);

        Result<string> GetTrainingAttedance(AttedanceModel obj);
        Result<DataTable> AddUpdateTrainingAttedance(AttedanceModel obj);
        Result<DataTable> SaveAndForwardScheduleEvent(saveAndForwardModel obj, string authToken);
        Result<string> GetApprovalScheduledEventDetails(TrainingModuleModel obj);
        Result<string> GetApprovalScheduleEventWiseParticipantDetail(Nomination obj);
        Result<DataTable> ChangeParticipantDetailStatus(changestatusnominee obj);

        Result<string> GetRatingMasterData();
        Result<string> GetGeneralRatingMasterData();
        Result<DataTable> AddFeedback(FeedbackModel obj);
        Result<DataTable> CheckExistsFeedback(FeedbackModel obj);

        Result<DataTable> Generatefeedbacklink(GeneratefeedbackModel obj);
        public Result<string> GetRatingFeedbackData(GeneratefeedbackModel obj);

        Result<DataTable> SendNotificationToParticipantList(EventWiseNotificationDetail obj);
        Result<DataTable> AddAttendanceAndPrePostEvaluationDocument(uploadEventDocumentModel obj);

        Result<string> GetNominationApprovalTimePeriod(ActivityBufferTimeModel obj);

        public Result<string> GetImplementationwiseDesignation(ImplementationwiseDesignationModel obj);

        public Result<string> GetPlaneventReportData(ReportModel obj);


        Result<string> GetEventAttadanceAttachment(EventAttadanceAttachmentModel obj);        
        Result<DataTable> AddUpdateEventAttadanceAttachment(EventAttadanceAttachmentModel obj);
        Result<DataTable> DeleteEventAttadanceAttachment(EventAttadanceAttachmentModel obj);
        public Result<string> GetYearWiseTrainingReportData(yearWiseTrainingReportModel obj);
        public Result<string> GetRametiWiseTrainingReportData(yearWiseTrainingReportModel obj);
        public Result<string> GetTrainingDashbaordData(trainingDashboardData obj);

        #region other training module start

        Result<DataTable> GetOtherTrainingImplementAgencyWithEventTitle();

        Result<DataTable> AttendanceUpload(IFormCollection form);

        Result<DataTable> AddUpdateOtherTrainingDetails(OtherTrainingModuleModel obj);

        Result<string> GetOtherPlanEventList(OtherTrainingModuleModel obj);

        Result<string> DeleteOtherPlanEventDetails(OtherTrainingModuleModel obj);

        Result<string> DeleteAttendanceFile(OtherTrainingModuleModel obj);
        Result<string> GetCBOWiseTrainingOtherEventReportData(OtherTrainingEventReportModel obj);
        Result<string> GetComprehensiveCapacityBuildingReportData(OtherTrainingEventReportModel obj);

        Result<string> GetUniqueCboDetails(OtherTrainingEventReportModel obj);
        #endregion other training module end
    }
}
