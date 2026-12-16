using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Utilities;
using DataAccess;
using Helpers;
using Utilities.WorkflowServiceReference;
using System.Transactions;
using System.IO;
using System.Configuration;
using DeclarantPortal.UserControls;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;

namespace DeclarantPortal.ActivityDeclaration
{
    public partial class ImportersDistributorsOfPlasticRmDetail : System.Web.UI.Page
    {
        ResourceManager rm;
        CultureInfo ci;
        private int? resolvedDeclarationId;

        protected override void OnPreInit(EventArgs e)
        {
            if (ConnectedUser == null) throw new System.Web.HttpException(403, "Acces refuse.");
            Guid publicId;
            if (!Guid.TryParseExact(Request.QueryString["Id"], "D", out publicId) || publicId == Guid.Empty)
                throw new System.Web.HttpException(404, "Ressource introuvable.");
            using (var db = new DataAccessClass())
                resolvedDeclarationId = db.ResolveOwnedPublicId(publicId, ConnectedUser.Id, false);
            if (!resolvedDeclarationId.HasValue) throw new System.Web.HttpException(404, "Ressource introuvable.");
            int id = resolvedDeclarationId.Value;
            using (var u = new UtilitiesClass())
            {
                var resource = u.GetOperatorByIdY(id);
                if (resource == null || resource.CodeDeclarant != ConnectedUser.Id || resource.CodeOperatorType != (int)Enumerations.OperatorTypes.RawMaterialDistributors)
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
                                                             || !bool.TryParse(Request.QueryString["ForUpdate"], out var @bool)) return null;
                return @bool;
            }
        }

        public bool? ForView
        {
            get
            {
                if (Request.QueryString["ForView"] == null || string.IsNullOrWhiteSpace(Request.QueryString["ForView"])
                                                           || !bool.TryParse(Request.QueryString["ForView"], out var @bool)) return null;
                return @bool;
            }
        }

        public Declarant ConnectedUser
        {
            get => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as Declarant;
            set => Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        }

        public List<Store> ViewStateStores
        {
            get
            {
                if (ViewState["Stores"] == null) ViewState["Stores"] = new List<Store>();
                return ViewState["Stores"] as List<Store>;
            }
            set => ViewState["Stores"] = value;
        }

        protected void Page_PreInit(object sender, EventArgs e)
        {
            try
            {
                Master.OnLanguageChange_Master += new EventHandler(OnLanguageChange_Child);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }
        protected void Page_Init(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    DocumentsV2.CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors;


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



                    if (ForUpdate.HasValue && ForUpdate.Value || ForView.HasValue && ForView.Value)
                    {
                        liTraitement.Visible = false;
                        tab_1_1_1.Visible = false;
                        var id = "tab_1_1_2";

                        SecondA.InnerText = "Recherche";
                        SecondA.Attributes.Add("href", "../Search.aspx");

                        ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), Guid.NewGuid().ToString(), "activateTab('" + id + "');", true);
                    }

