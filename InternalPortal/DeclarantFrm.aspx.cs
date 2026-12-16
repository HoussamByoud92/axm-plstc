using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace InternalPortal
{
    public partial class DeclarantFrm : System.Web.UI.Page
    {       
        public readonly string EntityRoot = ConfigurationManager.AppSettings["EntityRoot"];

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateGridCollaborateur();
                          
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        #region Handlers
        protected void AjouterCollaborator_Click(object sender, EventArgs e)
        {
            try
            {
                ErrorMessage.Visible = false;
                ErrorMessage.Text = string.Empty;
                TextBox_NomAjout.Text = string.Empty;
               
                DDLEntitie_Ajout.SelectedIndex = 0;
                TextBox_EmailAjout.Text = string.Empty;
               
                TextBox_Login.Text = string.Empty;
                TextBox_Password.Text = string.Empty;
                TextBox_ConfermerPassword.Text = string.Empty;

                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupAjouterCollaborator", "$('#popupAjouterCollaborator').modal('show');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "AjouterCollaborator_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void LinkButton_SubmitCollaborateur_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("NewCollaborateur");
                if (!Page.IsValid)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupAjouterCollaborator", "$('#popupAjouterCollaborator').modal('show');", true);
                    return;
                }

                ViewState["ErrorMessage"] = null;
                ErrorMessage.Visible = false;

                using (var service = new DataAccessClass())
                {
                    #region Vérification
                   
                    var existingLoginCollaborateur = service.GetCollaborateurByLogin(TextBox_Login.Text);
                    if (existingLoginCollaborateur != null)
                    {
                        ViewState["ErrorMessage"] = HelperClass.GeneralErrorLogin;
                        throw new ObjectNotFoundException("Login éxist!");
                    }                    
                    #endregion
                }

                #region Save Collaborateur
                using (var service = new DataAccessClass())
                {
                    var newCollaborateur = new User();
                    newCollaborateur.Name = TextBox_NomAjout.Text;
                   
                    newCollaborateur.Login = TextBox_Login.Text;                
              
                    newCollaborateur.Email = TextBox_EmailAjout.Text;
                 
                    newCollaborateur.Password = HelperClass.CreateSH1Hash(TextBox_Password.Text);
                  
                    int IdEntitie;
                    if (!int.TryParse(DDLEntitie_Ajout.SelectedValue, out IdEntitie)) throw new ArgumentException("IdEntitie", "Couldn't parse the element !");
                    if (IdEntitie > 0) newCollaborateur.CodeDelegation = IdEntitie;

                   newCollaborateur.IsActive = CheckBoxActif.Checked;
                 
                    var addCollaborateur = service.AddCollaborateur(newCollaborateur);
                }
                #endregion

                PopulateGridCollaborateur();
       
            }
            catch (ObjectNotFoundException)
            {
                ErrorMessage.Visible = true;
                ErrorMessage.Text = ViewState["ErrorMessage"].ToString();
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupAjouterCollaborator", "$('#popupAjouterCollaborator').modal('show');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_SubmitCollaborateur_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void Button_ModifierCollaborateur_Click(object sender, EventArgs e)
        {
            try
            {
                #region Vider Champs
                ErrorModMessage.Visible = false;
                ErrorModMessage.Text = string.Empty;
                TextBox_ModNom.Text = string.Empty;              
             
                TextBox_ModEmail.Text = string.Empty;
             
           
                CheckBoxActifMod.Checked = false;             
            
                #endregion

                var IdCollaborateur = (sender as LinkButton).CommandArgument;
                ViewState["id"] = null;
                ViewState["id"] = IdCollaborateur;
                int idCollaborateur;
                if (!int.TryParse(IdCollaborateur, out idCollaborateur)) throw new ArgumentException("IdCollaborateur", "Couldn't parse the element !");
                using (var service = new DataAccessClass())
                {
                    var collaborateur = service.GetDeclarantById(idCollaborateur);
                    TextBox_ModNom.Text = collaborateur.FullName;
                    TextBox_ModNom.Enabled = false;


                    TextBox_ModEmail.Text = collaborateur.Email.Trim();
                    TextBox_ModEmail.Enabled = false;
                 
                  
                     CheckBoxActifMod.Checked = collaborateur.IsBlocked.Value;
                       
                                               

                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupModifierCollaborator", "$('#popupModifierCollaborator').modal('show');", true);
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Button_ModifierCollaborateur_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);

            }
        }
        protected void LinkButton_ModCollaborateur_Click_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("ModCollaborateur");
                if (!Page.IsValid)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupModifierCollaborator", "$('#popupModifierCollaborator').modal('show');", true);
                    return;
                }

                using (var service = new DataAccessClass())
                {
                    if (ViewState["id"] == null) throw new Exception("Couldn't retreive the id from viewstate");
                    int id = int.Parse(ViewState["id"].ToString());

                    var Collaborateur = service.GetDeclarantById(id);
                    if (Collaborateur == null) throw new Exception("Couldn't retreive Collaborateur from database");
                    ViewState["ErrorModMessage"] = null;

                   

                    #region Save Update
                  
                    Collaborateur.IsBlocked =CheckBoxActifMod.Checked;
                                     

                    service.Update();

                    PopulateGridCollaborateur();                  
                    ErrorModMessage.Visible = false;
                    ErrorModMessage.Text = string.Empty;
                    #endregion

                   
                }
            }
            catch (ObjectNotFoundException)
            {
                ErrorModMessage.Visible = true;
                ErrorModMessage.Text = ViewState["ErrorModMessage"].ToString();
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupModifierCollaborator", "$('#popupModifierCollaborator').modal('show');", true);

            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_ModCollaborateur_Click_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);


            }

        }
        protected void Button_SupprimerCollaborateur_Click(object sender, EventArgs e)
        {
            try
            {
                var idCollaborateur = (sender as LinkButton).CommandArgument;
                int IdCollaborateur;
                if (!int.TryParse(idCollaborateur, out IdCollaborateur)) throw new ArgumentException("Couldn't parse the element !", "idCollaborateur");
                ViewState["CodeCollaborateur"] = null;
                ViewState["CodeCollaborateur"] = IdCollaborateur;
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupSupprimerCollaborateur", "$('#popupSupprimerCollaborateur').modal('show');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Button_SupprimerCollaborateur_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void LBPremierConfirmerSuppression_Click(object sender, EventArgs e)
        {
            try
            {
                using (var service = new DataAccessClass())
                {
                    if (ViewState["CodeCollaborateur"] == null) throw new Exception("Couldn't get CodeCollaborateur from viewstate");
                    var CodeCollaborateur = int.Parse(ViewState["CodeCollaborateur"].ToString());

                    #region Vérifications
                    var collaborateur = service.GetUserById(CodeCollaborateur);
                    if (collaborateur == null) throw new Exception("Couldn't get Collaborateur from database");
                    #endregion

                    service.RemoveCollaborateur(CodeCollaborateur);

                    ViewState["CodeCollaborateur"] = null;
                    PopulateGridCollaborateur();
                
                }
            }
            catch (ObjectNotFoundException)
            {
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "ModalPopupImpossibleSuppression", "$('#ModalPopupImpossibleSuppression').modal('show');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LBPremierConfirmerSuppression_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }
        protected void Button_refresh_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateGridCollaborateur();               
            
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Button_refresh_Click", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);

            }
        }
       
       
       
   
       
      
        #endregion

        #region Helpers
       
        private void PopulateGridCollaborateur()
        {
            

            using (var service = new DataAccessClass())
            {
                var collaborateurDataTable = service.GetAllDeclarant();
                GridView_Collaborateur.DataSource = collaborateurDataTable;
                GridView_Collaborateur.DataBind();
            }

            
        }
       
       
       
        #endregion

         
    }
}