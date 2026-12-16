using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Helpers;
using Utilities;
using DataAccess;
using System.Transactions;
using System.Configuration;
using System.IO;

namespace InternalPortal.ActivityDeclaration
{
    public partial class IndustrialPlasticBagsUsersDetail : System.Web.UI.Page
    {
        protected override void OnPreInit(EventArgs e)
        {
            var user = Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
            if (user == null || !user.IsActive || !user.Roles.Any(r => r.ID == HelperClass.CadreDsasd))
                throw new System.Web.HttpException(403, "Acces refuse.");
            int id;
            if (!Int32.TryParse(Request.QueryString["Id"], out id) || id <= 0)
                throw new System.Web.HttpException(404, "Ressource introuvable.");
            base.OnPreInit(e);
        }

        public int? CurrentDeclarationId
        {
            get
            {
                if (Request.QueryString["Id"] == null || string.IsNullOrWhiteSpace(Request.QueryString["Id"])) return null;
                return int.Parse(Request.QueryString["Id"]);
            }
        }

        //public bool? ForUpdate
        //{
        //    get
        //    {
        //        if (Request.QueryString["ForUpdate"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForUpdate"])
        //                                                     || !bool.TryParse(Request.QueryString["ForUpdate"], out var _bool)) return null;
        //        return _bool;
        //    }
        //}

        public bool? ForView
        {
            get
            {
                if (Request.QueryString["ForView"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForView"])
                                                           || !bool.TryParse(Request.QueryString["ForView"], out var _bool)) return null;
                return _bool;
            }
        }

        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (IsPostBack) return;
                if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                using (var u = new UtilitiesClass())
                {
                    var consumer = u.GetBagConsumerById(CurrentDeclarationId.Value);
                    if (consumer == null) throw new Exception("No declaration with the supplied id was found in database !!");

                    DeclarationLegalInformationsForPBUsers.ForEdit = true;
                    DeclarationLegalInformationsForPBUsers.CurrentLegalInformation = consumer;
                    TextBox_PrimaryActivityOfCompany.Text = consumer.FormesJuridique?.ArabicName;
                    TextBox_SecondaryActivityOfCompany.Text = consumer.SecondaryActivityOfCompany;
                    DocumentsV2.DocumentsViewState = consumer.Documents.ToList();
                    DocumentsV2.ForConsumer = true;


                }

                ThirdA.InnerText = "Détails";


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
                if (IsPostBack) return;
                DeclarationLegalInformationsForPBUsers.ForView = true;
                DocumentsV2.ForView = true;
                TextBox_PrimaryActivityOfCompany.ReadOnly = true;
                TextBox_SecondaryActivityOfCompany.ReadOnly = true;
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }


    }
}