using DataAccess;
using Helpers;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using Xceed.Words.NET;

namespace InternalPortal
{
    public class GenerateDocuments
    {
        public static string GenerateDonneesSociete(Operator @operator)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Receipts";
            pathOnServer += @"\" + @operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            var destinationFileDocx = pathOnServer + ".docx";
            var destinationFilePdf = pathOnServer + ".pdf";

            var templatePath = @"~/Templates/GenerateDonneesSociete.docx";


            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (var document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", @operator.LegalInformation.CompanyName);
                document.ReplaceText("[2]", @operator.LegalInformation.AbbreviationCompanyName);
                document.ReplaceText("[3]", @operator.LegalInformation.NameOfCompanyOwner);
                document.ReplaceText("[4]", @operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[5]", @operator.LegalInformation.CommercialRegistrationNum.ToString());
                document.ReplaceText("[6]", @operator.LegalInformation.DateOfStartActivity.ToString());
                document.ReplaceText("[7]", @operator.LegalInformation.NumberOfJobPositions.ToString());
                document.ReplaceText("[8]", @operator.LegalInformation.Capital.ToString());
                document.ReplaceText("[9]", @operator.LegalInformation.FormesJuridique.Name);
                document.ReplaceText("[10]", @operator.LegalInformation.SocialHeadquarters);
                document.ReplaceText("[11]", @operator.LegalInformation.NumTel);
                document.ReplaceText("[12]", @operator.LegalInformation.NumTelResponsiblePerson);
                document.ReplaceText("[13]", @operator.LegalInformation.Email);

                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePdf);

            return destinationFilePdf;
        }
        public static string GenerateCertificate(Operator @operator, Enumerations.OperatorTypes operatorTypes)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Certificates";

            // pathOnServer += @"\" + @operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

     
            if (!string.IsNullOrEmpty(@operator.NumDepot)) 
            { 
                var t = @operator.NumDepot.Split('/');
                if(t.Length > 0)     pathOnServer += @"\" + t[0] + "-" + @operator.LegalInformation.CompanyName;
            }
            else
            {
                pathOnServer += @"\" + @operator.NumDepot + "-" + @operator.LegalInformation.CompanyName;
            }
  


            string destinationFileDocx = @pathOnServer + ".docx";
            string destinationFilePDF = @pathOnServer + ".pdf";

            var templatePath = string.Empty;
            switch (operatorTypes)
            {
                case Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    templatePath = @"~/Templates/CertificateModelImporterExporter.docx";
                    break;
                case Enumerations.OperatorTypes.PlasticsRecyclers:
                    templatePath = @"~/Templates/CertificateModelRecycler.docx";
                    break;
                case Enumerations.OperatorTypes.RawMaterialDistributors:
                    templatePath = @"~/Templates/CertificateModelDistributor.docx";
                    break;
                case Enumerations.OperatorTypes.RawMaterialTransformers:
                    templatePath = @"~/Templates/CertificateModelTransformer.docx";
                    break;
            }

            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (DocX document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", DateTime.Now.ToShortDateString());
                if (@operator.NumDepot != null) document.ReplaceText("[2]", @operator.NumDepot);
                else document.ReplaceText("[2]", "");
                document.ReplaceText("[3]", @operator.LegalInformation.AbbreviationCompanyName);  //CompanyName
                document.ReplaceText("[4]", @operator.LegalInformation.SocialHeadquarters);
                document.ReplaceText("[5]", @operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[6]", @operator.LegalInformation.CommercialRegistrationNum.ToString());
                document.ReplaceText("[7]", @operator.CreatedDate.ToShortDateString());
                document.ReplaceText("[8]", @operator.CreatedDate.Year.ToString());

                var activites = "";
                foreach (var item in @operator.ActivitesDeclarantes)
                {
                    if (activites == "") activites = activites + " - " + item.ArabicName;
                    else activites = activites + " - " + item.ArabicName;
                }

                document.ReplaceText("[9]", activites);

                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePDF);

            return destinationFilePDF;
        }
        public static string GenerateLettreAutorisation(LocalPurchaseAuthorisation authorisation)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Certificates";
            pathOnServer += @"\" + authorisation.Operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            string destinationFileDocx = @pathOnServer + ".docx";
            string destinationFilePDF = @pathOnServer + ".pdf";

