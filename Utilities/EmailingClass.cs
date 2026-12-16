using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Helpers;
using Utilities.EmailingServiceReference;
using DataAccess;

namespace Utilities
{
   public class EmailingClass
    {
        private string AppName => ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.AppName.ToString()] as string;

        private bool SendAppNotification
        {
            get
            {
                var sendAppNotificationSerialized = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.SendAppNotification.ToString()] as string;
                if (!string.IsNullOrWhiteSpace(sendAppNotificationSerialized) && bool.TryParse(sendAppNotificationSerialized, out var sendAppNotification))
                    return sendAppNotification;
                return false;
            }
        }

        private void SendNotification(string emails, string templateName, Dictionary<string, string> parametres)
        {
            if (!SendAppNotification) return;
            using (var c = new MailClient())
            {
                c.SendByTemplateName(new MailParams
                {
                    ApplicationName = AppName,
                    MailTo = emails,
                    TemplateName = templateName,
                    Parametres = parametres
                });
            }
        }

        private void SendNotificationWithAttachement(string emails, string templateName, Dictionary<string, string> parametres, byte[] binFile)
        {
            if (!SendAppNotification) return;
            var attachement = new Attachement { BinFile = binFile, Name = "Récépissé" };
            using (var c = new MailClient())
            {
                c.SendByTemplateName(new MailParams
                {
                    ApplicationName = AppName,
                    MailTo = emails,
                    TemplateName = templateName,
                    Parametres = parametres,
                    Attachements = new Attachement[] { attachement }
                });
            }
        }

        private void SendNotificationWithInvitation(string emails, string templateName, Dictionary<string, string> parametres, byte[] binFile)
        {
            if (!SendAppNotification) return;
            var attachement = new Attachement { BinFile = binFile, Name = "Convocation" };
            using (var c = new MailClient())
            {
                c.SendByTemplateName(new MailParams
                {
                    ApplicationName = AppName,
                    MailTo = emails,
                    TemplateName = templateName,
                    Parametres = parametres,
                    Attachements = new Attachement[] { attachement }
                });
            }
        }


        public void SendNotification_ResetPassword(string declarantName, string declarantEmail, string password)
        {
            SendNotification(declarantEmail, "ResetPassword", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "Password", password }              
            });
        }

        public void SendNotification_ActivateAccount(string declarantName, string declarantEmail, string link)
        {
            SendNotification(declarantEmail, "ActivateAccount", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "link", link }
            });
        }

        public void SendNotification_RequiresValidation(string declarantName, string operatorType,string companyName, string ice, string agentsEmails)
        {
            SendNotification(agentsEmails , "RequiresValidation", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "OperatorType", operatorType },
                { "companyName", companyName },
                { "ice", ice }
            });
        }

        public void SendNotification_AuthorizationRequestValidation(string declarantName, string operatorType, string companyName, string ice, string agentsEmails)
        {
            SendNotification(agentsEmails, "AuthorizationRequestValidation", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "OperatorType", operatorType },
                { "CompanyName", companyName },
                { "ICE", ice }
            });
        }

        public void SendNotification_RequiresValidationOfModification(string declarantName, string operatorType, string companyName, string ice, string agentsEmails)
        {
            SendNotification(agentsEmails, "RequiresValidationOfModification", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "OperatorType", operatorType },
                { "CompanyName", companyName },
                { "ICE", ice }
            });
        }

        public void SendNotification_DemandeReceived(string declarantName, string declarantEmail, byte[] bytes)
        {
            SendNotificationWithAttachement(declarantEmail, "DemandeReceived", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            }, bytes);
        }


        public void SendNotification_ConfirmCancelDeclaration_Delegation(string declarantName, string operatorType, string companyName, string ice, string delegtionMails)
        {
            SendNotification(delegtionMails, "ConfirmCancelDeclaration_Delegation", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName },
                { "OperatorType", operatorType },
                { "CompanyName", companyName },
                { "ICE", ice }
            });
        }

        public void SendNotification_ConfirmCancelDeclaration_Declarant(string companyName, string ice, string declarantMail)
        {
            SendNotification(declarantMail, "ConfirmCancelDeclaration_Declarant", new Dictionary<string, string>
            {
                { "CompanyName", companyName },
                { "ICE", ice }
            });
        }

        public void SendNotification_VisitInitiated(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "SendVisitInitiated", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }

        public void SendNotification_MeetingInitiated(string declarantName, string declarantEmail, byte[] bytes)
        {
            SendNotificationWithInvitation(declarantEmail, "MeetingInitiated", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            }, bytes);
        }

        public void SendNotification_DeclarationValidated(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "SendDeclarationValidated", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }

        public void SendNotification_SentForCorrection(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "SendForCorrection", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }

        public void SendNotification_SentDemandForCompletion(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "SendForCompletion", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }

        public void SendNotification_RejectDemand(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "RejectDemand", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }

        public void SendNotification_DemandSuspended(string declarantName, string declarantEmail)
        {
            SendNotification(declarantEmail, "SuspendDemand", new Dictionary<string, string>
            {
                { "DeclarantName", declarantName }
            });
        }


        // Still not created this one
        public void SendNotification_Report(string cadreDSASD, string cadreDSASDEmail, byte[] bytes)
        {
            SendNotificationWithAttachement(cadreDSASDEmail, "ReportReceived", new Dictionary<string, string>
            {
                { "DeclarantName", cadreDSASD }
            }, bytes);
        }

        #region ReminderAlert

        public void SendReminder(List<RegistersRemindersNotification> notifications)
        {
            if (!SendAppNotification) return;

            using (var c = new MailClient())
            {
                foreach (var m in notifications)
                {
                    c.SendByTemplateName(new MailParams
                    {
                        ApplicationName = AppName,
                        MailTo = m.Declarant.Email,
                        TemplateName = "SendReminderNotification",
                        Parametres = new Dictionary<string, string>
                        {
                            { "DeclarantFullName", m.Declarant.FullName },
                            { "MonthName", m.Month.Name },
                            { "MonthArabicName", m.Month.ArabicName } }
                    });
                }
            }
        }

        public void SendDelayNotification (List<RegistersDelayNotification> notifications)
        {
            if (!SendAppNotification) return;

            using (var c = new MailClient())
            {
                foreach (var m in notifications)
                {
                    c.SendByTemplateName(new MailParams
                    {
                        ApplicationName = AppName,
                        MailTo = m.Declarant.Email,
                        TemplateName = "SendDelayNotification",
                        Parametres = new Dictionary<string, string>
                        {
                            { "DeclarantFullName", m.Declarant.FullName },
                            { "LateMonthsName", m.LateMonthsName },
                            { "LateMonthsArabicName", m.LateMonthsArabicName } }
                    });
                }
            }
        }

        #endregion

    }
}