                    //var value = HelperClass.getConsignesGenerales();
                    //if (!string.IsNullOrEmpty(value) && ForUpdate.HasValue && ForUpdate.Value)
                    //{
                    //    //// chk_consignes.Text = value;
                    //    // //chk_consignes.Visible = true;
                    //    LinkButton_SaveActivityDeclaration.Enabled = false;
                    //}
                    //----------------youssef
                    ResourceManager rm;
                    CultureInfo ci;
                    Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                    rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                    ci = Thread.CurrentThread.CurrentCulture;
                    DeclarationLegalInformations.LoadString(rm, ci, Master.Language);
                }

                DeclarationLegalInformations.HideFactories();
                DeclarationLegalInformations.ShowStores();

                DeclarationLegalInformations.GetAddedStoreFromLegalInformations_UC += new DeclarationLegalInformations.addedStoreControlDelegate(GetAddedStoreFromDeclaration_UC);
                DeclarationLegalInformations.GetUpdatedStoreFromLegalInformations_UC += new DeclarationLegalInformations.updatedStoreControlDelegate(GetUpdatedStoreFromDeclaration_UC);
                DeclarationLegalInformations.GetDeletedStoreFromLegalInformations_UC += new DeclarationLegalInformations.deletedStoreControlDelegate(GetDeletedStoreFromDeclaration_UC);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Init", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadString(Master.Language);

                    var lang1 = Master.Language.Split('-');
                    if (lang1[0] == "ar")
                    {
                        ulBreadcrumb.Style.Add("direction", "rtl");
                        ulBreadcrumb.Style.Add("float", "right");
                        captioFr.Visible = false;
                        captioAr.Visible = true;
                    }
                    else
                    {
                        ulBreadcrumb.Style.Add("direction", "");
                        ulBreadcrumb.Style.Add("float", "");
                        captioFr.Visible = true;
                        captioAr.Visible = false;
                    }

                    if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
                    using (var u = new UtilitiesClass())
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                        if (@operator.CodeDeclarant != ConnectedUser.Id)
                            Response.Redirect("~/UnauthorizedAction.aspx", true);

                        // youssef 20042024 
                        RefreshActivitesDeclarantes();
                        //----------------------

                        DeclarationLegalInformations.ForEdit = true;
                        DeclarationLegalInformations.CurrentLegalInformation = @operator.LegalInformation;
                        if ((!ForUpdate.HasValue || !ForUpdate.Value) && (!ForView.HasValue || !ForView.Value))

                            // youssef 20042024 
                            if (Request["Save"] != null)
                            {
                                AfficheCommentaire.Visible = false;
                                LinkButton_SaveData.Visible = true;
                            }
                            else
                            {
                                ReturnReason.InnerText = u.GetComment(@operator.InstanceId.ToString(), "Correction");
                            }
                        //    TextBox_PrimaryActivityOfCompany.Text = @operator.CompanyActivity.PrimaryActivityOfCompany;



                        TextBox_SecondaryActivityOfCompany.Text = @operator.CompanyActivity.SecondaryActivityOfCompany;
                        DocumentsV2.DocumentsViewState = @operator.Documents.ToList();

                        @operator.LegalInformation.Stores.ToList().ForEach(x =>
                           ViewStateStores.Add(new Store
                           {
                               Uiid = x.Id,
                               Name = x.Name,
                               Headquarters = x.Headquarters,
                               isPrincipal = x.isPrincipal,
                               Longitude = x.Longitude,
                               Latitude = x.Latitude,
                               CodeRegion = x.CodeRegion,
                               CodeProvince = x.CodeProvince,
                               CodeCommune = x.CodeCommune,
                               Region = x.Region,
                               Province = x.Province,
                               Commune = x.Commune
                           })
                       );

                    }


                    if (ForView.HasValue && ForView.Value)
                    {
                        DeclarationLegalInformations.ForView = true;
                        DocumentsV2.ForView = true;
                        CheckBoxList_ActivitesDeclarantes.EnableViewState = false;
                        TextBox_SecondaryActivityOfCompany.ReadOnly = true;
                      //  //  //chk_consignes.Visible = false;
                        // chk_infos.Visible = false;
                    }

                    //      if (ThirdA.InnerText.Equals("Correction") && !ForView.HasValue && !ForUpdate.HasValue)
                    if (Literal3.Text.Equals("Correction") && !ForView.HasValue && !ForUpdate.HasValue)
                    {
                        DeclarationLegalInformations.ForCorrection = true;
                    }

                    //---------------30052024
                    Thread.CurrentThread.CurrentCulture = new CultureInfo(Master.Language);
                    var rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
                    var ci = Thread.CurrentThread.CurrentCulture;
                    DocumentsV2.LoadString(rm, ci, Master.Language);
                   
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle,
                    HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        public void RefreshActivitesDeclarantes()
        {
            using (var u = new UtilitiesClass())
            {
                CheckBoxList_ActivitesDeclarantes.Items.Clear();
                CheckBoxList_ActivitesDeclarantes.DataSource = u.GetActivitesDeclarantesByIdOperatorTypes(2);
                CheckBoxList_ActivitesDeclarantes.DataTextField = (Master.Language == "fr-FR") ? "Name" : "ArabicName";
                CheckBoxList_ActivitesDeclarantes.DataValueField = "Id";
                CheckBoxList_ActivitesDeclarantes.DataBind();
            }

            if (!CurrentDeclarationId.HasValue) throw new Exception("No Code Declaration was found in URL !");
            try
            {
                using (var u = new UtilitiesClass())
                {
                    var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                    if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                    @operator.ActivitesDeclarantes.ToList().ForEach(p =>
                    {
                    
                        if(CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString())!=null) CheckBoxList_ActivitesDeclarantes.Items.FindByValue(p.Id.ToString()).Selected = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "RefreshActivitesDeclarantes", ex);

            }
        }
        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                if (!Page.IsValid) return;

                using (var u = new UtilitiesClass())
                {                   
                   
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                        // y 20042024
                        @operator.ActivitesDeclarantes.Clear();
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }

                        var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();

                    //-------------------- verifier les deux dates
                    if (legalInformation.CreationDateCompany > DateTime.Now)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ الإحداث أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de création doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    if (legalInformation.DateOfStartActivity > DateTime.Now)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ بداية النشاط المزاول أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de début de l'activité doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    if (legalInformation.Stores.Count == 0)
                    {
                        var lang1 = Master.Language.Split('-');
                        if (lang1[0] == "ar")
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "المرجو اضافة مخزن على الاقل", Enumerations.PopupImage.Error);
                        }
                        else
                        {
                            ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Veuillez ajouter au moins un dépôt", Enumerations.PopupImage.Error);
                        }
                        return;
                    }

                    var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                        PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);

                        var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                    u.UpdateLegalInformation(dbLegalInformation);


                    var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);

                
                    
                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                        var documents = DocumentsV2.DocumentsViewState;
                        var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                        var documentsToAdd = documents.Where(a => a.ID == 0).ToList();
                        documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
                        u.RemoveDocuments(documentsToDelete);
                        documentsToAdd.ForEach(x =>
                        {
                            var pathOnServer = documentsRepositoryPath;
                            pathOnServer += Guid.NewGuid();
                            System.IO.Directory.CreateDirectory(pathOnServer);
                            pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);

                            File.Move(x.PathOnServer, pathOnServer);
                            x.PathOnServer = pathOnServer;
                            @operator.Documents.Add(x);
                        });

                        var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                        if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                        companyActivity.PrimaryActivityOfCompany = "";// TextBox_PrimaryActivityOfCompany.Text.Trim();
                        companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;

                        u.UpdateCompanyActivity(companyActivity);
                   
                        if (Request["Save"] != null)
                        {
                          
                            u.UpdateOperator(@operator);
                            var ap = new ActionParams
                            {
                                IdProcess = @operator.InstanceId.ToString(),
                                ActionName = "Validation",
                                Comment = TextBox_Comment.Text,
                                MeteData = new Dictionary<string, object> { }
                            };

                            var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                            if (engineResult == null) throw new Exception("No result was sent by the engine");                                                     
                          
                            var  receiptPath = GenerateDocuments.GenerateReceipt(@operator, Enumerations.OperatorTypes.RawMaterialDistributors);
                            var bytes = System.IO.File.ReadAllBytes(receiptPath);

                            try
                            {
                                u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialDistributors, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                                new EmailingClass().SendNotification_DemandeReceived(ConnectedUser.FullName, ConnectedUser.Email, bytes);
                            }
                            catch (Exception exMail)
                            {
                                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                            }

                            Session[Enumerations.SessionKeywords.ReceiptPathToDownload.ToString()] = receiptPath;

                            ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessageDemand,
                                Helpers.Enumerations.PopupImage.Success, "OK", "/../Accueil.aspx");

                        }
                        else
                        {
                            @operator.CIReceiptDate = DateTime.Now;
                            u.UpdateOperator(@operator);

                            var ap = new ActionParams
                            {
                                IdProcess = @operator.InstanceId.ToString(),
                                ActionName = "ValidateCorrection",
                                Comment = TextBox_Comment.Text,
                                MeteData = new Dictionary<string, object> { }
                            };
                            var engineResult = u.DoActionByActionName(ConnectedUser.Id.ToString(), ap);
                            if (engineResult == null) throw new Exception("No result was sent by the engine");                                                      
                            try
                            {
                                u.SendNotificationModificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialDistributors, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                            }
                            catch (Exception exMail)
                            {
                                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                            }
                            Response.Redirect("~/Accueil.aspx", false);
                        }    
                }               
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void LinkButton_SaveActivityDeclaration_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ActivityDeclarationValidate");
                //     if (!Page.IsValid) return;
                using (var u = new UtilitiesClass())
                {
                    using (var tr = new TransactionScope())
                    {
                        var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();
                        //-------------------- verifier les deux dates
                        if (legalInformation.CreationDateCompany > DateTime.Now)
                        {
                            var lang1 = Master.Language.Split('-');
                            if (lang1[0] == "ar")
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ الإحداث أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                            }
                            else
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de création doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                            }
                            return;
                        }

                        if (legalInformation.DateOfStartActivity > DateTime.Now)
                        {
                            var lang1 = Master.Language.Split('-');
                            if (lang1[0] == "ar")
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "يجب أن يكون تاريخ بداية النشاط المزاول أصغر من تاريخ اليوم", Enumerations.PopupImage.Error);
                            }
                            else
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "La date de début de l'activité doit être inférieure à la date d'aujourd'hui", Enumerations.PopupImage.Error);
                            }
                            return;
                        }

                        if (legalInformation.Stores.Count == 0)
                        {
                            var lang1 = Master.Language.Split('-');
                            if (lang1[0] == "ar")
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "المرجو اضافة مخزن على الاقل", Enumerations.PopupImage.Error);
                            }
                            else
                            {
                                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, "Veuillez ajouter au moins un dépôt", Enumerations.PopupImage.Error);
                            }
                            return;
                        }

                        var currentVersionOperator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (currentVersionOperator == null) throw new Exception("No declaration with the supplied id was found in database !!");

                        var newOperator = new Operator
                        {
                            CodeOperatorType = (int)Enumerations.OperatorTypes.RawMaterialDistributors,
                            CodeDeclarant = ConnectedUser.Id,
                            CreatedDate = DateTime.Now,
                            Version = currentVersionOperator.Version + 1,
                            CodePreviousVersion = currentVersionOperator.Id
                        };

                        // y 20042024
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                newOperator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }
                     
                        var classificationDemande = DeclarationLegalInformations.GetClassificationDemande(out string motifdemande);

                        newOperator.LegalInformation = legalInformation;
                        newOperator.CodeClassificationDemande = classificationDemande.Id;
                        newOperator.MotifDemande = motifdemande;

                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;

                        var documents = DocumentsV2.DocumentsViewState;

                        documents.ForEach(x =>
                        {
                            if (x.DocumentType?.Name != null && !x.DocumentType.Name.ToLower().Equals("attestation de declaration"))
                            {
                                if (x.ID == 0)
                                {
                                    var pathOnServer = documentsRepositoryPath;
                                    pathOnServer += Guid.NewGuid();
                                    System.IO.Directory.CreateDirectory(pathOnServer);
                                    pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);
                                    File.Move(x.PathOnServer, pathOnServer);
                                    x.PathOnServer = pathOnServer;
                                }
                                newOperator.Documents.Add(new Document
                                {
                                    CodeDocumentType = x.CodeDocumentType,
                                    CreatedDate = x.CreatedDate,
                                    Name = x.Name,
                                    PathOnServer = x.PathOnServer,
                                    IsConforme = x.IsConforme
                                });
                            }
                        }
                        );

                        newOperator.CompanyActivity = new CompanyActivity
                        {
                            PrimaryActivityOfCompany = "",// TextBox_PrimaryActivityOfCompany.Text.Trim(),
                            SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null
                        };

                        Guid instanceId;
                        using (var xu = new ExternalAccessClass())
                            instanceId = xu.StartWorkflowValidationDeclaration(ConnectedUser.FullName, "", "", ConnectedUser.Id.ToString());
                        if (instanceId == null) throw new Exception("Workflow can't be started !!");
                        newOperator.InstanceId = instanceId;

                        u.AddOperator(newOperator);

                        currentVersionOperator.IsRemplaced = true;
                        u.UpdateOperator(currentVersionOperator);

                        if (!currentVersionOperator.IsCompanyDeclarationValidated)
                        {
                            var ap = new ActionParams
                            {
                                IdProcess = currentVersionOperator.InstanceId.ToString(),
                                ActionName = "CloseForReplacement",
                                Comment = "",
                                IsSuperUser = true,
                                MeteData = new Dictionary<string, object> { }
                            };

                            u.DoActionByActionName("System", ap);
                        }

                       

                        try
                        {
                            u.SendNotificationRequiresValidation(ConnectedUser.FullName, Enumerations.OperatorTypes.RawMaterialDistributors, legalInformation.CompanyName, legalInformation.UnifiedIdentificationNumberOfCompany);
                        }
                        catch (Exception exMail)
                        {
                            Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Send Notification Exception", exMail);
                        }

                        tr.Complete();
                    }
                }
                  ((MasterPage2)this.Page.Master).ShowRedirectionPopup(HelperClass.GeneralSuccessMessageTitle, HelperClass.GeneralSuccessMessage,
                    Helpers.Enumerations.PopupImage.Success, "OK", "/../Search.aspx");
                //Response.Redirect("~/Search.aspx", true);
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
                Response.Redirect("~/Search.aspx", true);
                Response.End();
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Cancel_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void chk_infos_CheckedChanged(object sender, EventArgs e)
        {
            //if (chk_infos.Checked /* /* && chk_consignes.Checked */*/)
            //    LinkButton_Validate.Enabled = true;
            //else
            //    LinkButton_Validate.Enabled = false;

            //updatePaneLinkButton_Validate.Update();

            if (ForUpdate.HasValue && ForUpdate.Value)
            {
                if (chk_infos.Checked  /* && chk_consignes.Checked */)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if ( /* chk_consignes.Checked && */ chk_infos.Checked)
                    LinkButton_Validate.Enabled = true;
                else
                    LinkButton_Validate.Enabled = false;

                updatePaneLinkButton_Validate.Update();
            }
        }
        protected void chk_consignes_CheckedChanged(object sender, EventArgs e)
        {
            //if (/* /* chk_consignes.Checked && */ */ chk_infos.Checked)
            //    LinkButton_SaveActivityDeclaration.Enabled = true;
            //else
            //    LinkButton_SaveActivityDeclaration.Enabled = false;

            //updatePanel_Actions.Update();

            //if (chk_infos.Checked /* /* && chk_consignes.Checked */*/)
            //    LinkButton_Validate.Enabled = true;
            //else
            //    LinkButton_Validate.Enabled = false;

            //updatePaneLinkButton_Validate.Update();
            
            if (ForUpdate.HasValue && ForUpdate.Value)
            {
                if (chk_infos.Checked  /* && chk_consignes.Checked */)
                    LinkButton_SaveActivityDeclaration.Enabled = true;
                else
                    LinkButton_SaveActivityDeclaration.Enabled = false;
                updatePanel_Actions.Update();
            }
            else
            {
                if (/* chk_consignes.Checked && */  chk_infos.Checked)
                    LinkButton_Validate.Enabled = true;
                else
                    LinkButton_Validate.Enabled = false;

                updatePaneLinkButton_Validate.Update();
            }

        }

        #region Stores
        private void GetAddedStoreFromDeclaration_UC(Store store)
        {
            ViewStateStores.Add(store);
        }

        private void GetUpdatedStoreFromDeclaration_UC(Store store)
        {

            ViewStateStores.First(x => x.Uiid == store.Uiid).Uiid = store.Uiid;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Id = store.Id;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Name = store.Name;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Headquarters = store.Headquarters;
            ViewStateStores.First(x => x.Uiid == store.Uiid).isPrincipal = store.isPrincipal;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Latitude = store.Latitude;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Longitude = store.Longitude;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeRegion = store.CodeRegion;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeProvince = store.CodeProvince;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeCommune = store.CodeCommune;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CodeLegalInformation = store.CodeLegalInformation;
            ViewStateStores.First(x => x.Uiid == store.Uiid).CompoundName = store.CompoundName;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Region = store.Region;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Province = store.Province;
            ViewStateStores.First(x => x.Uiid == store.Uiid).Commune = store.Commune;

            ViewStateStores.ToList().OrderBy(x => x.Name);
        }

        private void GetDeletedStoreFromDeclaration_UC(Store store)
        {
            var storeToDelete = ViewStateStores.FirstOrDefault(x => x.Uiid == store.Uiid);
            ViewStateStores.Remove(storeToDelete);
        }
        #endregion


        private void OnLanguageChange_Child(object sender, EventArgs e)
        {
            try
            {
                var DropDownList_Language = Master.FindControl("DropDownList_Language") as DropDownList;
                var lang = DropDownList_Language.SelectedValue;
                Master.Language = lang;
                Master.LoadStringMaster(lang);
                LoadString(lang);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_PreInit", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        private void LoadString(string lang)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);
            rm = new ResourceManager("DeclarantPortal.App_GlobalResources.Lang", Assembly.GetExecutingAssembly());
            ci = Thread.CurrentThread.CurrentCulture;

            h_PageTitle1.InnerText = rm.GetString("h_PageTitle1", ci);
            //hrefAccueil.InnerText = rm.GetString("hrefAccueil", ci);
            //href2.InnerText = rm.GetString("href2", ci);
            //href3.InnerText = rm.GetString("href3", ci);
            //S2.InnerText = rm.GetString("S2", ci);
            //href_tab1.InnerText = rm.GetString("href_tab1", ci);
            //href_tab2.InnerText = rm.GetString("href_tab2", ci);
            //href_tab3.InnerText = rm.GetString("href_tab3", ci);
            //L9.InnerText = rm.GetString("L9", ci);
            //L10.InnerText = rm.GetString("L10", ci);
            //chk_infos.Text = rm.GetString("chk_infos", ci);
            //S_SaveActivityDeclaration.InnerText = rm.GetString("S_SaveActivityDeclaration", ci);
            //S_Cancel.InnerText = rm.GetString("S_Cancel", ci);

            var lang1 = lang.Split('-');
            if (lang1[0] == "ar")
            {
                //ulBreadcrumb.Style.Add("direction", "rtl");
                //ulBreadcrumb.Style.Add("float", "right");
                //i_angle.Attributes.Add("class", "fa fa-angle-left");
                //i_angle2.Attributes.Add("class", "fa fa-angle-left");
                //divCaption.Style.Add("direction", "rtl");
                //divCaption.Style.Add("float", "right");
                //i_icon.Style.Add("float", "right");
                //i_icon.Style.Add("margin-left", "5px");
                //i_icon.Style.Add("margin-right", "0px");
                //L9.Style.Add("direction", "rtl");
                //L9.Style.Add("float", "right");
                //L10.Style.Add("direction", "rtl");
                //L10.Style.Add("float", "right");
            }
            else
            {
                //ulBreadcrumb.Style.Add("direction", "");
                //ulBreadcrumb.Style.Add("float", "");
                //i_angle.Attributes.Add("class", "fa fa-angle-right");
                //i_angle2.Attributes.Add("class", "fa fa-angle-right");
                //divCaption.Style.Add("direction", "");
                //divCaption.Style.Add("float", "");
                //i_icon.Style.Add("float", "");
                //i_icon.Style.Add("margin-left", "");
                //i_icon.Style.Add("margin-right", "");
                //L9.Style.Add("direction", "");
                //L9.Style.Add("float", "");
                //L10.Style.Add("direction", "");
                //L10.Style.Add("float", "");
            }
            DeclarationLegalInformations.LoadString(rm, ci, lang);
            DocumentsV2.LoadString(rm, ci, lang);
            PopulateConsigne();
        }
        private void PopulateConsigne()
        {
            var value = HelperClass.getConsignesGenerales(Master.Language);
            if (!string.IsNullOrEmpty(value))
            {
                //// chk_consignes.Text = value;
          //      // //chk_consignes.Visible = true;
                LinkButton_SaveActivityDeclaration.Enabled = false;
            }
        }

        protected void LinkButton_SaveData_Click(object sender, EventArgs e)
        {
            try
            {           
                using (var u = new UtilitiesClass())
                {                  
                    {
                        var @operator = u.GetOperatorById(CurrentDeclarationId.Value);
                        if (@operator == null) throw new Exception("No declaration with the supplied id was found in database !!");
                                            
                        @operator.ActivitesDeclarantes.Clear();
                        foreach (ListItem item in CheckBoxList_ActivitesDeclarantes.Items)
                        {
                            if (item.Selected)
                            {
                                var IdActivitesDeclarantes = int.Parse(item.Value);
                                var ActivitesDeclarantes = u.GetActivitesDeclarantes().Where(x => x.Id == IdActivitesDeclarantes).FirstOrDefault();
                                @operator.ActivitesDeclarantes.Add(ActivitesDeclarantes);
                            }
                        }

                        var legalInformation = DeclarationLegalInformations.getDeclarationFromUserControl();
                        var dbLegalInformation = u.GetLegalInformationById(@operator.CodeLegalInformations);

                        PropertyCopier<LegalInformation, LegalInformation>.Copy(legalInformation, dbLegalInformation);                        

                        var storesAdd = legalInformation.Stores.Where(x => !dbLegalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (storesAdd.Count > 0) { storesAdd.ToList().ForEach(x => { x.CodeLegalInformation = dbLegalInformation.Id; u.AddStore(x); }); }

                        u.UpdateLegalInformation(dbLegalInformation);

                        var StoresToDelete = dbLegalInformation.Stores.Where(x => !legalInformation.Stores.Select(a => a.Id).Contains(x.Id)).ToList();
                        if (StoresToDelete.Count > 0) u.RemoveStores(StoresToDelete);

                        //if (legalInformation.Store != null)
                        //{
                        //    if (dbLegalInformation.CodeStore.HasValue)
                        //    {
                        //        var store = u.GetStoreById(dbLegalInformation.CodeStore.Value);
                        //        store.Headquarters = legalInformation.Store.Headquarters;
                        //        u.UpdateStore(store);
                        //    }
                        //    else dbLegalInformation.Store = legalInformation.Store;
                        //}
                        //else
                        //{
                        //    if (dbLegalInformation.CodeStore.HasValue)
                        //    {
                        //        dbLegalInformation.CodeStore = null;
                        //        u.RemoveStore(dbLegalInformation.Store.Id);
                        //    }
                        //}

                        //if (legalInformation.Factory != null)
                        //{
                        //    if (dbLegalInformation.CodeFactory.HasValue)
                        //    {
                        //        var factory = u.GetFactoryById(dbLegalInformation.CodeFactory.Value);
                        //        factory.Headquarters = legalInformation.Factory.Headquarters;
                        //        u.UpdateFactory(factory);
                        //    }
                        //    else dbLegalInformation.Factory = legalInformation.Factory;
                        //}
                        //else
                        //{
                        //    if (dbLegalInformation.CodeFactory.HasValue)
                        //    {
                        //        dbLegalInformation.CodeFactory = null;
                        //        u.RemoveFactory(dbLegalInformation.Factory.Id);
                        //    }
                        //}

                                   

                        var documentsRepositoryPath = ConfigurationManager.AppSettings[Enumerations.ConfigKeywords.DocumentsRepositoryPath.ToString()] as string;
                        var documents = DocumentsV2.DocumentsViewState;

                        var documentsToDelete = @operator.Documents.Where(x => !documents.Select(a => a.ID).Contains(x.ID)).ToList();
                        var documentsToAdd = documents.Where(a => a.ID == 0).ToList();

                        documentsToDelete.ForEach(x => @operator.Documents.Remove(x));
                        u.RemoveDocuments(documentsToDelete);

                        documentsToAdd.ForEach(x =>
                        {
                            var pathOnServer = documentsRepositoryPath;
                            pathOnServer += Guid.NewGuid();
                            System.IO.Directory.CreateDirectory(pathOnServer);
                            pathOnServer += @"\" + Path.GetFileName(x.PathOnServer);

                            File.Move(x.PathOnServer, pathOnServer);
                            x.PathOnServer = pathOnServer;
                            @operator.Documents.Add(x);
                        });

                        var companyActivity = u.GetCompanyActivityById(@operator.CodeCompanyActivity.Value);
                        if (companyActivity == null) throw new ArgumentException("No CompanyActivity was found in database with the supplied id !!");

                        companyActivity.PrimaryActivityOfCompany = "";// TextBox_PrimaryActivityOfCompany.Text.Trim();
                        companyActivity.SecondaryActivityOfCompany = !string.IsNullOrWhiteSpace(TextBox_SecondaryActivityOfCompany.Text) ? TextBox_SecondaryActivityOfCompany.Text : null;

                        u.UpdateCompanyActivity(companyActivity);                  
                        u.UpdateOperator(@operator);                                      
                        Response.Redirect("~/Accueil.aspx", false);
                    }
                }

            
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SaveData_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
    }
}