using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities.Factories;
using DTO = Utilities.WorkflowServiceReference;

namespace Utilities
{
    public class ExternalAccessClass : IDisposable
    {
        public static readonly int AccountCreationSchemaId = 1;
      

        //public User ConnectedUser
        //{
        //    get
        //    {
        //        return HttpContext.Current.Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] as User;
        //    }
        //    set
        //    {
        //        HttpContext.Current.Session[Enumerations.SessionKeywords.ConnectedUser.ToString()] = value;
        //    }
        //}

        //public string ConnectedUserName
        //{
        //    get
        //    {
        //        return ConnectedUser.Login;
        //    }
        //}

        private IWokflowContract _workflowProxy;
        public IWokflowContract WorkflowProxy
        {
            get
            {
                if (_workflowProxy == null) _workflowProxy = WorkflowProxyFactory.CreateProxy();
                return _workflowProxy;
            }
        }


        public void Dispose()
        {
            WorkflowProxy.Dispose();
        }


        //public string GetStatusByInstanceId(string instanceId)
        //{
        //    if (string.IsNullOrWhiteSpace(instanceId)) throw new ArgumentNullException("instanceId", "No instanceId was supplied");
        //    if (!instanceId.IsValidGuid()) throw new ArgumentException("instanceId is not a valid Guid", "instanceId");
        //    if ((ConnectedUser == null || ConnectedUser != null && string.IsNullOrWhiteSpace(ConnectedUserName))) throw new Exception("User Is Not Connected");

        //    //return client.GetStatusByInstanceId(instanceId);

        //    // DFP Integration
        //    return WorkflowProxy.InfoProcess(ConnectedUserName, instanceId).stepName;
        //}

        public DTO.ProcessDto InfoProcess(string instanceId, string userName)
        {
            if (string.IsNullOrWhiteSpace(instanceId)) throw new ArgumentNullException("instanceId", "No instanceId was supplied");
            if (!instanceId.IsValidGuid()) throw new ArgumentException("instanceId is not a valid Guid", "instanceId");
            //if ((ConnectedUser == null || ConnectedUser != null && string.IsNullOrWhiteSpace(ConnectedUserName))) throw new Exception("User Is Not Connected");

            return WorkflowProxy.InfoProcess(userName, instanceId);
        }


        public DTO.Item[] GetTaskActionsByInstanceId(string instanceId, string userName)
        {
            if (string.IsNullOrWhiteSpace(instanceId)) throw new ArgumentNullException("instanceId", "No instanceId was supplied");
            if (!instanceId.IsValidGuid()) throw new ArgumentException("instanceId is not a valid Guid", "instanceId");
            //if ((ConnectedUser == null || ConnectedUser != null && string.IsNullOrWhiteSpace(ConnectedUserName))) throw new Exception("User Is Not Connected");
            return WorkflowProxy.NextActionsItems(userName, new DTO.ActionParams
            {
                IdProcess = instanceId,
            }).ToArray();
        }

