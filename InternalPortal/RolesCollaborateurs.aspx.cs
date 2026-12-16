using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BackOfficeDFP.Web.Groupes
{
    public partial class RolesCollaborateurs : System.Web.UI.Page
    {
     
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    using (DataAccessClass service = new DataAccessClass())
                    {                        
                        Populite();


                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
            }
        }      
        protected void DDLRoles_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                using (var service = new DataAccessClass())
                {
                    if (DDLRoles.SelectedIndex > 0)
                    {
                        LBCollaborateurDestination.Items.Clear();
                        PopuliteCollaborateur();
                        int IdRole;
                        if (!int.TryParse(DDLRoles.SelectedValue, out IdRole)) throw new ArgumentException("Couldn't parse the selected value!", "IdRole");
                        var listCollaborateursRole = service.GetCollaborateursByIdRole(IdRole).ToList();
                        listCollaborateursRole.ForEach(c =>
                        {
                            LBCollaborateurDestination.Items.Add(new ListItem(c.Name, c.ID.ToString()));
                            LBCollaborateurSource.Items.Remove(new ListItem(c.Name, c.ID.ToString()));
                        });

                        if (LBCollaborateurSource.Items.Count > 0)
                            lbLeft.Enabled = true;
                        else
                            lbLeft.Enabled = false;

                        if (LBCollaborateurDestination.Items.Count > 0)
                            lbRight.Enabled = true;
                        else
                            lbRight.Enabled = false;
                    }
                    else
                    {
                        List<ListItem> RolesAenlever = new List<ListItem>();
                        if (LBCollaborateurDestination.Items.Count > 0)
                        {
                            foreach (ListItem li in LBCollaborateurDestination.Items)
                            {
                                LBCollaborateurSource.Items.Add(new ListItem(li.Text, li.Value));
                                RolesAenlever.Add(li);
                            }
                            foreach (ListItem li in RolesAenlever)
                                LBCollaborateurDestination.Items.Remove(li);
                        }
                        lbLeft.Enabled = false;
                        lbRight.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "DDLRoles_SelectedIndexChanged", ex);

            }
        }

        protected void BtEnregistrerUserRole_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsValid)
                {
                    return;
                }
                using (var service = new DataAccessClass())
                {
                    int IdRole;
                    if (!int.TryParse(DDLRoles.SelectedValue, out IdRole)) throw new ArgumentException("Couldn't parse the selected value!", "IdRole");
                    string selectedRole = DDLRoles.SelectedItem.Text;
                    List<int> collabosIds = LBCollaborateurDestination.Items.Cast<ListItem>().Select(o => int.Parse(o.Value)).ToList();
                  

                    service.SetRoleCollabos(IdRole, collabosIds);
            

                    DDLRoles.SelectedIndex = 0;
                    PopuliteCollaborateur();
                    LBCollaborateurDestination.Items.Clear();
                 }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "BtEnregistrerUserRole_Click", ex);
           
            }

        }

        protected void lbLeft_Click(object sender, EventArgs e)
        {
            try
            {
                if (LBCollaborateurSource.SelectedIndex > -1)
                {
                    LBCollaborateurDestination.Items.Add(new ListItem(LBCollaborateurSource.SelectedItem.Text, LBCollaborateurSource.SelectedItem.Value));

                    LBCollaborateurSource.Items.Remove(LBCollaborateurSource.SelectedItem);


                    if (LBCollaborateurSource.Items.Count > 0)
                        lbLeft.Enabled = true;
                    else
                        lbLeft.Enabled = false;

                    if (LBCollaborateurDestination.Items.Count > 0)
                        lbRight.Enabled = true;
                    else
                        lbRight.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);
       }
        }

        protected void lbRight_Click(object sender, EventArgs e)
        {
            try
            {
                if (LBCollaborateurDestination.SelectedIndex > -1)
                {
                    LBCollaborateurSource.Items.Add(new ListItem(LBCollaborateurDestination.SelectedItem.Text, LBCollaborateurDestination.SelectedItem.Value));

                    LBCollaborateurDestination.Items.Remove(LBCollaborateurDestination.SelectedItem);

                    if (LBCollaborateurSource.Items.Count > 0)
                        lbLeft.Enabled = true;
                    else
                        lbLeft.Enabled = false;

                    if (LBCollaborateurDestination.Items.Count > 0)
                        lbRight.Enabled = true;
                    else
                        lbRight.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "Page_Load", ex);

            }
        }

        protected void LinkButton_Submit_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("New");
                if (!Page.IsValid)
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupAjouter", "$('#popupAjouter').modal('show');", true);
                    return;
                }

                AddNew();

               

            }
            catch (ObjectNotFoundException)
            {
                ErrorMessage.Visible = true;
                ErrorMessage.Text = "Nom éxist déja.";
                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "popupAjouter", "$('#popupAjouter').modal('show');", true);
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Submit_Click", ex);
            }
        }
        private void AddNew()
        {
           

          

        }



        private void Populite()
        {
            using (var service = new DataAccessClass())
            {
                DDLRoles.Items.Clear();             
                DDLRoles.DataSource = service.GetAllRoles()
                .Select(o => new
                {
                    o.ID,
                    o.Name
                }).OrderBy(u => u.Name).ToList();
                DDLRoles.DataTextField = "Name";
                DDLRoles.DataValueField = "ID";
                DDLRoles.DataBind();
                DDLRoles.Items.Insert(0, new ListItem("sélectionner un rôle", "-1"));

                PopuliteCollaborateur();

                lbLeft.Enabled = false;
                lbRight.Enabled = false;

            }
        }

        private void PopuliteCollaborateur()
        {
            using (var service = new DataAccessClass())
            {
                var Collaborateurs = service.GetAllUsers().ToList().OrderBy(n => n.Name).ToList();
                LBCollaborateurSource.DataSource = Collaborateurs;
                LBCollaborateurSource.DataTextField = "Name";
                LBCollaborateurSource.DataValueField = "ID";
                LBCollaborateurSource.DataBind();
            }
        }

        protected void BtAnnulerAjouet_Click(object sender, EventArgs e)
        {
            try
            {
                DDLRoles.SelectedIndex = 0;
                PopuliteCollaborateur();
                LBCollaborateurDestination.Items.Clear();
                lbLeft.Enabled = false;
                lbRight.Enabled = false;
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "BtAnnulerAjouet_Click", ex);
               
            }

        }        
    
    }
}