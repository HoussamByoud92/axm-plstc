using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InternalPortal
{
    public partial class Accueil : System.Web.UI.Page
    {
        public string ReceiptPathToDownload
        {
            get
            {
                if (Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] != null)
                    return Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()].ToString();
                return null;
            }
        }

        //public User ConnectedUser
        //{
        //    get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
        //    set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        //}
         protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                Tracing.Trace(Enumerations.TraceType.Information, "Authentication factory", "Page_Init Accueil.aspx ConnectedUser == null");
                if (!IsPostBack)
                {                  
                    var ConnectedUser = (User)Session[Enumerations.SessionKeywords.ConnectedUser.ToString()];
                    if (ConnectedUser.Roles.Any(x => x.ID == HelperClass.Controleur) && ConnectedUser.CodeDelegation.HasValue)
                    {
                        VisitsToTreatDiv.Visible = true;
                        VisitsToTreatForLPADiv.Visible = true;
                    }                       
                    if (ConnectedUser.Roles.Any(x => x.ID == HelperClass.CadreDsasd))
                    {
                        //ActivitiesDeclarationsToValidateDiv.Visible = true;
                        DeclarationsCanceledByDeclarantDiv.Visible = true;
                        UntreatedDeclarations.Visible = true;
                        DeclarationsForCorrectionDiv.Visible = true;
                    }
                    if (ConnectedUser.Roles.Any(x => x.ID == HelperClass.DirecteurDsasd))
                    {
                        LocalPurchaseAutorisationsToValidateDiv.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                }
                else
                {
                    //Page.Form.Attributes.Add("enctype", "multipart/form-data");
                    //DownloadReceipt();
                }

                //if (!string.IsNullOrWhiteSpace(ReceiptPathToDownload))
                //{
                //    DownloadHided.Value = "true";
                //}
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void DownloadReceipt()
        {

            if (!string.IsNullOrWhiteSpace(ReceiptPathToDownload))
            {
                var path = ReceiptPathToDownload;
                Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = null;

                if (File.Exists(path))
                {
                    this.Page.DownloadDocument(path);
                }
                else
                {
                    ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Ce document n'existe pas", Enumerations.PopupImage.Error);
                }
              
            }
        }
    }
}