        public Guid StartWorkflowValidationDeclaration(string userName, string subject, string comment, string codeDeclarant)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 34,
                Comment = comment,
                Subject = subject,
                MeteData = new Dictionary<string, object>
                {
                     {"CodeDeclarant",codeDeclarant}
                 },
                ActionName = "Initiate"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }
        public Guid StartWorkflowEnregistrerDeclaration(string userName, string subject, string comment, string codeDeclarant)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 34,
                Comment = comment,
                Subject = subject,
                MeteData = new Dictionary<string, object>
                {
                     {"CodeDeclarant",codeDeclarant}
                 },
                ActionName = "Enregistrer"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }

        public Guid StartWorkflowLocalPurchaseAuthorization(string userName, string subject, string comment, string codeDeclarant)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 1035,
                Comment = comment,
                Subject = subject,
                MeteData = new Dictionary<string, object>
                {
                     {"CodeDeclarant",codeDeclarant}
                 },
                ActionName = "Initiate"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }

        public Guid StartWorkflowVisit(string userName, string subject, string comment, string codeSelectedDelegation)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 1034,
                Comment = comment,
                Subject = subject,
                MeteData = new Dictionary<string, object>
                {
                     {"CodeSelectedDelegation",codeSelectedDelegation}
                 },
                ActionName = "Initiate"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }

        public Guid StartWorkflowMeeting(string userName, string subject, string comment)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 1036,
                Comment = comment,
                Subject = subject,
                ActionName = "Initiate"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }

        public Guid StartWorkflowVisitAuthorization(string userName, string subject, string comment, string codeSelectedDelegation)
        {
            var guid = WorkflowProxy.InitProcess(userName, new DTO.ActionParams
            {
                IdSchema = 2038,
                Comment = comment,
                Subject = subject,
                MeteData = new Dictionary<string, object>
                {
                     {"CodeSelectedDelegation",codeSelectedDelegation}
                 },
                ActionName = "Initiate"
            }, new DTO.FetchTaskParams());
            return Guid.Parse(guid.id);
        }

        public string[] NextActions(string connectedUser, DTO.ActionParams ap)
        {
            return WorkflowProxy.NextActions(connectedUser, ap).ToArray();
        }

        public DTO.Item[] NextActionsItems(string connectedUser, DTO.ActionParams ap)
        {
            return WorkflowProxy.NextActionsItems(connectedUser, ap).ToArray();
        }

        public DTO.PossibleAction[] PossibleActions(string connectedUser, DTO.ActionParams ap)
        {
            return WorkflowProxy.PossibleActions(connectedUser, ap).ToArray();
        }

        public string[] NextUsers(string connectedUser, DTO.ActionParams ap)
        {
            return WorkflowProxy.NextUsers(connectedUser, ap).ToArray();
        }


        public DTO.ProcessDto AffectTaskToUser(string instanceId, string affectedByUserLogin, string affectedToUserLogin)
        {
            var result = WorkflowProxy.DoActionByActionName(affectedByUserLogin, new DTO.ActionParams
            {
                ActionName = "Validate",
                IdProcess = instanceId,
                SpecifiedUsers = new string[] { affectedToUserLogin },
                MeteData = new Dictionary<string, object> { { "$SpecifiedAgent", affectedToUserLogin }, { "SpecifiedAgent2", affectedToUserLogin } }
            });
            return result;
        }

        public void AffectTaskToUser(string instanceId, string affectedByUserLogin, string affectedToUserLogin, string actionName)
        {
            WorkflowProxy.DoActionByActionName(affectedByUserLogin, new DTO.ActionParams
            {
                ActionName = actionName,
                IdProcess = instanceId,
                SpecifiedUsers = new string[] { affectedToUserLogin },
                MeteData = new Dictionary<string, object> { { "$SpecifiedAgent", affectedToUserLogin } }
            });
        }

        public void ChangeAssignment(string currentUserLogin, string instanceId, string oldUserLogin, string newUserName)
        {
            WorkflowProxy.ChangeAffectation(currentUserLogin, instanceId, oldUserLogin, newUserName);
        }

        //public Dictionary<string, string> GetStatusByInstanceIds(string[] ids)
        //{
        //    if (ids == null) throw new ArgumentNullException("ids", "No instanceId was supplied");

        //    if ((ConnectedUser == null || ConnectedUser != null && string.IsNullOrWhiteSpace(ConnectedUserName))) throw new Exception("User Is Not Connected");

        //    DTO.ProcessDto[] processListInfos = WorkflowProxy.ProcessListInfos(ConnectedUser.Name, ids);

        //    return processListInfos.Distinct(new ProcessDtoComparer()).ToDictionary(p => p.id, p => p.stepName);
        //}

        //public List<ITask> GetUserTasks(string login)
        //{
        //    return WorkflowProxy.GetTasks(login, new DTO.FetchTaskParams() { FetchAllUsers = false, IncludeMetaData = false, IncludePossibleActions = false, IsResponsable = false, IsSuperUser = false }).Select(p => new BaseTask()
        //     {
        //         EngineStatus = p.StepName,
        //         InstanceId = Guid.Parse(p.ProcessId),
        //         UserName = p.UserName

        //    }).ToList<ITask>();
        //}

        //public List<ITask> GetUserTasks(string login, string stepName)
        //{
        //    return WorkflowProxy.GetTasks(login, new DTO.FetchTaskParams() { StepNameFilter = stepName, FetchAllUsers = false, IncludeMetaData = false, IncludePossibleActions = false, IsResponsable = false, IsSuperUser = false }).Select(p => new BaseTask()
        //    {
        //        EngineStatus = p.StepName,
        //        InstanceId = Guid.Parse(p.ProcessId),
        //        UserName = p.UserName

        //    }).ToList<ITask>();
        //}



        public DTO.ProcessDto DoActionByActionName(string connectedUser, DTO.ActionParams ap)
        {
            return WorkflowProxy.DoActionByActionName(connectedUser, ap);
        }


    }
    [Serializable]
    public class BaseTask : ITask
    {
        public Guid InstanceId { get; set; }
        public string Status { get; set; }
        public string EngineStatus { get; set; }
        public int StatusId { get; set; }
        public string UserName { get; set; }
    }

    public class ProcessDtoComparer : IEqualityComparer<DTO.ProcessDto>
    {
        public bool Equals(DTO.ProcessDto x, DTO.ProcessDto y)
        {
            return x.id == y.id;
        }

        public int GetHashCode(DTO.ProcessDto obj)
        {
            return obj.id.GetHashCode();
        }
    }
}
