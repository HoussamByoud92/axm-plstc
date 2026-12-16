using Helpers;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using Utilities;
using DataAccess;
using Xceed.Words.NET;

namespace DeclarantPortal
{
    public class GenerateDocuments
    {
     
        public static string GenerateReceipt(Operator @operator, Enumerations.OperatorTypes operatorTypes)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Receipts";
            pathOnServer += @"\" + @operator?.LegalInformation?.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            var destinationFileDocx = pathOnServer + ".docx";
            var destinationFilePdf = pathOnServer + ".pdf";

            var templatePath = string.Empty;
            switch (operatorTypes)
            {
                case Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    templatePath = @"~/Templates/ReceiptModelImporterExporter.docx";
                    break;
                case Enumerations.OperatorTypes.PlasticsRecyclers:
                    templatePath = @"~/Templates/ReceiptModelRecycler.docx";
                    break;
                case Enumerations.OperatorTypes.RawMaterialDistributors:
                    templatePath = @"~/Templates/ReceiptModelDistributor.docx";
                    break;
                case Enumerations.OperatorTypes.RawMaterialTransformers:
                    templatePath = @"~/Templates/ReceiptModelTransformer.docx";
                    break;
            }

            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (var document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", DateTime.Now.ToString("dd/MM/yyyy"));
                document.ReplaceText("[2]", @operator.LegalInformation.CompanyName);
                document.ReplaceText("[3]", @operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[4]", DateTime.Now.ToString("dd/MM/yyyy"));
                if (@operator.NumDepot != null) document.ReplaceText("[5]", @operator.NumDepot);
                else document.ReplaceText("[5]", "");

                var responseTime = DateTime.Now.AddDays(30);
                document.ReplaceText("[6]", responseTime.ToString("dd/MM/yyyy"));
                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePdf);

            return destinationFilePdf;
        }


        public static string GenerateLocalPurchaseReceipt(Operator @operator, Enumerations.LocalPurchaseAuthorizationTypes lpaTypes)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Receipts";
            pathOnServer += @"\" + @operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            var destinationFileDocx = pathOnServer + ".docx";
            var destinationFilePdf = pathOnServer + ".pdf";

            var templatePath = string.Empty;
            switch (lpaTypes)
            {
                case Enumerations.LocalPurchaseAuthorizationTypes.AuthorizationCreated:
                    templatePath = @"~/Templates/ReceiptModelAuthorizationCreated.docx";
                    break;
                case Enumerations.LocalPurchaseAuthorizationTypes.AuthorizationSuspended:
                    templatePath = @"~/Templates/ReceiptModelAuthorizationSuspended.docx";
                    break;
                case Enumerations.LocalPurchaseAuthorizationTypes.AuthorizationRenewed:
                    templatePath = @"~/Templates/ReceiptModelAuthorizationRenewed.docx";
                    break;
            }

            File.Copy(System.Web.HttpContext.Current.Server.MapPath(templatePath), destinationFileDocx, true);

            using (var document = DocX.Load(destinationFileDocx))
            {
                document.ReplaceText("[1]", DateTime.Now.ToString("dd/MM/yyyy"));
                document.ReplaceText("[2]", @operator.LegalInformation.CompanyName);
                document.ReplaceText("[3]", @operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[4]", DateTime.Now.ToString("dd/MM/yyyy"));
                if (@operator.NumDepot != null) document.ReplaceText("[5]", @operator.NumDepot);
                else document.ReplaceText("[5]", "");

                var responseTime = DateTime.Now.AddDays(30);
                document.ReplaceText("[6]", responseTime.ToString("dd/MM/yyyy"));
                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePdf);

            return destinationFilePdf;
        }

        public static string GenerateCertificate(Operator @operator, Enumerations.OperatorTypes operatorTypes)
        {
            var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
            var pathOnServer = documentsRepositoryPath + "Certificates";
            pathOnServer += @"\" + @operator.LegalInformation.UnifiedIdentificationNumberOfCompany + Guid.NewGuid();

            var destinationFileDocx = pathOnServer + ".docx";
            var destinationFilePdf = pathOnServer + ".pdf";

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

            using (var document = DocX.Load(destinationFileDocx))   
            {
                document.ReplaceText("[1]", DateTime.Now.ToString("dd/MM/yyyy"));
                if (@operator.NumDepot != null) document.ReplaceText("[2]", @operator.NumDepot );
                else document.ReplaceText("[2]", "");

                document.ReplaceText("[3]", @operator.LegalInformation.CompanyName );
                document.ReplaceText("[4]", @operator.LegalInformation.SocialHeadquarters);
                document.ReplaceText("[5]", @operator.LegalInformation.UnifiedIdentificationNumberOfCompany);
                document.ReplaceText("[6]", @operator.LegalInformation.CommercialRegistrationNum.ToString());
                document.ReplaceText("[7]", @operator.CreatedDate.ToString("dd/MM/yyyy"));
              
                document.Save();
            }

            Convert(destinationFileDocx, destinationFilePdf);

            return destinationFilePdf;
        }

        public static string GetArabicMounth(int m)
        {
            var mounth = "";
            switch (m)
            {
                case 1:
                    mounth = "يناير";
                    break;
                case 2:
                    mounth = "فبراير";
                    break;
                case 3:
                    mounth = "مارس";
                    break;
                case 4:
                    mounth = "أبريل";
                    break;
                case 5:
                    mounth = "مايو";
                    break;
                case 6:
                    mounth = "يونيو";
                    break;
                case 7:
                    mounth = "يوليوز";
                    break;
                case 8:
                    mounth = "غشت";
                    break;
                case 9:
                    mounth = "سبتمبر";
                    break;
                case 10:
                    mounth = "أكتوبر";
                    break;
                case 11:
                    mounth = "نوفمبر";
                    break;
                case 12:
                    mounth = "ديسمبر";
                    break;

            }
            return mounth;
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
            var oWord = new Microsoft.Office.Interop.Word.Application
            {

                // Make this instance of word invisible (Can still see it in the taskmgr).
                Visible = false
            };

            // Interop requires objects.
            object oMissing = System.Reflection.Missing.Value;
            object isVisible = true;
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
            oDoc.Activate();

            // Save this document using Word
            oDoc.SaveAs(ref oOutput, ref oFormat, ref oMissing, ref oMissing,
                ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing
                );

            // Always close Word.exe.
            oWord.Quit(ref oMissing, ref oMissing, ref oMissing);
        }
    }
}