            var templatePath = string.Empty;
            templatePath = @"~/Templates/AutorisationTemplate.docx";


            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (DocX document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", DateTime.Now.ToString("dd/MM/yyyy"));
                document.ReplaceText("[2]", authorisation.Id.ToString());
                document.ReplaceText("[3]", authorisation.Operator.LegalInformation.AbbreviationCompanyName);
                document.ReplaceText("[4]", authorisation.Operator.LegalInformation.SocialHeadquarters);
                document.ReplaceText("[5]", authorisation.Operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[6]", authorisation.Operator.LegalInformation.CommercialRegistrationNum.ToString());
                document.ReplaceText("[7]", authorisation.RequestDate.Value.AddYears(1).ToString("dd/MM/yyyy"));

                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePDF);

            return destinationFilePDF;
        }
        public static string GenerateLettreSuspension(LocalPurchaseAuthorisation authorisation)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Certificates";
            pathOnServer += @"\" + authorisation.Operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            string destinationFileDocx = @pathOnServer + ".docx";
            string destinationFilePDF = @pathOnServer + ".pdf";

            var templatePath = string.Empty;
            templatePath = @"~/Templates/SuspensionTemplate.docx";


            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (DocX document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", DateTime.Now.ToString("dd/MM/yyyy"));
                //document.ReplaceText("[2]", authorisation.Id.ToString());
                document.ReplaceText("[3]", authorisation.Operator.LegalInformation.AbbreviationCompanyName);
                document.ReplaceText("[4]", authorisation.Operator.LegalInformation.SocialHeadquarters);
                document.ReplaceText("[5]", authorisation.Operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[6]", authorisation.Operator.LegalInformation.CommercialRegistrationNum.ToString());
                //document.ReplaceText("[7]", string.Format("{0:dd/MM/yyyy}", authorisation.RequestDate.Value.AddYears(1).ToShortDateString()));

                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePDF);

            return destinationFilePDF;
        }
        public static void Convert(string input, string output)
        {
            using (Spire.Doc.Document doc = new Spire.Doc.Document())
            {
                doc.LoadFromFile(input);
                doc.SaveToFile(output, Spire.Doc.FileFormat.PDF);
            }
        }
        public static void Convert(string input, string output, WdSaveFormat format)
        {

            // Create an instance of Word.exe
            Microsoft.Office.Interop.Word.Application oWord = new Microsoft.Office.Interop.Word.Application
            {

                // Make this instance of word invisible (Can still see it in the taskmgr).
                Visible = false
            };

            // Interop requires objects.
            object oMissing = System.Reflection.Missing.Value;
            object isVisible = false;
            object readOnly = true;     // Does not cause any word dialog to show up
            //object readOnly = false;  // Causes a word object dialog to show at the end of the conversion
            object oInput = input;
            object oOutput = output;
            object oFormat = format;

            // Load a document into our instance of word.exe
            _Document oDoc = oWord.Documents.Open(
                ref oInput, ref oMissing, ref readOnly, ref oMissing, ref oMissing,
                ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                ref oMissing, ref isVisible, ref oMissing, ref oMissing, ref oMissing, ref oMissing
                );

            // Make this document the active document.
            //oDoc.Activate();

            // Save this document using Word
            //oDoc.SaveAs(ref oOutput, ref oFormat, ref oMissing, ref oMissing,
            //    ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
            //    ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing
            //    );

            oDoc.ExportAsFixedFormat(output, WdExportFormat.wdExportFormatPDF, false);

            // Always close Word.exe.
            oWord.Quit(ref oMissing, ref oMissing, ref oMissing);
        }
    }
}