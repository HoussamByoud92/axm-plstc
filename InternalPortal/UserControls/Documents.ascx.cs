using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InternalPortal.UserControls
{
    public partial class Documents : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public List<Document> GetDocuments()
        {
            var documents = new List<Document>();

            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;

            var cnssDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypesFr.SocialSecurity,
                Name = Enumerations.DocumentTypesFr.SocialSecurity.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_CNSS.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(cnssDocument);

            var iceDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypesFr.UnifiedIdentificationCertificate,
                Name = Enumerations.DocumentTypesFr.UnifiedIdentificationCertificate.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_ICE.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(iceDocument);

            var taxDeclarationDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypesFr.TaxDeclaration,
                Name = Enumerations.DocumentTypesFr.TaxDeclaration.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Impots.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(taxDeclarationDocument);

            var statutsDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypesFr.Statuts,
                Name = Enumerations.DocumentTypesFr.Statuts.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Statut.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(statutsDocument);

            var commercialRegisterDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypesFr.CommercialRegister,
                Name = Enumerations.DocumentTypesFr.CommercialRegister.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Registre.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(commercialRegisterDocument);

            return documents;
        }

    }
}