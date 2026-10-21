using MasterMS.Areas.Master.Models;
using SmartMaharashtra.Database.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MasterMS.Areas.Master.Interface
{
    public interface ICMSMenuContent
    {
        Result<DataTable> AddMouDetails(MouMasterModel obj);
        Result<DataTable> UpdateMouDetails(MouMasterModel obj);
        Result<string> GetMouMasterDetails();
        Result<string> getAllMouType();
        Result<DataTable> DeleteMouDetails(MouMasterModel obj);
        Result<string> GetMouMasterDetailById(int id);
        


        #region Work With US
        Result<string> FetchWorkWithUsCategory();
        Result<string> FetchWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> AddWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> UpdateWorkWithUsDetails(WorkWithUsMasterModel obj);
        Result<DataTable> DeleteWorkWithUsDetails(WorkWithUsMasterModel obj);

        #endregion

        #region Project Document
        Result<string> GetProjectDocumentDetails();
        Result<DataTable> AddProjectDocumentDetails(ProjectDocumentModel obj);
        Result<DataTable> UpdateProjectDocumentDetails(ProjectDocumentModel obj);
        Result<DataTable> DeleteProjectDocumentDetails(ProjectDocumentModel obj);
        #endregion

        #region General Publication
        Result<string> GetGeneralPublicationDetails(GeneralPublicationMasterModel obj);
        Result<DataTable> AddGeneralPublicationDetails(GeneralPublicationMasterModel obj);
        Result<DataTable> UpdateGeneralPublicationDetails(GeneralPublicationMasterModel obj);
        Result<DataTable> DeleteGeneralPublicationDetails(GeneralPublicationMasterModel obj);
        #endregion
    }
}
