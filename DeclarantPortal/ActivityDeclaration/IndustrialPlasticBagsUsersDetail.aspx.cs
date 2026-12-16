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
using System.Globalization;
using System.Threading;
using System.Reflection;
using System.Resources;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class IndustrialPlasticBagsUsersDetail : System.Web.UI.Page
    {
        private int? resolvedDeclarationId;

        protected override void OnPreInit(EventArgs e)
        {
            if (ConnectedUser == null) throw new System.Web.HttpException(403, "Acces refuse.");
            Guid publicId;
            if (!Guid.TryParseExact(Request.QueryString["Id"], "D", out publicId) || publicId == Guid.Empty)
                throw new System.Web.HttpException(404, "Ressource introuvable.");
            using (var db = new DataAccessClass())
                resolvedDeclarationId = db.ResolveOwnedPublicId(publicId, ConnectedUser.Id, true);
            if (!resolvedDeclarationId.HasValue) throw new System.Web.HttpException(404, "Ressource introuvable.");
            int id = resolvedDeclarationId.Value;
            using (var u = new UtilitiesClass())
            {
                var resource = u.GetBagConsumerById(id);
                if (resource == null || resource.CodeDeclarant != ConnectedUser.Id)
                    throw new System.Web.HttpException(404, "Ressource introuvable.");
            }
            base.OnPreInit(e);
        }

        public int? CurrentDeclarationId
        {
            get
            {
                return resolvedDeclarationId;
            }
        }

        public bool? ForUpdate
        {
            get
            {
                if (Request.QueryString["ForUpdate"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForUpdate"])
                                                             || !bool.TryParse(Request.QueryString["ForUpdate"], out var _bool)) return null;
                return _bool;
            }
        }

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

                    if (consumer.CodeDeclarant != ConnectedUser.Id)
                        Response.Redirect("~/UnauthorizedAction.aspx", true);
                   
                    //-----------------y 21042024
                    RefreshActivitesDeclarantes();
                    //consumer.ActivitesDeclarantes.ToList().ForEach(p =>
                    //    {
                    //        CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                    //    });
                    

                    DeclarationLegalInformationsForPBUsers.ForEdit = true;
                    DeclarationLegalInformationsForPBUsers.CurrentLegalInformation = consumer;
                   // TextBox_PrimaryActivityOfCompany.Text = consumer.FormesJuridique?.ArabicName;
                    TextBox_SecondaryActivityOfCompany.Text = consumer.SecondaryActivityOfCompany;
                    DocumentsV2.DocumentsViewState = consumer.Documents.ToList();
                    DocumentsV2.ForConsumer = true;


                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value) && ForUpdate.HasValue && ForUpdate.Value)
                    //{
                    //    //// chk_consignes.Text = value;
                    //    // //chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}


                }
                if (ForUpdate.HasValue && ForUpdate.Value)
                {
                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {
                        ThirdA.InnerText = "تعديل";
                    }
                    else
                    {
                        ThirdA.InnerText = "Modification";
                    }
                    div_UpdateButton.Visible = true;
                }
                if (ForView.HasValue && ForView.Value)
                {
                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {
                        ThirdA.InnerText = "تفاصيل";
                    }
                    else
                    {
                        ThirdA.InnerText = "Détails";
                    }
                }
                   
                
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                //CheckBoxList_ActivitesDeclarantes.Items.Clear();
                //CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantes();
                //CheckBoxList_ActivitesDeclarantes.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName";
                //CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                //CheckBoxList_ActivitesDeclarantes.DataBind();
            }

          
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (IsPostBack || !ForView.HasValue || !ForView.Value)
                {
                    PopulateConsigne();
                    return;
                }
                else
                { 
                DeclarationLegalInformationsForPBUsers.ForView = true;
                DocumentsV2.ForView = true;
           //     CheckBoxList_ActivitesDeclarantes.Enabled=false;
                TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                //  //chk_consignes.Visible = false;
                // chk_infos.Visible = false;
                    PopulateConsigne();

                }

                //---------------30052024
                Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                var ci = Thread.CurrentThread.CurrentCulture;
                DocumentsV2.LoadString(rm, ci, Master.Language);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_SaveActivityDeclaration_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
          //      if (!Page.IsValid) return;
                using (var tr = new TransactionScope())
                {
                    using (var u = new UtilitiesClass())
                    {
                        var bagConsumer = u.GetBagConsumerById(CurrentDeclarationId.Value);
                        if (bagConsumer == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        var legalInformation = DeclarationLegalInformationsForPBUsers.getDeclarationFromUserControl();
                        legalInformation.CodeDeclarant = bagConsumer.CodeDeclarant;
                        //legalInformation.StoresPBagConsumers = AddStore.CurrentPBagConsumer.StoresPBagConsumers;

                        PropertyCopier<PBagConsumer, PBagConsumer>.Copy(legalInformation, bagConsumer);
                        //  bagConsumer.PrimaryActivityOfCompany = TextBox_PrimaryActivityOfCompany.Text.Trim();

                        // y 20042024
                        //bagConsumer.ActivitesDeclarantes.Clear();
                        //foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        //{
                        //    if (item.Selected)
                        //    {
                        //        var IdActivitesDeclarantes = int.Parse(item.Value);
                        //        var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                        //        bagConsumer.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                        //    }
                        //}

                        bagConsumer.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;

                        var documents = DocumentsV2.DocumentsViewState;

                        var documentsToDelete = bagConsumer.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();

                        var documentsToAdd = documents.Where(a => a.ID == 0).ToList();

                        if (documentsToDelete != null && documentsToDelete.Count > 0)
                        {
                            documentsToDelete.ForEach(x => bagConsumer.Documents.Remove(x));
                            u.RemoveDocuments(documentsToDelete);
                        }
                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                        documentsToAdd.ForEach(x =>
                        {
                            var pathOnServer = documentsRepositoryPath;
                            pathOnServer += Guid.NewGuid();
                            System.IO.Directory.CreateDirectory(pathOnServer);
                            pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                            File.Move(x.PathOnServer, pathOnServer);
                            x.PathOnServer = pathOnServer;
                            bagConsumer.Documents.Add(x);
                        });


                        u.UpdatePBagConsumer(bagConsumer);

                    }
                    tr.Complete();
                }
                 ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");
                //Response.Redirect("~/Accueil.aspx", true);
            }
         
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveActivityDeclaration_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void LinkButton_Cancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("~/Accueil.aspx", true);
                Response.End();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Cancel_Click", ex);
                ((MasterPage2)this.Page.Master)?.ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_infos.Checked  /* && chk_consignes.Checked */)
                LinkButton_SaveActivityDeclaration.Enabled = true;
            else
                LinkButton_SaveActivityDeclaration.Enabled = false;

            updatePanel_Actions.Update();
        }
        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            if (/* chk_consignes.Checked && */  chk_infos.Checked)
                LinkButton_SaveActivityDeclaration.Enabled = true;
            else
                LinkButton_SaveActivityDeclaration.Enabled = false;

            updatePanel_Actions.Update();
        }

        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
                //// chk_consignes.Text = value;
                // //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
            }
        }

    }
}