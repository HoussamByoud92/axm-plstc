using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using Helpers;

namespace DeclarantPortal.UserControls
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
                CodeDocumentType=(int)Enumerations.DocumentTypes.SocialSecurity,
                Name= Enumerations.DocumentTypes.SocialSecurity.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_CNSS.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(cnssDocument);

            var iceDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypes.UnifiedIdentificationCertificate,
                Name = Enumerations.DocumentTypes.UnifiedIdentificationCertificate.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_ICE.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(iceDocument);

            var taxDeclarationDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypes.TaxDeclaration,
                Name = Enumerations.DocumentTypes.TaxDeclaration.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Impots.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(taxDeclarationDocument);

            var statutsDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypes.Statuts,
                Name = Enumerations.DocumentTypes.Statuts.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Statut.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(statutsDocument);

            var commercialRegisterDocument = new Document
            {
                CodeDocumentType = (int)Enumerations.DocumentTypes.CommercialRegister,
                Name = Enumerations.DocumentTypes.CommercialRegister.GetDescription(),
                PathOnServer = HelperClass.UploadDocument(FileUpload_Registre.PostedFile, documentsRepositoryPath),
                CreatedDate = DateTime.Now
            };
            documents.Add(commercialRegisterDocument);

            return documents;
        }

    }
}