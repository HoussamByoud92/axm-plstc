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
using Xceed.Pdf.Layout;

namespace InternalPortal
{
    public partial class Collaborateur : System.Web.UI.Page
    {       
        public readonly string EntityRoot = ConfigurationManager.AppSettings["EntityRoot"];

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PopulateGridCollaborateur();
                    PopulateDDLEntitie();                
                    PopulateDDLModEntitie();      
                    

                    PopulateDDLRole();
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
                ((MasterPage)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        #region Handlers

        protected void PopulateDDLRole()
        {
            using (var s = new DataAccessClass())
            {
                var liste = s.GetAllRoles();                

                ListRole.DataSource = liste;
                ListRole.DataBind();

                ListBoxRoleMod.DataSource = liste;
                ListBoxRoleMod.DataBind();
            }
        }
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
                 
                    newCollaborateur.Password = TextBox_Password.Text.HashWithMd5();
                  
                    int IdEntitie;
                    if (!int.TryParse(DDLEntitie_Ajout.SelectedValue, out IdEntitie)) throw new ArgumentException("IdEntitie", "Couldn't parse the element !");
                    if (IdEntitie > 0) newCollaborateur.CodeDelegation = IdEntitie;

                   newCollaborateur.IsActive = CheckBoxActif.Checked;

                    //foreach (ListItem element in ListRole.Items)
                    //{
                    //    if (element.Selected)
                    //    {
                    //        var Sous = service.GetRoleById(int.Parse(element.Value));
                    //        newCollaborateur.Roles.Add(Sous);
                    //    }
                    //}

                    var SuitesIds = ListRole.Items.Cast<ListItem>().Where(li => li.Selected).Select(p => int.Parse(p.Value)).ToList();                 
                    foreach (var obj in SuitesIds)
                    {
                        var Sous = service.GetRoleById(obj);
                        newCollaborateur.Roles.Add(Sous);
                    }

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
                DDLModEntitie.SelectedIndex = 0;
                TextBox_ModEmail.Text = string.Empty;
             
                TextBox_ModLogin.Text = string.Empty;
                TextBox_ModPW.Text = string.Empty;
                TextBox_ConfermerModPassword.Text = string.Empty;
                CheckBoxActifMod.Checked = false;             
            
                #endregion

                var IdCollaborateur = (sender as LinkButton).CommandArgument;
                ViewState["id"] = null;
                ViewState["id"] = IdCollaborateur;
                int idCollaborateur;
                if (!int.TryParse(IdCollaborateur, out idCollaborateur)) throw new ArgumentException("IdCollaborateur", "Couldn't parse the element !");
                using (var service = new DataAccessClass())
                {
                    var collaborateur = service.GetUserById(idCollaborateur);
                    TextBox_ModNom.Text = collaborateur.Name.Trim();
                  
                    if (!string.IsNullOrWhiteSpace(collaborateur.CodeDelegation.ToString())) DDLModEntitie.SelectedValue = collaborateur.CodeDelegation.ToString();
                    else DDLModEntitie.SelectedIndex = 0;
                    TextBox_ModEmail.Text = collaborateur.Email.Trim();                 
                    TextBox_ModLogin.Text = collaborateur.Login;
                  
                     CheckBoxActifMod.Checked = collaborateur.IsActive;

                    var Roles = collaborateur.Roles;
                    ListBoxRoleMod.ClearSelection();
                    for (int i = 0; i <= ListBoxRoleMod.Items.Count - 1; i++)
                    {
                        foreach (var rol in Roles)
                        {
                            if (rol.ID == int.Parse(ListBoxRoleMod.Items[i].Value))
                                ListBoxRoleMod.Items[i].Selected = true;
                        }
                    }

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

                    var Collaborateur = service.GetUserById(id);
                    if (Collaborateur == null) throw new Exception("Couldn't retreive Collaborateur from database");
                    ViewState["ErrorModMessage"] = null;

                    #region Vérifications
                    if (Collaborateur.Login != TextBox_ModLogin.Text)
                    {
                        var existingCollaborateur = service.GetCollaborateurByLogin(TextBox_ModLogin.Text);
                        if (existingCollaborateur != null && existingCollaborateur.ID != Collaborateur.ID)
                        {
                            ViewState["ErrorModMessage"] = HelperClass.GeneralErrorLogin;
                            throw new ObjectNotFoundException("Login éxist!");
                        }
                    }                 
                   
                    #endregion

                    #region Save Update
                    Collaborateur.Name = TextBox_ModNom.Text;
            
                    Collaborateur.Login = TextBox_ModLogin.Text;
              
                    Collaborateur.Email = TextBox_ModEmail.Text;
                    Collaborateur.CodeDelegation = null;
                    if (!string.IsNullOrEmpty(TextBox_ModPW.Text)) Collaborateur.Password = TextBox_ModPW.Text.HashWithMd5();
                 
                    int idEntitie;
                    if (!int.TryParse(DDLModEntitie.SelectedValue, out idEntitie)) throw new ArgumentException("idEntitie", "Couldn't parse the element !");
                    if(idEntitie>0)  Collaborateur.CodeDelegation = idEntitie;
                    Collaborateur.IsActive =CheckBoxActifMod.Checked;

                    Collaborateur.Roles.Clear();

                    //foreach (ListItem element in ListBoxRoleMod.Items)
                    //{
                    //    if (element.Selected)
                    //    {
                    //        var Sous = service.GetRoleById(int.Parse(element.Value));
                    //        Collaborateur.Roles.Add(Sous);   
                    //    }
                    //}
                  
                    var SuitesIds = ListBoxRoleMod.Items.Cast<ListItem>().Where(li => li.Selected).Select(p => int.Parse(p.Value)).ToList();
                    foreach (var obj in SuitesIds)
                    {
                        var Sous = service.GetRoleById(obj);
                        Collaborateur.Roles.Add(Sous);
                    }

                    service.UpCollaborateur(Collaborateur);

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
                PopulateDDLEntitie();
                PopulateDDLModEntitie();
                //PopulateTreeView();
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
                var collaborateurDataTable = service.GetAllUsers();
                GridView_Collaborateur.DataSource = collaborateurDataTable;
                GridView_Collaborateur.DataBind();
            }

            
        }
        private void PopulateDDLEntitie()
        {
            DDLEntitie_Ajout.Items.Clear();
            using (var service = new DataAccessClass())
            {
                var Entitie = service.GetAllEntite();
                DDLEntitie_Ajout.DataSource = Entitie;
                DDLEntitie_Ajout.DataBind();
                DDLEntitie_Ajout.Items.Insert(0, new ListItem("sélectionner une valeur", "-1"));
            }
        }
        private void PopulateDDLModEntitie()
        {
            DDLModEntitie.Items.Clear();
            using (var service = new DataAccessClass())
            {
                var Entitie = service.GetAllEntite();
                DDLModEntitie.DataSource = Entitie;
                DDLModEntitie.DataBind();
                DDLModEntitie.Items.Insert(0, new ListItem("sélectionner une valeur", "-1"));
            }
        }
       
       
        #endregion

         
    }
}