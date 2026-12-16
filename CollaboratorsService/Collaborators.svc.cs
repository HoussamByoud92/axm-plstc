using DataAccess;
using Prestige.WebServices;
using Prestige.WebServices.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using Utilities;

namespace CollaboratorsService
{
    // REMARQUE : vous pouvez utiliser la commande Renommer du menu Refactoriser pour changer le nom de classe "Service1" dans le code, le fichier svc et le fichier de configuration.
    // REMARQUE : pour lancer le client test WCF afin de tester ce service, sélectionnez Service1.svc ou Service1.svc.cs dans l'Explorateur de solutions et démarrez le débogage.
    public class Collaborators : ICollaborators
    {
        public COLLABORATEUR Authentificate(string login, string password, bool isWinAuth)
        {
            return new COLLABORATEUR();
        }

        public COLLABORATEUR ChangePassword(string login, string oldpassword, string newpassword)
        {
            return new COLLABORATEUR();
        }

        public List<COLLABORATEUR> GetAllCollaborateurs()
        {
            using (var u = new UtilitiesClass())
            {
                var users = u.GetAllUsers();
                return MapCollaborateur(users).ToList();
            }
        }

        public List<ENTITE> GetAllEntities()
        {
            using (var u = new UtilitiesClass())
            {
                var roles = u.GetAllRoles();
                return MapEntites(roles).ToList();
            }
        }

        public List<GROUPES> GetAllGroups()
        {
            using (var u = new UtilitiesClass())
            {
                var roles = u.GetAllRoles();
                return MapGroupes(roles).ToList();
            }
        }

        public List<GROUPES> GetCollaborateurGroupes(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return new List<GROUPES>();
            using (var u = new UtilitiesClass())
            {
                var user = u.GetUserByLogin(login);
                if (user != null)
                {
                    var lst = new List<GROUPES>();
                    lst.AddRange(MapGroupes(user.Roles));
                    return lst;
                }
                return new List<GROUPES>();
            }
        }

        public List<COLLABORATEUR> GetCollaborateurManager(string login)
        {
            using (var u = new UtilitiesClass())
            {
                var lst = new List<User>();
                var user = u.GetUserByLogin(login);
                lst.Add(user);
                if (user != null)
                    return MapCollaborateur(lst).ToList();
                return null;
            }
        }

        public List<string> GetCollaborateurRoles(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return new List<string>();
            using (var u = new UtilitiesClass())
            {
                var user = u.GetUserByLogin(login);
                if (user != null)
                    return user.Roles.Select(p => p.Name).ToList();

                return new List<string>();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByEntite(int code)
        {
            using (var u = new UtilitiesClass())
            {
                var gn = u.GetRoleById(code);
                return MapCollaborateur(gn.Users).ToList();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByEntiteName(string entity, string role)
        {
            return new List<COLLABORATEUR>();
        }

        public List<COLLABORATEUR> GetCollaborateursByGroupName(string groupName)
        {
            using (var u = new UtilitiesClass())
            {
                var gn = u.GetRoleByName(groupName);
                return MapCollaborateur(gn.Users).ToList();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursById(string login)
        {
            using (var u = new UtilitiesClass())
            {
                var user = u.GetUserByLogin(login);
                if (user != null)
                {
                    var lst = new List<User> { user };
                    return MapCollaborateur(lst).ToList();
                }
                return new List<COLLABORATEUR>();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByIds(string[] uniqueid)
        {
            if (uniqueid == null || !uniqueid.Any()) return null;
            using (var u = new UtilitiesClass())
            {
                var users = u.GetUsersByLogins(uniqueid);
                return MapCollaborateur(users).ToList();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByIdWin(string idWin)
        {
            return new List<COLLABORATEUR>();
        }

        public List<COLLABORATEUR> GetCollaborateursByLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return new List<COLLABORATEUR>();
            using (var u = new UtilitiesClass())
            {
                var user = u.GetUserByLogin(login);
                if (user != null)
                {
                    var lst = new List<User> { user };
                    return MapCollaborateur(lst).ToList();
                }
                return new List<COLLABORATEUR>();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByLogins(string[] logins)
        {
            using (var u = new UtilitiesClass())
            {
                var users = u.GetUsersByLogins(logins);
                return MapCollaborateur(users).ToList();
            }
        }

        public List<COLLABORATEUR> GetCollaborateursByRole(string role, string dept = null)
        {
            if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("role", "role was not supplied");
            using (var u = new UtilitiesClass())
            {
                var rn = u.GetRoleByName(role);
                if (rn == null) return new List<COLLABORATEUR>();
                if (string.IsNullOrWhiteSpace(dept)) return MapCollaborateur(rn.Users).ToList();

                var users = rn.Users.Where(p => p.CodeDelegation.HasValue && p.CodeDelegation.Value.ToString() == dept).ToList();

                return MapCollaborateur(users).ToList();
            }
        }

        public string GetCollaborateursMails(string uiniquesids)
        {
            if (string.IsNullOrWhiteSpace(uiniquesids)) return "";
            using (var u = new UtilitiesClass())
            {
                var result = string.Empty;
                foreach (var login in uiniquesids.Split(';'))
                {
                    var user = u.GetUserByLogin(login);
                    if (user != null && !string.IsNullOrWhiteSpace(user.Email)) result += user.Email + ";";
                }
                return result;
            }
        }

        public List<ENTITE> GetEntiteCollaborateurs(string uniqueid)
        {
            return new List<ENTITE>();
        }

        public List<ENTITE> GetEntiteSup(string idEntite)
        {
            return new List<ENTITE>();
        }

        public List<COLLABORATEUR> GetManagerSubordonne(string uniqueid)
        {
            using (var u = new UtilitiesClass())
            {
                var lst = new List<User>();
                var user = u.GetUserByLogin(uniqueid);
                lst.Add(user);
                if (user != null)
                    return MapCollaborateur(lst).ToList();
                return null;
            }
        }

        #region Mappings handlers
        private static IEnumerable<COLLABORATEUR> MapCollaborateur(IEnumerable<User> res)
        {
            return res.Select(u => new COLLABORATEUR
            {
                auth_win = "0",
                CODE_COLLABORATEUR = u.ID + "",
                ENTITE_COLLABORATEUR = "mci",
                id_win = "0",
                LOGIN_COLLABORATEUR = u.Login,
                MAIL_COLLABORATEUR = u.Email,
                NOM_COLLABORATEUR = u.Name.Split(' ').Length >= 2 ? u.Name.Split(' ').ElementAt(0) : "",
                PRENOM_COLLABORATEUR = u.Name.Split(' ').Length >= 2 ? u.Name.Split(' ').ElementAt(1) : "",
                PW_COLLABORATEUR = u.Password,
                CONCATENER_COLLABORATEUR = u.Login
            });
        }

        private static IEnumerable<GROUPES> MapGroupes(IEnumerable<Role> res)
        {
            return res.Select(u => new GROUPES
            {
                code_groupe = u.ID.ToString(),
                Libelle = u.Name
            });
        }

      
        private static IEnumerable<ENTITE> MapEntites(IEnumerable<Role> res)
        {
            return res.Select(u => new ENTITE
            {
                ENTITE_CODE = u.ID.ToString(),
                DESIGNATION_ENTITE = u.Name
            });
        }
        #endregion
    }
}
