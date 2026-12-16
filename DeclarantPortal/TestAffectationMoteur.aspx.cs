using Helpers;
using System;
using System.Collections.Generic;
using System.Web.UI;
using Utilities;
using Utilities.WorkflowServiceReference;
using System.Globalization;
using System.Threading;
namespace DeclarantPortal
{
    public partial class TestAffectationMoteur : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected override void InitializeCulture()
        {
            CultureInfo ci = new CultureInfo(Session["Lang"] != null ? Session["Lang"].ToString() : "fr-FR", false);
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            base.InitializeCulture();
        }

        protected void LinkButton_Validate_Click(object sender, EventArgs e)
        {
            try
            {
                Page.Validate("Validate");
                if (!Page.IsValid) return;

                using (var u = new UtilitiesClass())
                {
                    var ap = new ActionParams
                    {
                        IdProcess = TextBox_InstanceId.Text.Trim(),
                        ActionName = DropDownList_Action.SelectedValue,
                        Comment = TextBox_Comment.Text,
                        SpecifiedUsers = new string[] { },
                        MeteData = new Dictionary<string, object> { }
                    };

                    u.DoActionByActionName("Cadre DSASD", ap);
                    if (DropDownList_Action.SelectedValue == "Validate")
                    {
                        var @operator = u.GetOperatorByInstanceId(TextBox_InstanceId.Text.Trim());
                        @operator.IsCompanyDeclarationValidated = true;
                        u.UpdateOperator(@operator);
                    }
                }
                
                TextBox_InstanceId.Text = string.Empty;
                TextBox_Comment.Text = string.Empty;
                DropDownList_Action.SelectedValue = "-1";
            }
            catch (Exception ex)
            {
                Tracing.Trace(Enumerations.TraceType.Error, string.Empty, "LinkButton_Validate_Click", ex);
                ((MasterPage2)this.Page.Master).ShowInformationPopup(HelperClass.GeneralErrorMessageTitle, HelperClass.GeneralErrorMessage, Enumerations.PopupImage.Error);
            }
        }

        protected void Affect()
        {
            var ap = new ActionParams
            {
                IdProcess = "91e6ba3c-596c-4223-90a1-2e0715fb7385",
                ActionName = "Validate",
                Comment = "Test",
                SpecifiedUsers = new string[] { },
                MeteData = new Dictionary<string, object> { }
            };
            using (var u = new Utilities.UtilitiesClass())
            {
                u.DoActionByActionName("AgentForTest", ap);
            }

        }
    }
}