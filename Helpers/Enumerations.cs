using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public static class Enumerations
    {
        public enum PopupImage
        {
            None, Success, Info, Tip, Error
        }

        public enum MessageRepositoryTypes
        {
            File, Events
        }

        public enum TraceType
        {
            Information, Warning, Error
        }

        public enum TraceEntryType
        {
            [Description("Information")]
            Information,
            [Description("Authentification")]
            Authentification,
            [Description("Historique : Classement/Catégorisation")]
            ImporterHistory
        }

        public enum SessionKeywords
        {
            ConnectedUser,
            ReceiptPathToDownload,
            CertificatePathToDownload
        }

        public enum AlertType
        {
            GeneralInfo, NewMessage, NewTask
        }

        public enum QueryStringKeywords
        {
            ReturnUrl,
        }

        public enum ConfigKeywords
        {
            MessageRepository, LogFilePath, SecondaryLogFilePath, AppName, SendAppNotification, BasicLink,
            DocumentsRepositoryPath, DocumentsRepositoryTemporaryPath, GeneralConditions, GeneralConditionsAr, DocumentsToDownload
        }

        public enum TaskCategory
        {
            Success, Warning, Info
        }

        public enum VisibilityStatus
        {
            ReadOnly, Editable, NotAllowed
        }

        public enum OperatorTypes
        {
            RawMaterialTransformers = 1,
            RawMaterialDistributors = 2,
            PlasticsRecyclers = 3,
            ImportersAndExportersOfPlasticBags = 4
        }

        public enum LocalPurchaseAuthorizationTypes
        {
           AuthorizationCreated = 1,
           AuthorizationSuspended = 2,
           AuthorizationRenewed = 3
        }


        public enum Months
        {
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12
        }

        public enum DocumentTypes
        {
            [Description("Statuts | الأنظمة الأساسية")]
            Statuts = 1,
            [Description("Contrat d'abonnement à l'électricité | عقد الاشتراك بالكهرباء")]
            ElectricitySubscriptionContract = 2,
            [Description("Déclaration fiscale | التصريح الضريبي")]
            TaxReturn = 3,
            [Description("Registre du commerce | السجل التجاري")]
            CommercialRegister = 4,
            [Description("Sécurité sociale CNSS | الضمان الاجتماعي")]
            SocialSecurity = 6,
            [Description("ICE | شهادة التعريف الموحد")]
            UnifiedIdentificationCertificate = 7,
            [Description("Liste des clients actualisée | لائحة الزبناء")]
            ListOfClients = 8,
            [Description("Déclaration des impots | التصريح الضريبي")]
            TaxDeclaration =9,
            [Description("Engagement sur l’honneur | التزام بالشرف")]
            CommitmentToHonor = 10,
            [Description("Justificatif de la consommation électrique | إثبات استهلاك الكهرباء")]
            ProofOfElectricityConsumption = 1010,
            [Description("Titre de propriété ou contrat de location | سند الملكية أو عقد الإيجار")]
            PropertyTitleOrRentalContract =1011,
            [Description("Patente | براءة الإختراع")]
            Patent = 1013
        }

        public enum DocumentTypesFr
        {
            [Description("Statuts")]
            Statuts = 1,
            [Description("Contrat d'abonnement à l'électricité")]
            ElectricitySubscriptionContract = 2,
            [Description("Déclaration fiscale")]
            TaxReturn = 3,
            [Description("Registre du commerce")]
            CommercialRegister = 4,
            [Description("Sécurité sociale CNSS")]
            SocialSecurity = 6,
            [Description("ICE")]
            UnifiedIdentificationCertificate = 7,
            [Description("Liste des clients actualisée")]
            ListOfClients = 8,
            [Description("Déclaration des impots")]
            TaxDeclaration = 9,
            [Description("Engagement sur l’honneur")]
            CommitmentToHonor = 10,
            [Description("Justificatif de la consommation électrique")]
            ProofOfElectricityConsumption = 1010,
            [Description("Titre de propriété ou contrat de location")]
            PropertyTitleOrRentalContract = 1011
        }

        public enum DocumentToDownload
        {
            [Description("Engagement sur l’honneur | التزام بالشرف")]
            CommitmentToHonor = 3,           
        }

        public enum MonthlyDeclarationsForRegisterOfManufacturers
        {
            QuantityOfBagsImportedAndManufactured,
            TotalBagSalesTransactions,
            FinalStockOfPBags
        }

        public enum MonthlyDeclarationsForRegisterOfPbUsers
        {
            StockOfIndustrialBags,
            ImportedIndustrialBags,
            LocalPurchasesOfIndustrialBags,
            IndustrialBagsConsumedForPackaging,
            IndustrialBagsConsumedPerFinishedProductPackaged
        }

        public static string GetDescription(this Enum genericEnum)
        {
            var genericEnumType = genericEnum.GetType();
            var memberInfo = genericEnumType.GetMember(genericEnum.ToString());
            if (memberInfo != null && memberInfo.Length > 0)
            {
                var attribs = memberInfo[0].GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false);
                if (attribs != null && attribs.Length > 0)
                {
                    return ((System.ComponentModel.DescriptionAttribute)attribs.ElementAt(0)).Description;
                }
            }
            return genericEnum.ToString();
        }

        // ADD START
        public enum MonthlyDeclarationsForWasteRecyclersRegister
        {
            PlasticWastesStock,
            PlasticWastesImported,
            LocalPurchasesForPlasticWastes,
            PlasticWastesConsumed,
            PlasticWastesInventory,
            QuantityImportedForPlasticWastes
        }

        public enum MonthlyDeclarationsForFinishedProductsRecyclersRegister
        {
            FinishedProductsManufactured,
            TotalSalesForFinishedProducts,
            FinishedProductsStock,
            TotalSalesFinishedProduct
        }

        public enum MonthlyDeclarationsForFinishedProductsTransformersRegister
        {
            FinishedProductsManufactured,
            TotalSalesForFinishedProducts,
            FinishedProductsStock,
            FinishedProducts,
            TotalSalesFinishedProduct,
            FinalStockFinishedProducts
        }

        public enum MonthlyDeclarationsForRawMaterialTransformersRegister
        {
            RawMaterialsStock,
            RawMaterialsImported,
            LocalPurchasesForRawMaterials,
            RawMaterialsConsumed,
            StockRawMaterials,
            QuantityRawMaterialsImported,
            LocalAcquisitionsRawMaterials,
            QuantityRawMaterialsConsumed
        }

        public enum MonthlyDeclarationsForElectricityConsumptionRegister
        {
            ElectricityConsumptionForRecyclers,
            ElectricityConsumptionForTransformers,
        }


        public enum MeetingState
        {
            waitingReport = 1,
            canceled = 2,
            closed = 3
        }


        // ADD END
    }
}
