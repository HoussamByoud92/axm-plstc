using DataAccess;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Utilities.WorkflowServiceReference;

namespace Utilities
{
    public class UtilitiesClass : IDisposable
    {
        #region members

        private DataAccessClass _context;

        public DataAccessClass Db => _context ?? (_context = new DataAccessClass());

        public void Dispose()
        {
            if (_context != null) _context.Dispose();
        }

        #endregion members

        #region Declarant

        public Declarant GetDeclarantByEmailAndPassword(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException("loginORpassword", "No login OR/AND password was supplied");
            return Db.GetDeclarantByEmailAndPassword(email, password);
        }

        public Declarant GetDeclarantByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException("email", "No email was supplied");
            return Db.GetDeclarantByEmail(email);
        }

        public Declarant UpdateDeclarant(Declarant declarant)
        {
            return Db.UpdateDeclarant(declarant);
        }

        public Declarant AddDeclarant(Declarant declarant)
        {
            return Db.AddDeclarant(declarant);
        }

        public Declarant GetDeclarantById(int id)
        {
            if (id == 0) throw new ArgumentNullException("id", "Para is null !");
            return Db.GetDeclarantById(id);
        }

        public List<Declarant> GetDeclarantsMustCompleteRegister(int codeYear, int codeMonth)
        {
            if (codeYear == 0) throw new ArgumentNullException("codeYear", "Para is null !");
            if (codeMonth == 0) throw new ArgumentNullException("codeMonth", "Para is null !");

            return Db.GetDeclarantsMustCompleteRegister(codeYear, codeMonth);
        }

        public Dictionary<Declarant, List<Month>> GetDeclarantsWithMonthsLate(int codeYear, int currentMonth, bool currentMonthIncluded)
        {
            var declarantsWithMonthsLate = new Dictionary<Declarant, List<Month>>();
            var operatorsWithMonthsLate = new Dictionary<Operator, List<Month>>();
            var previousMonth = Db.GetPreviousMonths(currentMonth, currentMonthIncluded);

            var operators = this.GetOperatorsMustCompleteRegister();
            var list = new List<MonthlyDeclarationsModel>();

            var declarations1 = this.GetDeclarationTotalPBagsByYearAndImporter(codeYear);
            var declarations2 = this.GetDeclarationTotalPBagsSale(codeYear);
            var declarations3 = this.GetDeclarationFinalStockOfPBag(codeYear);

            foreach (var @operator in operators)
            {

                var declaration1 = declarations1.FirstOrDefault(x => x.CodeOperator == @operator.Id);
                var declaration2 = declarations2.FirstOrDefault(x => x.CodeOperator == @operator.Id);
                var declaration3 = declarations3.FirstOrDefault(x => x.CodeOperator == @operator.Id);

                if (declaration1 == null || declaration2 == null || declaration3 == null)
                {
                    operatorsWithMonthsLate.Add(@operator, previousMonth);
                    continue;
                }

                var typePBags1 = declaration1.DeclarationTotalPBagsManufacturedOrImportedTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                var typePBags2 = declaration2.DeclarationTotalPBagsSalesTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                var typePBags3 = declaration3.DeclarationFinalStockOfPBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();

                foreach (var type in typePBags1)
                {
                    var allValues = type.DeclarationTotalPBagsManufacturedOrImportedDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = type.TypeOfPlasticBags,
                        Id = type.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });
                    list.Add(ligne);
                }
                foreach (var item in typePBags2)
                {
                    var allValues = item.DeclarationTotalPBagsSalesDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = item.TypeOfPlasticBags,
                        Id = item.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });

                    list.Add(ligne);
                }
                foreach (var item in typePBags3)
                {
                    var allValues = item.DeclarationFinalStockOfPBagsDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = item.TypeOfPlasticBags,
                        Id = item.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });

                    list.Add(ligne);
                }

                var monthsLate = new List<Month>();
                previousMonth.ForEach(a =>
                {
                    switch (a.Id)
                    {
                        case (int)Enumerations.Months.January:
                            if (list.Any(x => x.JanuaryValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.February:
                            if (list.Any(x => x.FebruaryValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.March:
                            if (list.Any(x => x.MarchValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.April:
                            if (list.Any(x => x.AprilValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.May:
                            if (list.Any(x => x.MayValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.June:
                            if (list.Any(x => x.JuneValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.July:
                            if (list.Any(x => x.JulyValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.August:
                            if (list.Any(x => x.AugustValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.September:
                            if (list.Any(x => x.SeptemberValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.October:
                            if (list.Any(x => x.OctoberValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.November:
                            if (list.Any(x => x.NovemberValue == null))
                                monthsLate.Add(a);
                            break;
                        case (int)Enumerations.Months.December:
                            if (list.Any(x => x.DecemberValue == null))
                                monthsLate.Add(a);
                            break;
                    }
                });

                operatorsWithMonthsLate.Add(@operator, monthsLate);
            }

            var declarants = operators.Select(a => a.Declarant).Distinct().ToList();
            declarants.ForEach(d =>
            {
                var m = operatorsWithMonthsLate.Where(a => a.Key.CodeDeclarant == d.Id).SelectMany(a => a.Value).Distinct().ToList();
                declarantsWithMonthsLate.Add(d, m);
            });

            return declarantsWithMonthsLate;
        }

        public List<Declarant> GetDeclarantsMustCompleteRegister2(int codeYear, int currentMonth)
        {
            var operatorsWithMonthsLate = new List<Operator>();
            //var previousMonth = db.GetPreviousMonths(currentMonth, currentMonthIncluded);

            var operators = this.GetOperatorsMustCompleteRegister();
            var list = new List<MonthlyDeclarationsModel>();

            var declarations1 = this.GetDeclarationTotalPBagsByYearAndImporter(codeYear);
            var declarations2 = this.GetDeclarationTotalPBagsSale(codeYear);
            var declarations3 = this.GetDeclarationFinalStockOfPBag(codeYear);

            foreach (var @operator in operators)
            {

                var declaration1 = declarations1.FirstOrDefault(x => x.CodeOperator == @operator.Id);
                var declaration2 = declarations2.FirstOrDefault(x => x.CodeOperator == @operator.Id);
                var declaration3 = declarations3.FirstOrDefault(x => x.CodeOperator == @operator.Id);

                if (declaration1 == null || declaration2 == null || declaration3 == null)
                {
                    operatorsWithMonthsLate.Add(@operator);
                    continue;
                }

                var typePBags1 = declaration1.DeclarationTotalPBagsManufacturedOrImportedTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                var typePBags2 = declaration2.DeclarationTotalPBagsSalesTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();
                var typePBags3 = declaration3.DeclarationFinalStockOfPBagsTypesPBags.Where(x => !x.DeletedByDeclarant).ToList();

                foreach (var type in typePBags1)
                {
                    var allValues = type.DeclarationTotalPBagsManufacturedOrImportedDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = type.TypeOfPlasticBags,
                        Id = type.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });
                    list.Add(ligne);
                }
                foreach (var item in typePBags2)
                {
                    var allValues = item.DeclarationTotalPBagsSalesDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = item.TypeOfPlasticBags,
                        Id = item.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });

                    list.Add(ligne);
                }
                foreach (var item in typePBags3)
                {
                    var allValues = item.DeclarationFinalStockOfPBagsDetails.ToList();
                    var ligne = new MonthlyDeclarationsModel
                    {
                        FirstColumn = item.TypeOfPlasticBags,
                        Id = item.Id
                    };
                    allValues.ForEach(val =>
                    {
                        switch (val.CodeMonth)
                        {
                            case (int)Enumerations.Months.January:
                                ligne.JanuaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.February:
                                ligne.FebruaryValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.March:
                                ligne.MarchValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.April:
                                ligne.AprilValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.May:
                                ligne.MayValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.June:
                                ligne.JuneValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.July:
                                ligne.JulyValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.August:
                                ligne.AugustValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.September:
                                ligne.SeptemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.October:
                                ligne.OctoberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.November:
                                ligne.NovemberValue = val.Total_T_;
                                break;
                            case (int)Enumerations.Months.December:
                                ligne.DecemberValue = val.Total_T_;
                                break;
                        }
                    });

                    list.Add(ligne);
                }


                switch (currentMonth)
                {
                    case (int)Enumerations.Months.January:
                        if (list.Any(x => x.JanuaryValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.February:
                        if (list.Any(x => x.FebruaryValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.March:
                        if (list.Any(x => x.MarchValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.April:
                        if (list.Any(x => x.AprilValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.May:
                        if (list.Any(x => x.MayValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.June:
                        if (list.Any(x => x.JuneValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.July:
                        if (list.Any(x => x.JulyValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.August:
                        if (list.Any(x => x.AugustValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.September:
                        if (list.Any(x => x.SeptemberValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.October:
                        if (list.Any(x => x.OctoberValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.November:
                        if (list.Any(x => x.NovemberValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                    case (int)Enumerations.Months.December:
                        if (list.Any(x => x.DecemberValue == null))
                            operatorsWithMonthsLate.Add(@operator);
                        break;
                }

            }

            var declarants = operators.Select(a => a.Declarant).Distinct().ToList();


            return declarants;
        }

        #endregion

        #region Users
        public Role GetRoleByName(string roleName)
        {
            return Db.GetRoleByName(roleName);
        }

        public List<User> GetAllUsers()
        {
            return Db.GetAllUsers();
        }

        public List<User> GetUsersByFilter(string keyWord, int? codeRole)
        {
            return Db.GetUsersByFilter(keyWord, codeRole);
        }

        public User GetUserById(int idUser)
        {
            if (idUser == 0) throw new ArgumentNullException("idUser", "No idUser was supplied");
            return Db.GetUserById(idUser);
        }

        public User GetUserByLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) throw new ArgumentNullException("login", "No login was supplied");
            return Db.GetUserByLogin(login);
        }

        public IEnumerable<User> GetUsersByLogins(IEnumerable<string> login)
        {
            if (login == null) throw new ArgumentNullException("login", "No login was supplied");
            return Db.GetUsersByLogins(login);
        }

        public User GetUserByLoginAndPassword(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentNullException("loginORpassword", "No login OR/AND password was supplied");
            return Db.GetUserByLoginAndPassword(login, password);
        }

        public List<Role> GetAllRoles()
        {
            return Db.GetAllRoles();
        }

        public void DeleteControllerRoles()
        {
            Db.DeleteControllerRoles();
        }

        public void AddControllerRole(int userId)
        {
            Db.AddControllerRole(userId);
        }

        public Role GetRoleById(int id)
        {
            if (id == 0) throw new ArgumentNullException("id", "No idUser was supplied");
            return Db.GetRoleById(id);
        }

        public void CreateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Login))
                throw new ArgumentNullException("user", "No user login was supplied");
            if (string.IsNullOrWhiteSpace(user.Password))
                throw new ArgumentNullException("user", "No user Password was supplied");
            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentNullException("user", "No user Name was supplied");
            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentNullException("user", "No email was supplied");

            Db.CreateUser(user);
        }

        public void EditUser(User user)
        {
            Db.UpdateUser(user);
        }

        public void EditUserExtended(int idUser, string name, string password, string login, string email, bool activated)
        {
            if (idUser == 0)
                throw new ArgumentNullException("idUser", "No idUser was supplied");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("name", "No name was supplied");
            if (password == null)
                throw new ArgumentNullException("password", "No password was supplied");
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentNullException("login", "No login was supplied");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException("email", "No email was supplied");
            var user = GetUserById(idUser);
            user.Name = name;
            if (!string.IsNullOrWhiteSpace(password))
            {
                user.Password = password.HashWithMd5();
                user.DateLastPasswordUpdate = DateTime.Now;
            }
            user.Email = email;
            user.IsActive = activated;
            Db.UpdateUser(user);
        }

        public User AlterUserPassword(string login, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(login)) throw new ArgumentNullException("login", "No login was supplied");
            if (string.IsNullOrWhiteSpace(oldPassword)) throw new ArgumentNullException("oldPassword", "No Old Password was supplied");
            if (string.IsNullOrWhiteSpace(newPassword)) throw new ArgumentNullException("newPassword", "No New Password was supplied");
            if (newPassword == oldPassword) throw new Exception("The new password is equal to the old one");
            oldPassword = oldPassword.HashWithMd5();
            newPassword = newPassword.HashWithMd5();
            return Db.AlterUserPassword(login, oldPassword, newPassword);
        }

        public List<Role> GetRolesByIds(List<int> rolesIds)
        {
            return Db.GetRolesByIds(rolesIds);
        }

        public List<User> GetUsersByRole(int codeRole)
        {
            if (codeRole == 0) throw new ArgumentNullException("codeRole", "Para is null");
            return Db.GetUsersByRole(codeRole);
        }

        public List<User> GetUsersByDelagation(int codeDelegation)
        {
            if (codeDelegation == 0) throw new ArgumentNullException("codeDelegation", "Para is null");
            return Db.GetUsersByDelagation(codeDelegation);
        }


        #endregion Users

        #region Operators

        public Operator AddOperator(Operator @operator)
        {           
            return Db.AddOperator(@operator);
        }

        public Operator GetOperatorByIdentifierForATypeOperator(int codeTypeOperator, string ice, string companyName, string abbreviationCompanyName)
        {
            return Db.GetOperatorByIdentifierForATypeOperator(codeTypeOperator, ice, companyName, abbreviationCompanyName);
        }

        public Operator GetOperatorByIce(string ice)
        {
            if (string.IsNullOrWhiteSpace(ice))
                throw new Exception("Para is null : ice");
            return Db.GetOperatorByIce(ice);
        }

        public Operator GetOperatorByIdentifierForATypeOperatorExceptParrents(int codeTypeOperator, int codeLegalDeclaration, string ice, string companyName,
           string abbreviationCompanyName)
        {
            return Db.GetOperatorByIdentifierForATypeOperatorExceptParrents(codeTypeOperator, codeLegalDeclaration, ice, companyName, abbreviationCompanyName);
        }

        public Operator UpdateOperator(Operator @operator)
        {
            return Db.UpdateOperator(@operator);
        }

        public List<dynamic> GetRecyclerOperators(int codeDeclarant)
        {
            return Db.GetRecyclerOperators(codeDeclarant);
        }

        public List<dynamic> GetDistributorOperators(int codeDeclarant)
        {
            return Db.GetDistributorOperators(codeDeclarant);
        }

        public List<dynamic> GetImporterExporterOperators(int codeDeclarant)
        {
            return Db.GetImporterExporterOperators(codeDeclarant);
        }

        public List<dynamic> GetTransformerOperators(int codeDeclarant)
        {
            return Db.GetTransformerOperators(codeDeclarant);
        }
        public List<dynamic> GetOperatorsWithRegisterByDeclarant(int codeDeclarant)
        {
            if (codeDeclarant == 0) throw new ArgumentException("The para is null");
            return Db.GetOperatorsWithRegisterByDeclarant(codeDeclarant);
        }

        public List<dynamic> GetConsumersByDeclarant(int codeDeclarant)
        {
            if (codeDeclarant == 0) throw new ArgumentException("The para is null");
            return Db.GetConsumersByDeclarant(codeDeclarant);
        }

        public List<dynamic> GetConsumersByDeclarant()
        {
            return Db.GetConsumersByDeclarant();
        }

        public List<dynamic> GetOperatorsMustCompleteRegister(int codeDeclarant)
        {
            return Db.GetOperatorsMustCompleteRegister(codeDeclarant);
        }
        public List<dynamic> GetManufacturersAndImportersOfIndustrialBags()
        {
            return Db.GetManufacturersAndImportersOfIndustrialBags();
        }

        public List<dynamic> GetRecyclersOfIndustrialBags()
        {
            return Db.GetRecyclersOfIndustrialBags();
        }

        public List<dynamic> GetPolyethyleneDistributors()
        {
            return Db.GetPolyethyleneDistributors();
        }

        public List<dynamic> GetPolyethyleneTransformers()
        {
            return Db.GetPolyethyleneTransformers();
        }


        public List<Operator> GetOperatorsMustCompleteRegister()
        {
            return Db.GetOperatorsMustCompleteRegister();
        }

        #endregion

        #region OperatorsType
        public List<OperatorType> GetOperatorType()
        {
            return Db.GetOperatorType();
        }
        #endregion
        #region PBagConsumer

        public PBagConsumer GetBagConsumerByIdentifier(string ice, string companyName, string abbreviationCompanyName)
        {
            return Db.GetBagConsumerByIdentifier(ice, companyName, abbreviationCompanyName);
        }

        public PBagConsumer GetBagConsumerById(int id)
        {
            if (id == 0) throw new ArgumentException("No id is supplied !!");
            return Db.GetBagConsumerById(id);
        }

        public PBagConsumer AddPBagConsumer(PBagConsumer pBagConsumer)
        {
            return Db.AddPBagConsumer(pBagConsumer);
        }

        public List<PBagConsumer> GetPBagConsumerForDeclarant(int codeDeclarant, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetPBagConsumerForDeclarant(codeDeclarant, keyword, startDate, endDate);
        }

        public PBagConsumer UpdatePBagConsumer(PBagConsumer pBagConsumer)
        {
            return Db.UpdatePBagConsumer(pBagConsumer);
        }

        #endregion

        #region Declarations

        public List<GetDeclarationsForDeclarant_Result> GetDeclarationsForDeclarant(int codeDeclarant, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDeclarationsForDeclarant(codeDeclarant, keyword, startDate, endDate);
        }
        public List<GetDeclarationsEnregistrerForDeclarant_Result> GetDeclarationsEnregistrerForDeclarant(int codeDeclarant, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDeclarationsEnregistrerForDeclarant(codeDeclarant, keyword, startDate, endDate);
        }

        public List<GetAllDeclarations_Result> GetAllDeclarations(string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetAllDeclarations(keyword, startDate, endDate);
        }

        public List<GetDeclarationsForAgent_Result> GetDeclarationsForAgent(string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDeclarationsForAgent(keyword, startDate, endDate);
        }

        public List<GetDeclarationVisits_Result> GetDeclarationVisits(int idDeclaration)
        {
            return Db.GetDeclarationVisits(idDeclaration);
        }
        public Operator GetOperatorByIdY(int id)
        {
            if (id == 0) throw new ArgumentException("No id was supplied !!");
            return Db.GetOperatorByIdY(id);
        }
        public Operator GetOperatorById(int id)
        {
            if (id == 0) throw new ArgumentException("No id was supplied !!");
            return Db.GetOperatorById(id);
        }

        public Operator GetOperatorByInstanceId(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId)) throw new ArgumentException("No instanceId was supplied !!");
            return Db.GetOperatorByInstanceId(instanceId);
        }

        public string GetComment(string processId, string currentStepName)
        {
            return Db.GetComment(processId, currentStepName);
        }

        public List<Operator> GetValidatedDeclarations(int codeDeclarant, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetValidatedDeclarations(codeDeclarant, keyword, startDate, endDate);
        }

        public List<GetDeclarationsForViewing_Result> GetDeclarationsForViewing(DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDeclarationsForViewing(startDate, endDate, keyword);
        }


        public List<GetDeclarationsAwaitingValidation_Result> GetDeclarationsAwaitingValidation(int codeDeclarant, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDeclarationsAwaitingValidation(codeDeclarant, keyword, startDate, endDate);
        }

        public void CallSecurityForSpam(int codeDeclarant)
        {
            var declarations = Db.GetDeclarantDeclarations(codeDeclarant);
            if (declarations != null && declarations.Count > 3 && declarations.All(x => x.StepName == "HorsChamp"))
                this.BlockDeclarant(codeDeclarant);
        }

        public void BlockDeclarant(int codeDeclarant)
        {
            var declarant = Db.GetDeclarantById(codeDeclarant);
            declarant.IsBlocked = true;
            Db.UpdateDeclarant(declarant);
        }

        public List<GetDeclarationsToCancel_Result> GetDeclarationsToCancel()
        {
            return Db.GetDeclarationsToCancel();
        }

        public List<GetDeclarationsToTreat_Result> GetDeclarationsToTreat()
        {
            return Db.GetDeclarationsToTreat();
        }

        #endregion

        #region authorizations
        public List<GetAuthorizationsForViewing_Result> GetAuthorizationsForViewing(DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetAuthorizationsForViewing(startDate, endDate, keyword);
        }

        public List<GetDemandsForDeclarant_Result> GetDemandsForDeclarant(int codeDeclarant, DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetDemandsForDeclarant(codeDeclarant, startDate, endDate, keyword);
        }

        public List<GetValidatedAuthorizations_Result> GetValidatedAuthorizations(DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetValidatedAuthorizations(startDate, endDate, keyword);
        }

        public List<GetValidatedAuthorizationsForDeclarant_Result> GetValidatedAuthorizationsForDeclarant(int codeDeclarant, DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetValidatedAuthorizationsForDeclarant(codeDeclarant, startDate, endDate, keyword);
        }

        public List<GetSuspendedAuthorizationsForDeclarant_Result> GetSuspendedAuthorizationsForDeclarant(int codeDeclarant, DateTime? startDate, DateTime? endDate, string keyword)
        {
            if (codeDeclarant == 0) throw new ArgumentException("No codeDeclarant is supplied !!");
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetSuspendedAuthorizationsForDeclarant(codeDeclarant, startDate, endDate, keyword);
        }

        public List<GetAuthorisationsForDirector_Result> GetAuthorisationsForDirector(string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetAuthorisationsForDirector(keyword, startDate, endDate);
        }

        public List<GetAuthorizationMaterialsAndPEGrades_Result> GetAuthorizationMaterialsAndPEGrades(int idAuthorization)
        {
            return Db.GetAuthorizationMaterialsAndPEGrades(idAuthorization);
        }

        public List<GetAuthorizationMaterials_Result> GetAuthorizationMaterials(int idAuthorization)
        {
            return Db.GetAuthorizationMaterials(idAuthorization);
        }

        public List<GetAuthorizationPEGrades_Result> GetAuthorizationPEGrades(int idAuthorization)
        {
            return Db.GetAuthorizationPEGrades(idAuthorization);
        }


        #endregion

        #region Stores

        public List<Store> GetStoresByCodeDeclarant(int codeDeclarant)
        {
            return Db.GetStoresByCodeDeclarant(codeDeclarant);
        }

        public List<Store> GetStores(int codeDeclarant)
        {
            return Db.GetStores(codeDeclarant);
        }

        public Store AddStore(Store store)
        {
            return Db.AddStore(store);
        }

        public void RemoveStore(int id)
        {
            var s = this.GetStoreById(id);
            if (s == null) throw new Exception("Couldn't find store with the supplied id in database!!");
            Db.RemoveStore(s);
        }

        public void RemoveStores(List<Store> Stores)
        {
            Db.RemoveStores(Stores);           
        }
        public Store GetStoreById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetStoreById(id);
        }

        public Store GetStoreByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetStoreByName(name);
        }

        public void UpdateStore(Store store)
        {
            Db.UpdateStore(store);
        }

        public List<Store> GetStoresByLegalsInformationsIds(List<int> ids)
        {
            return Db.GetStoresByLegalsInformationsIds(ids);
        }

        #endregion


        #region LegalInformation

        public LegalInformation AddLegalInformation(LegalInformation legalInformation)
        {
            return Db.AddLegalInformation(legalInformation);
        }

        public LegalInformation GetLegalInformationById(int id)
        {
            if (id == 0) throw new Exception("The para is null;");
            return Db.GetLegalInformationById(id);
        }

        public LegalInformation UpdateLegalInformation(LegalInformation legalInformation)
        {
            return Db.UpdateLegalInformation(legalInformation);
        }

        #endregion

        #region CompanyActivities

        public CompanyActivity AddCompanyActivity(CompanyActivity companyActivity)
        {
            return Db.AddCompanyActivity(companyActivity);
        }

        public CompanyActivity GetCompanyActivityById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetCompanyActivityById(id);
        }

        public void UpdateCompanyActivity(CompanyActivity companyActivity)
        {
            Db.UpdateCompanyActivity(companyActivity);
        }

        #endregion

        #region Factories

        public List<Factory> GetFactoriesByCodeDeclarant(int codeDeclarant)
        {
            return Db.GetFactoriesByCodeDeclarant(codeDeclarant);
        }

        public List<Factory> GetFactories(int codeDeclarant)
        {
            return Db.GetFactories(codeDeclarant);
        }

        public Factory AddFactory(Factory factory)
        {
            return Db.AddFactory(factory);
        }

        public void RemoveFactory(int id)
        {
            var f = this.GetFactoryById(id);
            if (f == null) throw new Exception("Couldn't find factory with the supplied id in database!!");
            Db.RemoveFactory(f);
        }
        public void RemoveFactories(List<Factory> Factorys)
        {
            Db.RemoveFactories(Factorys);         
        }
        public Factory GetFactoryById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetFactoryById(id);
        }

        public Factory GetFactoryByNameAndCodeDeclarationLegalInformations(string name, int id)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetFactoryByNameAndCodeDeclarationLegalInformations(name, id);
        }

        public void UpdateFactory(Factory factory)
        {
            Db.UpdateFactory(factory);
        }

        public List<Factory> GetFactoriesByLegalsInformationsIds(List<int> ids)
        {
            return Db.GetFactoriesByLegalsInformationsIds(ids);
        }

        #endregion

        #region DocumentTypes

        public List<DocumentType> GetDocumentTypeByOperatorType(int codeOperatorType)
        {
            if (codeOperatorType == 0) throw new ArgumentException("Para is null !!");
            return Db.GetDocumentTypeByOperatorType(codeOperatorType);
        }

        public List<DocumentType> GetDocumentTypeForBagConsumer()
        {
            return Db.GetDocumentTypeForBagConsumer();
        }

        public DocumentType GetDocumentTypeByName(string name)
        {
            return Db.GetDocumentTypeByName(name);
        }

        #endregion

        #region Documents

        public void RemoveDocuments(List<Document> documents)
        {
            var documentsDb = this.GetDocumentsByIds(documents.Select(x => x.ID).ToList());
            if (documentsDb.Count > 0) Db.RemoveDocuments(documentsDb);
        }

        public List<Document> GetDocumentsByIds(List<int> ids)
        {
            return Db.GetDocumentsByIds(ids);
        }
        public Document GetDocumentsById(int id)
        {
            return Db.GetDocumentsById(id);
        }
        public Document AddDocument(Document document)
        {
            return Db.AddDocument(document);
        }

        public List<int> GetIdsDeclarationHavingTreatedDocuments(List<int> declarationsIds)
        {
            return Db.GetIdsDeclarationHavingTreatedDocuments(declarationsIds);
        }

        public List<Document> GetDocumentsByOperator(int codeOperator)
        {
            return Db.GetDocumentsByOperator(codeOperator);
        }

        public Document GetCertificatePathOfValidatedOperator(int codeOperator)
        {
            return Db.GetCertificatePathOfValidatedOperator(codeOperator);
        }

        public void UpdateOperatorDocuments(int IdOperator, List<Document> documents)
        {
            Db.UpdateOperatorDocuments(IdOperator, documents);
        }

        public void UpdateDocuments(List<Document> documents)
        {
            Db.UpdateDocuments(documents);
        }
        public void UpdateDocument()
        {
            Db.UpdateDocument();
        }
        #endregion

        #region BagTypes

        public BagType GetBagTypeById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetBagTypeById(id);
        }

        public List<BagType> GetBagTypes()
        {
            return Db.GetBagTypes();
        }

        public BagType AddBagType(BagType bagType)
        {
            return Db.AddBagType(bagType);
        }

        #endregion

        #region Usages

        public Usage GetUsageById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetUsageById(id);
        }

        public List<Usage> GetUsages()
        {
            return Db.GetUsages();
        }

        #endregion

        #region SourceSupplyOfPBag

        public List<SourceSupplyOfPBag> GetSourceSupplyOfPBags()
        {
            return Db.GetSourceSupplyOfPBags();
        }

        #endregion

        #region PlasticBagImportersActivities

        public void RemovePlasticBagImportersActivities(List<PlasticBagImportersActivity> activities)
        {
            var activitiesDb = this.GetPlasticBagImportersActivitiesByIds(activities.Select(x => x.Id).ToList());
            if (activitiesDb.Count > 0) Db.RemovePlasticBagImportersActivities(activitiesDb);
        }

        public List<PlasticBagImportersActivity> GetPlasticBagImportersActivitiesByIds(List<int> ids)
        {
            return Db.GetPlasticBagImportersActivitiesByIds(ids);
        }

        #endregion

        #region PlasticBagExportersActivities


        public void RemovePlasticBagExportersActivities(List<PlasticBagExportersActivity> activities)
        {
            var activitiesDb = this.GetPlasticBagExportersActivitiesByIds(activities.Select(x => x.Id).ToList());
            if (activitiesDb.Count > 0) Db.RemovePlasticBagExportersActivities(activitiesDb);
        }

        public List<PlasticBagExportersActivity> GetPlasticBagExportersActivitiesByIds(List<int> ids)
        {
            return Db.GetPlasticBagExportersActivitiesByIds(ids);
        }

        #endregion

        #region GetSourceSupplyOfRawMaterial

        public List<SourceSupplyOfRawMaterial> GetSourceSupplyOfRawMaterial()
        {
            return Db.GetSourceSupplyOfRawMaterial();
        }

        #endregion

        #region Materials

        public List<Material> GetMaterials(bool? ofTransformers = null, bool? ofRecyclers = null)
        {
            var materials = Db.GetMaterials();
            if (ofTransformers.HasValue)
                return materials.Where(x => x.OfTransformers == ofTransformers.Value).ToList();
            return ofRecyclers.HasValue ? materials.Where(x => x.OfRecyclers == ofRecyclers.Value).ToList() : materials;
        }

        public List<Material> GetMaterialsByIds(List<int> ids)
        {
            return Db.GetMaterialsByIds(ids);
        }

        public void AddMaterials(List<Material> materials)
        {
            Db.AddMaterials(materials);
        }

        public List<Material> GetMaterialByOperrator(int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            return Db.GetMaterialByOperrator(codeOperator);
        }

        #endregion

        #region MechanismActivity

        public List<MechanismActivity> GetMechanismActivities()
        {
            return Db.GetMechanismActivities();
        }

        public MechanismActivity AddMechanismActivity(MechanismActivity mechanismActivity)
        {
            return Db.AddMechanismActivity(mechanismActivity);
        }

        #endregion

        #region Products

        public List<Product> GetProducts(bool? ofTransformers = null, bool? ofRecyclers = null)
        {
            var products = Db.GetProducts();
            if (ofTransformers.HasValue)
                return products.Where(x => x.OfTransformers == ofTransformers.Value).ToList();
            return ofRecyclers.HasValue ? products.Where(x => x.OfRecyclers == ofRecyclers.Value).ToList() : products;
        }

        public Product AddProduct(Product product)
        {
            return Db.AddProduct(product);
        }

        #endregion

        #region MechanismHangar
        public void RemoveMechanismHangars(List<MechanismHangar> mechanisms)
        {
            var mechanismsDb = this.GetMechanismHangarsByIds(mechanisms.Select(x => x.Id).ToList());
            if(mechanismsDb.Count>0) Db.RemoveMechanismHangars(mechanismsDb);
        }

        public List<MechanismHangar> GetMechanismHangarsByIds(List<int> ids)
        {
            return Db.GetMechanismHangarsByIds(ids);
        }

        #endregion

        #region MechanismHangar
        public void RemoveManufacturedProducts(List<ManufacturedProduct> manufacturedProduct)
        {
            var manufacturedProductDb = this.GetManufacturedProductsByIds(manufacturedProduct.Select(x => x.Id).ToList());
            if (manufacturedProductDb.Count > 0) Db.RemoveManufacturedProducts(manufacturedProductDb);
        }

        public List<ManufacturedProduct> GetManufacturedProductsByIds(List<int> ids)
        {
            return Db.GetManufacturedProductsByIds(ids);
        }

        #endregion

        #region RawMaterialSupplies

        public List<RawMaterialSupply> GetRawMaterialSupplies()
        {
            return Db.GetRawMaterialSupplies();
        }

        #endregion

        #region SourceOfRecycledRawMaterials

        public List<SourceOfRecycledRawMaterial> GetSourceOfRecycledRawMaterials()
        {
            return Db.GetSourceOfRecycledRawMaterials();
        }

        #endregion

        #region Notification

        public void SendNotificationRequiresValidation(string declarantName, Enumerations.OperatorTypes operatorTypes, string companyName, string ice)
        {
            var operatorType = string.Empty;
            switch (operatorTypes)
            {
                case Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    operatorType = "Importateurs et exportateurs des sacs en plastique";
                    break;
                case Enumerations.OperatorTypes.PlasticsRecyclers:
                    operatorType = "Recycleurs du plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialDistributors:
                    operatorType = "Importateurs distributeurs de la matière première en plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialTransformers:
                    operatorType = "Transformateurs de la matière première plastique";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operatorTypes), operatorTypes, null);
            }
            var agents = this.GetUsersByRole(HelperClass.CadreDsasd);
            var emails = agents.Select(x => x.Email).Aggregate((i, j) => i + ';' + j);
            if (!string.IsNullOrWhiteSpace(emails))
                new EmailingClass().SendNotification_RequiresValidation(declarantName, operatorType, companyName,
                    ice, emails);
        }

        public void SendNotificationAuthorizationRequestValidation(string declarantName, Enumerations.OperatorTypes operatorTypes, string companyName, string ice)
        {
            var operatorType = string.Empty;
            switch (operatorTypes)
            {
                case Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    operatorType = "Importateurs et exportateurs des sacs en plastique";
                    break;
                case Enumerations.OperatorTypes.PlasticsRecyclers:
                    operatorType = "Recycleurs du plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialDistributors:
                    operatorType = "Importateurs distributeurs de la matière première en plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialTransformers:
                    operatorType = "Transformateurs de la matière première plastique";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operatorTypes), operatorTypes, null);
            }
            var agents = this.GetUsersByRole(HelperClass.CadreDsasd);
            var emails = agents.Select(x => x.Email).Aggregate((i, j) => i + ';' + j);
            if (!string.IsNullOrWhiteSpace(emails))
                new EmailingClass().SendNotification_AuthorizationRequestValidation(declarantName, operatorType, companyName,
                    ice, emails);
        }

        public void SendNotificationModificationRequiresValidation(string declarantName, Enumerations.OperatorTypes operatorTypes, string companyName, string ice)
        {
            var operatorType = string.Empty;
            switch (operatorTypes)
            {
                case Enumerations.OperatorTypes.ImportersAndExportersOfPlasticBags:
                    operatorType = "Importateurs et exportateurs des sacs en plastique";
                    break;
                case Enumerations.OperatorTypes.PlasticsRecyclers:
                    operatorType = "Recycleurs du plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialDistributors:
                    operatorType = "Importateurs distributeurs de la matière première en plastique";
                    break;
                case Enumerations.OperatorTypes.RawMaterialTransformers:
                    operatorType = "Transformateurs de la matière première plastique";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operatorTypes), operatorTypes, null);
            }
            var agents = this.GetUsersByRole(HelperClass.CadreDsasd);
            var emails = agents.Select(x => x.Email).Aggregate((i, j) => i + ';' + j);
            if (!string.IsNullOrWhiteSpace(emails))
                new EmailingClass().SendNotification_RequiresValidationOfModification(declarantName, operatorType, companyName,
                    ice, emails);
        }

        #endregion

        #region DeclarationTotalPBagsManufacturedOrImportedDetail

        public List<DeclarationTotalPBagsManufacturedOrImportedDetail> GetDeclarationsTotalPBagsDetailsByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetDeclarationsTotalPBagsDetailsByYearAndImporter(codeYear, codeOperator);
        }

        public DeclarationTotalPBagsManufacturedOrImported GetDeclarationTotalPBagsByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetDeclarationTotalPBagsByYearAndImporter(codeYear, codeOperator);
        }

        public List<DeclarationTotalPBagsManufacturedOrImported> GetDeclarationTotalPBagsByYearAndImporter(int codeYear)
        {
            return Db.GetDeclarationTotalPBagsByYearAndImporter(codeYear);
        }

        public DeclarationTotalPBagsManufacturedOrImportedDetail GetDeclarationTotalPBagsByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetDeclarationTotalPBagsByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public DeclarationTotalPBagsManufacturedOrImportedDetail UpdateDeclarationTotalPBagsByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetDeclarationTotalPBagsByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdateDeclarationTotalPBagsByCodeDTypeAndMonth(declaration, value);
        }

        public List<DeclarationTotalPBagsManufacturedOrImportedTypesPBag> GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(int codeYear, int codeOperator)
        {
            return Db.GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(codeYear, codeOperator);
        }

        public DeclarationTotalPBagsManufacturedOrImportedDetail AddDeclarationTotalPBagsManufacturedOrImportedDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new DeclarationTotalPBagsManufacturedOrImportedDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddDeclarationTotalPBagsManufacturedOrImportedDetail(declaration);

            return declaration;
        }

        #endregion

        #region DeclarationTotalPBagsSalesDetail

        public DeclarationTotalPBagsSale GetDeclarationTotalPBagsSale(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationTotalPBagsSale(codeYear, codeOperator);
        }

        public List<DeclarationTotalPBagsSale> GetDeclarationTotalPBagsSale(int codeYear)
        {
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationTotalPBagsSale(codeYear);
        }

        public List<DeclarationTotalPBagsSalesDetail> GetDeclarationTotalPBagsSalesDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationTotalPBagsSalesDetailByYearAndImporter(codeYear, codeOperator);
        }

        public DeclarationTotalPBagsSalesDetail GetDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public DeclarationTotalPBagsSalesDetail UpdateDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No GetDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdateDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth(declaration, value);
        }

        public DeclarationTotalPBagsSalesDetail AddDeclarationTotalPBagsSalesDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new DeclarationTotalPBagsSalesDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddDeclarationTotalPBagsSalesDetail(declaration);

            return declaration;
        }

        #endregion

        #region DeclarationFinalStockOfPBagsDetail

        public List<DeclarationFinalStockOfPBagsDetail> GetDeclarationFinalStockOfPBagsDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetDeclarationFinalStockOfPBagsDetailByYearAndImporter(codeYear, codeOperator);
        }

        public DeclarationFinalStockOfPBagsDetail GetDeclarationFinalStockOfPBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetDeclarationFinalStockOfPBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public DeclarationFinalStockOfPBagsDetail UpdateDeclarationFinalStockOfPBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetDeclarationFinalStockOfPBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No GetDeclarationTotalPBagsSalesDetailByCodeDTypeAndMonth with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdateDeclarationFinalStockOfPBagsDetailByCodeDTypeAndMonth(declaration, value);
        }

        public DeclarationFinalStockOfPBagsDetail AddDeclarationFinalStockOfPBagsDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new DeclarationFinalStockOfPBagsDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };

            Db.AddDeclarationFinalStockOfPBagsDetaill(declaration);

            return declaration;
        }

        public DeclarationFinalStockOfPBag GetDeclarationFinalStockOfPBag(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationFinalStockOfPBag(codeYear, codeOperator);
        }

        public List<DeclarationFinalStockOfPBag> GetDeclarationFinalStockOfPBag(int codeYear)
        {
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationFinalStockOfPBag(codeYear);
        }

        #endregion

        #region DeclarationTotalPBagsManufacturedOrImportedTypesPBag

        public DeclarationTotalPBagsManufacturedOrImportedTypesPBag UpdateDeclarationTotalPBagsManufacturedOrImportedTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedTypesPBag with the supplied id was found in database !");

            Db.UpdateDeclarationTotalPBagsManufacturedOrImportedTypesPBag(declaration, type);

            return declaration;
        }

        public void AddDeclarationTotalPBagsManufacturedOrImportedTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddDeclarationTotalPBagsManufacturedOrImportedTypesPBag(codeYear, codeOperator, type);
        }

        public DeclarationTotalPBagsManufacturedOrImportedTypesPBag GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(codeYear, codeOperator, type);
        }

        public void DeleteDeclarationTotalPBagsManufacturedOrImportedTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationTotalPBagsManufacturedOrImportedTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedTypesPBag with the supplied id was found in database !");

            Db.DeleteDeclarationTotalPBagsManufacturedOrImportedTypesPBag(declaration);
        }

        #endregion

        #region DeclarationTotalPBagsSalesTypesPBag

        public DeclarationTotalPBagsSalesTypesPBag UpdateDeclarationTotalPBagsSalesTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationTotalPBagsSalesTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsSalesTypesPBag with the supplied id was found in database !");

            Db.UpdateDeclarationTotalPBagsSalesTypesPBag(declaration, type);

            return declaration;
        }

        public void AddDeclarationTotalPBagsSalesTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddDeclarationTotalPBagsSalesTypesPBag(codeYear, codeOperator, type);
        }

        public DeclarationTotalPBagsSalesTypesPBag GetDeclarationTotalPBagsSalesTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationTotalPBagsSalesTypesPBag(codeYear, codeOperator, type);
        }

        public void DeleteDeclarationTotalPBagsSalesTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationTotalPBagsSalesTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsSalesTypesPBag with the supplied id was found in database !");

            Db.DeleteDeclarationTotalPBagsSalesTypesPBag(declaration);
        }

        #endregion

        #region DeclarationFinalStockOfPBagsTypesPBag

        public DeclarationFinalStockOfPBagsTypesPBag UpdateDeclarationFinalStockOfPBagsTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationFinalStockOfPBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationFinalStockOfPBagsTypesPBag with the supplied id was found in database !");

            Db.UpdateDeclarationFinalStockOfPBagsTypesPBag(declaration, type);

            return declaration;
        }

        public void AddDeclarationFinalStockOfPBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddDeclarationFinalStockOfPBagsTypesPBag(codeYear, codeOperator, type);
        }

        public DeclarationFinalStockOfPBagsTypesPBag GetDeclarationFinalStockOfPBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetDeclarationFinalStockOfPBagsTypesPBag(codeYear, codeOperator, type);
        }

        public void DeleteDeclarationFinalStockOfPBagsTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetDeclarationFinalStockOfPBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationFinalStockOfPBagsTypesPBag with the supplied id was found in database !");

            Db.DeleteDeclarationFinalStockOfPBagsTypesPBag(declaration);
        }

        #endregion


        #region ImportedIndustrialBags

        public PBUsersImportedIBagsTypesPBag UpdatePbUsersImportedIBagsTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersImportedIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No GetPBUsersImportedIBagsTypesPBag with the supplied id was found in database !");

            Db.UpdatePbUsersImportedIBagsTypesPBag(declaration, type);

            return declaration;
        }

        public void AddPbUsersImportedIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddPbUsersImportedIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public PBUsersImportedIBagsTypesPBag GetPbUsersImportedIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetPbUsersImportedIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public void DeletePbUsersImportedIBagsTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersImportedIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedTypesPBag with the supplied id was found in database !");

            Db.DeletePbUsersImportedIBagsTypesPBag(declaration);
        }

        public PBUsersImportedIBagsDetail UpdatePbUsersImportedIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetPbUsersImportedIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdatePbUsersImportedIBagsDetailByCodeDTypeAndMonth(declaration, value);
        }

        public PBUsersImportedIBagsDetail GetPbUsersImportedIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetPbUsersImportedIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public PBUsersImportedIBagsDetail AddPbUsersImportedIBagsDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new PBUsersImportedIBagsDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddPbUsersImportedIBagsDetail(declaration);

            return declaration;
        }

        public PBUsersImportedIBag GetPbUsersImportedIBagByYearAndConsumer(int codeYear, int codeConsumer)
        {
            return Db.GetPbUsersImportedIBagByYearAndConsumer(codeYear, codeConsumer);
        }

        #endregion

        #region PBUsersDeclarationLocalPurchasesOfIBagsTypesPBag

        public PBUsersDeclarationLocalPurchasesOfIBagsTypesPBag UpdatePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No GetPBUsersImportedIBagsTypesPBag with the supplied id was found in database !");

            Db.UpdatePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(declaration, type);

            return declaration;
        }

        public void AddPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public PBUsersDeclarationLocalPurchasesOfIBagsTypesPBag GetPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public void DeletePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedTypesPBag with the supplied id was found in database !");

            Db.DeletePbUsersDeclarationLocalPurchasesOfIBagsTypesPBag(declaration);
        }

        public PBUsersDeclarationLocalPurchasesOfIBagsDetail UpdatePbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetPbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdatePbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(declaration, value);
        }

        public PBUsersDeclarationLocalPurchasesOfIBagsDetail GetPbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetPbUsersDeclarationLocalPurchasesOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public PBUsersDeclarationLocalPurchasesOfIBagsDetail AddPbUsersDeclarationLocalPurchasesOfIBagsDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new PBUsersDeclarationLocalPurchasesOfIBagsDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddPbUsersDeclarationLocalPurchasesOfIBagsDetail(declaration);

            return declaration;
        }

        public PBUsersDeclarationLocalPurchasesOfIBag GetPbUsersDeclarationLocalPurchasesOfIBagByYearAndConsumer(int codeYear, int codeConsumer)
        {
            return Db.GetPbUsersDeclarationLocalPurchasesOfIBagByYearAndConsumer(codeYear, codeConsumer);
        }

        #endregion

        #region StockOfIndustrialBags

        public PBUsersDeclarationStockOfIBagsTypesPBag UpdatePbUsersDeclarationStockOfIBagsTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationStockOfIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No GetPBUsersImportedIBagsTypesPBag with the supplied id was found in database !");

            Db.UpdatePbUsersDeclarationStockOfIBagsTypesPBag(declaration, type);

            return declaration;
        }

        public void AddPbUsersDeclarationStockOfIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddPbUsersDeclarationStockOfIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public PBUsersDeclarationStockOfIBagsTypesPBag GetPbUsersDeclarationStockOfIBagsTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetPbUsersDeclarationStockOfIBagsTypesPBag(codeYear, codeOperator, type);
        }

        public void DeletePbUsersDeclarationStockOfIBagsTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationStockOfIBagsTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedTypesPBag with the supplied id was found in database !");

            Db.DeletePbUsersDeclarationStockOfIBagsTypesPBag(declaration);
        }

        public PBUsersDeclarationStockOfIBagsDetail UpdatePbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetPbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdatePbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(declaration, value);
        }

        public PBUsersDeclarationStockOfIBagsDetail GetPbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetPbUsersDeclarationStockOfIBagsDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public PBUsersDeclarationStockOfIBagsDetail AddPbUsersDeclarationStockOfIBagsDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new PBUsersDeclarationStockOfIBagsDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddPbUsersDeclarationStockOfIBagsDetail(declaration);

            return declaration;
        }

        public PBUsersDeclarationStockOfIBag GetPbUsersDeclarationStockOfIBagByYearAndConsumer(int codeYear, int codeConsumer)
        {
            return Db.GetPbUsersDeclarationStockOfIBagByYearAndConsumer(codeYear, codeConsumer);
        }

        #endregion

        #region IndustrialBagsConsumedForPackaging

        public PBUsersDeclarationIBagsConsumedForPackagingTypesPBag UpdatePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No PBUsersDeclarationIBagsConsumedForPackagingTypesPBag with the supplied id was found in database !");

            Db.UpdatePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(declaration, type);

            return declaration;
        }

        public void AddPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeYear, codeOperator, type);
        }

        public PBUsersDeclarationIBagsConsumedForPackagingTypesPBag GetPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeYear, codeOperator, type);
        }

        public void DeletePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersDeclarationIBagsConsumedForPackagingTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeletePBUsersDeclarationIBagsConsumedForPackagingTypesPBag with the supplied id was found in database !");

            Db.DeletePbUsersDeclarationIBagsConsumedForPackagingTypesPBag(declaration);
        }

        public PBUsersDeclarationIBagsConsumedForPackagingDetail UpdatePbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetPbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdatePbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(declaration, value);
        }

        public PBUsersDeclarationIBagsConsumedForPackagingDetail GetPbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetPbUsersDeclarationIBagsConsumedForPackagingDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public PBUsersDeclarationIBagsConsumedForPackagingDetail AddPbUsersDeclarationIBagsConsumedForPackagingDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new PBUsersDeclarationIBagsConsumedForPackagingDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddPbUsersDeclarationIBagsConsumedForPackagingDetail(declaration);

            return declaration;
        }

        public PBUsersDeclarationIBagsConsumedForPackaging GetPbUsersIBagsConsumedForPackagingByYearAndConsumer(int codeYear, int codeConsumer)
        {
            return Db.GetPbUsersIBagsConsumedForPackagingByYearAndConsumer(codeYear, codeConsumer);
        }

        #endregion

        #region IndustrialBagsConsumedPerFinishedProductPackaged

        public PBUsersIBagsConsumedPerFinishedProductPackagedTypesPBag UpdatePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(int codeDeclaration, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No PBUsersIBagsConsumedPerFinishedProductPackagedTypesPBag with the supplied id was found in database !");

            Db.UpdatePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(declaration, type);

            return declaration;
        }

        public void AddPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeYear, codeOperator, type);
        }

        public PBUsersIBagsConsumedPerFinishedProductPackagedTypesPBag GetPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(int codeYear, int codeOperator, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("The para is null", "type");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeYear, codeOperator, type);
        }

        public void DeletePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(int codeDeclaration)
        {
            if (codeDeclaration == 0) throw new ArgumentException("The para is null", "codeDeclaration");

            var declaration = Db.GetPbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(codeDeclaration);
            if (declaration == null) throw new Exception("No DeletePBUsersDeclarationIBagsConsumedForPackagingTypesPBag with the supplied id was found in database !");

            Db.DeletePbUsersIBagsConsumedPerFinishedProductPackagedTypesPBag(declaration);
        }

        public PBUsersIBagsConsumedPerFinishedProductPackagedDetail UpdatePbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetPbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
            if (declaration == null) throw new Exception("No DeclarationTotalPBagsManufacturedOrImportedDetail with the supplied codeDeclarationTypePBags and codeMonth was found in database !!");

            return Db.UpdatePbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(declaration, value);
        }

        public PBUsersIBagsConsumedPerFinishedProductPackagedDetail GetPbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(int codeDeclarationTypePBags, int codeMonth)
        {
            if (codeDeclarationTypePBags == 0) throw new ArgumentException("The codeDeclarationTypePBags is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetPbUsersIBagsConsumedPerFinishedProductPackagedDetailByCodeDTypeAndMonth(codeDeclarationTypePBags, codeMonth);
        }

        public PBUsersIBagsConsumedPerFinishedProductPackagedDetail AddPbUsersIBagsConsumedPerFinishedProductPackagedDetail(int codeDeclarationTypePBags, int codeMonth, double value)
        {
            var declaration = new PBUsersIBagsConsumedPerFinishedProductPackagedDetail
            {
                CodeDeclarationTypePBags = codeDeclarationTypePBags,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddPbUsersIBagsConsumedPerFinishedProductPackagedDetail(declaration);

            return declaration;
        }

        public PBUsersIBagsConsumedPerFinishedProductPackaged GetPbUsersIBagsConsumedPerFinishedProductPackagedByYearAndConsumer(int codeYear, int codeConsumer)
        {
            return Db.GetPbUsersIBagsConsumedPerFinishedProductPackagedByYearAndConsumer(codeYear, codeConsumer);
        }

        #endregion

        #region Regions

        public Region GetRegionById(int id)
        {
            return Db.GetRegionById(id);
        }
        public List<Region> GetRegions()
        {
            return Db.GetRegions();
        }

        #endregion

        #region Provinces
        public List<Province> GetProvinces()
        {
            return Db.GetProvinces();
        }
        public Province GetProvinceById(int id)
        {
            return Db.GetProvinceById(id);
        }
        public List<Province> GetProvincesByRegion(int code)
        {
            if (code == 0) throw new ArgumentException("The code is null");
            return Db.GetProvincesByRegion(code);
        }

        #endregion

        #region Communes
        public List<Commune> GetCommunes()
        {
            return Db.GetCommunes();
        }
        public Commune GetCommuneById(int id)
        {
            return Db.GetCommuneById(id);
        }
        public List<Commune> GetCommunesByProvince(int code)
        {
            if (code == 0) throw new ArgumentException("The code is null");
            return Db.GetCommunesByProvince(code);
        }

        #endregion

        #region DocumentsToDownload

        public List<DocumentsToDownload> GetDocumentsToDownload(bool forEveryone = true)
        {
            return Db.GetDocumentsToDownload(forEveryone);
        }

        public DocumentsToDownload GetDocumentById(int id)
        {
            if (id == 0) throw new ArgumentException("No id was supplied !", "id");
            return Db.GetDocumentById(id);
        }

        public DocumentsToDownload AddDocumentToDownload(DocumentsToDownload document)
        {
            return Db.AddDocumentToDownload(document);
        }

        public bool removeDocumentToDownload(int codeDocumentToDownload)
        {
            if (codeDocumentToDownload == 0) throw new ArgumentException("The para is null : codeDocumentToDownload");
            return Db.removeDocumentToDownload(codeDocumentToDownload);
        }
        #endregion

        #region Year

        public List<Year> GetYears()
        {
            return Db.GetYears();
        }

        public Year GetYearByName(int name)
        {
            if (name == 0) throw new Exception("The para is null");
            return Db.GetYearByName(name);
        }

        #endregion

        #region Months

        public Month GetMonthById(int id)
        {
            if (id == 0) throw new Exception("The para is null");
            return Db.GetMonthById(id);
        }

        public List<Month> GetMonths()
        {
            return Db.GetMonths();
        }

        #endregion

        #region Countries

        public Country GetCountryById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetCountryById(id);
        }

        public List<Country> GetCountries()
        {
            return Db.GetCountries();
        }

        #endregion

        #region DeclarationImportOperationsOfPBagsDetails

        public DeclarationImportOperationsOfPBagsDetail AddDeclarationImportOperationsOfPBagsDetail(int codeYear, int codeOperator, DeclarationImportOperationsOfPBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddDeclarationImportOperationsOfPBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public DeclarationImportOperationsOfPBagsDetail GetDeclarationImportOperationsOfPBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetDeclarationImportOperationsOfPBagsDetailById(id);
        }

        public void UpdateDeclarationImportOperationsOfPBagsDetail(int codeDeclarationToUpdate, DeclarationImportOperationsOfPBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetDeclarationImportOperationsOfPBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No DeclarationImportOperationsOfPBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeCurrency = declaration.CodeCurrency;
            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CodeUsage = declaration.CodeUsage;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.Date = declaration.Date;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.InvoiceAmount = declaration.InvoiceAmount;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.NPermanentMICEVNNotice = declaration.NPermanentMICEVNNotice;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;

            Db.UpdateDeclarationImportOperationsOfPBagsDetail(declarationToUpdate);
        }

        public void DeleteDeclarationImportOperationsOfPBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetDeclarationImportOperationsOfPBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No DeclarationImportOperationsOfPBagsDetail with the supplied id was found in database !");

            Db.DeleteDeclarationImportOperationsOfPBagsDetail(declarationToDelete);
        }

        #endregion

        #region DeclarationImportOperationsOfPBags

        public DeclarationImportOperationsOfPBag GetDeclarationImportOperationsOfPBagByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetDeclarationImportOperationsOfPBagByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Currencies

        public List<Currency> GetCurrencies()
        {
            return Db.GetCurrencies();
        }

        #endregion

        #region DeclarationPBagsManufacturingProcessDetails

        public DeclarationPBagsManufacturingProcessDetail AddDeclarationPBagsManufacturingProcessDetail(int codeYear, int codeOperator, DeclarationPBagsManufacturingProcessDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddDeclarationPBagsManufacturingProcessDetail(codeYear, codeOperator, declarationDetail);
        }

        public DeclarationPBagsManufacturingProcessDetail GetDeclarationPBagsManufacturingProcessDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetDeclarationPBagsManufacturingProcessDetailById(id);
        }

        public void UpdateDeclarationPBagsManufacturingProcessDetail(int codeDeclarationToUpdate, DeclarationPBagsManufacturingProcessDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetDeclarationPBagsManufacturingProcessDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No DeclarationImportOperationsOfPBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeRawMaterialTypeConsumed = declaration.CodeRawMaterialTypeConsumed;
            declarationToUpdate.AmountOfRawMaterialConsumed_T = declaration.AmountOfRawMaterialConsumed_T;
            declarationToUpdate.PBagDesignation = declaration.PBagDesignation;
            declarationToUpdate.Quantity_T = declaration.Quantity_T;

            Db.UpdateDeclarationPBagsManufacturingProcessDetail(declarationToUpdate);
        }

        public void DeleteDeclarationPBagsManufacturingProcessDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetDeclarationPBagsManufacturingProcessDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No DeclarationPBagsManufacturingProcessDetail with the supplied id was found in database !");

            Db.DeleteDeclarationPBagsManufacturingProcessDetail(declarationToDelete);
        }

        #endregion

        #region DeclarationPBagsManufacturingProcesses

        public DeclarationPBagsManufacturingProcess GetDeclarationPBagsManufacturingProcessByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetDeclarationPBagsManufacturingProcessByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region DeclarationFinalSalesOfPBagsDetails

        public DeclarationFinalSalesOfPBagsDetail AddDeclarationFinalSalesOfPBagsDetail(int codeYear, int codeOperator, DeclarationFinalSalesOfPBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddDeclarationFinalSalesOfPBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public DeclarationFinalSalesOfPBagsDetail GetDeclarationFinalSalesOfPBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetDeclarationFinalSalesOfPBagsDetailById(id);
        }

        public void UpdateDeclarationFinalSalesOfPBagsDetail(int codeDeclarationToUpdate, DeclarationFinalSalesOfPBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetDeclarationFinalSalesOfPBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No DeclarationFinalSalesOfPBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.CodeUsage = declaration.CodeUsage;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.OrderReceiptNumber = declaration.OrderReceiptNumber;
            declarationToUpdate.PBagDesignation = declaration.PBagDesignation;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity = declaration.Quantity;
            declarationToUpdate.SaleDate = declaration.SaleDate;



            Db.UpdateDeclarationFinalSalesOfPBagsDetail(declarationToUpdate);
        }

        public void DeleteDeclarationFinalSalesOfPBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetDeclarationFinalSalesOfPBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No DeclarationFinalSalesOfPBagsDetail with the supplied id was found in database !");

            Db.DeleteDeclarationFinalSalesOfPBagsDetail(declarationToDelete);
        }

        #endregion

        #region DeclarationFinalSalesOfPBags

        public DeclarationFinalSalesOfPBag GetDeclarationFinalSalesOfPBagByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetDeclarationFinalSalesOfPBagByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Clients
        public List<Client> GetClients()
        {
            return Db.GetClients();
        }

        public Client AddClient(Client client)
        {
            return Db.AddClient(client);
        }

        public Client GetClientById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetClientById(id);
        }

        public Client GetClientByIce(int ice)
        {
            if (ice == 0) throw new ArgumentException("The para is null : ice");
            return Db.GetClientByIce(ice);
        }

        #endregion

        #region Suppliers
        public List<Supplier> GetSuppliers()
        {
            return Db.GetSuppliers();
        }

        public Supplier AddSupplier(Supplier supplier)
        {
            return Db.AddSupplier(supplier);
        }

        public Supplier GetSupplierById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetSupplierById(id);
        }

        public Supplier GetSupplierByIce(int ice)
        {
            if (ice == 0) throw new ArgumentException("The para is null : ice");
            return Db.GetSupplierByIce(ice);
        }

        #endregion

        #region PerformanceBondTypes

        public List<PerformanceBondType> GetPerformanceBondTypes()
        {
            return Db.GetPerformanceBondTypes();
        }

        #endregion

        #region PBUsersDeclarationImportOperationsOfPBagsDetails

        public PBUsersDeclarationImportOperationsOfPBagsDetail AddPbUsersDeclarationImportOperationsOfPBagsDetail(int codeYear, int codeOperator, PBUsersDeclarationImportOperationsOfPBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddPbUsersDeclarationImportOperationsOfPBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public PBUsersDeclarationImportOperationsOfPBagsDetail GetPbUsersDeclarationImportOperationsOfPBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetPbUsersDeclarationImportOperationsOfPBagsDetailById(id);
        }

        public void UpdatePbUsersDeclarationImportOperationsOfPBagsDetail(int codeDeclarationToUpdate, PBUsersDeclarationImportOperationsOfPBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetPbUsersDeclarationImportOperationsOfPBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No PBUsersDeclarationImportOperationsOfPBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeCurrency = declaration.CodeCurrency;
            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CodeUsage = declaration.CodeUsage;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.Date = declaration.Date;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.InvoiceAmount = declaration.InvoiceAmount;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.NPermanentMICEVNNotice = declaration.NPermanentMICEVNNotice;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;

            Db.UpdatePbUsersDeclarationImportOperationsOfPBagsDetail(declarationToUpdate);
        }

        public void DeletePbUsersDeclarationImportOperationsOfPBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetPbUsersDeclarationImportOperationsOfPBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No PBUsersDeclarationImportOperationsOfPBagsDetail with the supplied id was found in database !");

            Db.DeletePbUsersDeclarationImportOperationsOfPBagsDetail(declarationToDelete);
        }

        #endregion

        #region PBUsersDeclarationImportOperationsOfPBags

        public PBUsersDeclarationImportOperationsOfPBag GetPbUsersDeclarationImportOperationsOfPBagByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetPbUsersDeclarationImportOperationsOfPBagByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region PBUsersDeclarationPBagsAcquisitionProcessessDetails

        public PBUsersDeclarationPBagsAcquisitionProcessesDetail AddPbUsersDeclarationPBagsAcquisitionProcessessDetail(int codeYear, int codeOperator, PBUsersDeclarationPBagsAcquisitionProcessesDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddPbUsersDeclarationPBagsAcquisitionProcessesDetail(codeYear, codeOperator, declarationDetail);
        }

        public PBUsersDeclarationPBagsAcquisitionProcessesDetail GetPbUsersDeclarationPBagsAcquisitionProcessessDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetPbUsersDeclarationPBagsAcquisitionProcessesDetailById(id);
        }

        public void UpdatePbUsersDeclarationPBagsAcquisitionProcessesDetail(int codeDeclarationToUpdate, PBUsersDeclarationPBagsAcquisitionProcessesDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetPbUsersDeclarationPBagsAcquisitionProcessessDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No PBUsersDeclarationPBagsAcquisitionProcessessDetail with the supplied id was found in database !");

            declarationToUpdate.CodeSuppplier = declaration.CodeSuppplier;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.Usage = declaration.Usage;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.OrderReceiptNumber = declaration.OrderReceiptNumber;
            declarationToUpdate.PBagDesignation = declaration.PBagDesignation;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity_Kg_ = declaration.Quantity_Kg_;
            declarationToUpdate.PurchaseDate = declaration.PurchaseDate;



            Db.UpdatePbUsersDeclarationPBagsAcquisitionProcessesDetail(declarationToUpdate);
        }

        public void DeletePbUsersDeclarationPBagsAcquisitionProcessesDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetPbUsersDeclarationPBagsAcquisitionProcessessDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No PBUsersDeclarationPBagsAcquisitionProcessessDetail with the supplied id was found in database !");

            Db.DeletePbUsersDeclarationPBagsAcquisitionProcessesDetail(declarationToDelete);
        }

        #endregion

        #region PBUsersDeclarationPBagsAcquisitionProcessess

        public PBUsersDeclarationPBagsAcquisitionProcess GetPbUsersDeclarationPBagsAcquisitionProcessByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetPbUsersDeclarationPBagsAcquisitionProcessByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region RegistersRemindersNotifications

        public List<RegistersRemindersNotification> AddRegistersRemindersNotifications(List<RegistersRemindersNotification> registersRemindersNotifications)
        {
            return Db.AddRegistersRemindersNotifications(registersRemindersNotifications);
        }

        public List<RegistersRemindersNotification> GetRegistersRemindersNotificationsByRange(int codeYear, int codeMonth, int number)
        {
            if (codeYear == 0) throw new ArgumentNullException("codeYear", "Para is null !");
            if (codeMonth == 0) throw new ArgumentNullException("codeMonth", "Para is null !");

            return Db.GetRegistersRemindersNotificationsByRange(codeYear, codeMonth, number);
        }

        public void UpdateRegistersRemindersNotificationsByRange(List<RegistersRemindersNotification> registersRemindersNotifications)
        {
            Db.UpdateRegistersRemindersNotificationsByRange(registersRemindersNotifications);
        }

        #endregion

        #region RegistersDelayNotifications

        public List<RegistersDelayNotification> AddRegistersDelayNotifications(List<RegistersDelayNotification> registersDelayNotifications)
        {
            return Db.AddRegistersDelayNotifications(registersDelayNotifications);
        }

        public List<RegistersDelayNotification> GetRegistersDelayNotificationsByRange(int codeYear, int number)
        {
            if (codeYear == 0) throw new ArgumentNullException("codeYear", "Para is null !");

            return Db.GetRegistersDelayNotificationsByRange(codeYear, number);
        }

        public void UpdateRegistersDelayNotificationsByRange(List<RegistersDelayNotification> registersDelayNotifications)
        {
            Db.UpdateRegistersDelayNotificationsByRange(registersDelayNotifications);
        }

        #endregion

        public DTO.ProcessDto DoActionByActionName(string connectedUser, DTO.ActionParams ap)
        {
            using (var exa = new ExternalAccessClass())
                return exa.DoActionByActionName(connectedUser, ap);
        }

        #region Delegations

        public List<Delegation> GetDelegations()
        {
            return Db.GetDelegations();
        }

        public Delegation GetDelegationById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null !!");
            return Db.GetDelegationById(id);
        }

        public Delegation GetDelegationByAdresse(int codeLegalInformation)
        {
            var factories = Db.GetFactoriesByDeclaration(codeLegalInformation);
            var stores = Db.GetStoresByDeclaration(codeLegalInformation);
            if (factories != null && factories.Count > 0)
            {
                var principalFactory = factories.FirstOrDefault(x => x.isPrincipal);
                if (principalFactory != null && principalFactory.Province != null && principalFactory.Province.CodeDelegation.HasValue)
                    return this.GetDelegationById(principalFactory.Province.CodeDelegation.Value);
                if (principalFactory != null && principalFactory.Commune != null && principalFactory.Commune.CodeDelegation.HasValue)
                    return this.GetDelegationById(principalFactory.Commune.CodeDelegation.Value);
                return null;
            }

            if (stores != null && stores.Count > 0)
            {
                var principalStore = stores.FirstOrDefault(x => x.isPrincipal);
                if (principalStore != null && principalStore.Province != null && principalStore.Province.CodeDelegation.HasValue)
                    return this.GetDelegationById(principalStore.Province.CodeDelegation.Value);
                if (principalStore != null && principalStore.Commune != null && principalStore.Commune.CodeDelegation.HasValue)
                    return this.GetDelegationById(principalStore.Commune.CodeDelegation.Value);
                return null;
            }
            return null;
        }

        #endregion

        #region Visits

        public Visit AddVisit(Visit visit)
        {
            return Db.AddVisit(visit);
        }

        public List<Visit> CompleteVisitsWithStatus(List<Visit> visits)
        {
            var status = Db.GetStatusByInstanceId(visits.Select(a => a.InstanceId.ToString()).ToList());
            var statusMapping = Db.GetStatusMappings();
            visits.ForEach(x =>
            {
                var engineStatus = status.First(b => b.Id == x.InstanceId.ToString());
                var mStatus = statusMapping.First(y => y.EngineStatusName == engineStatus.CurrentStepName);
                x.EngineStatus = engineStatus.CurrentStepName;
                x.StatusId = mStatus.ID;
                x.UiStatus = mStatus.UIStatusName;
            });
            return visits;
        }

        public List<GetTasksForDelegationController_Result> GetTasksForDelegationController(int codeUser, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetTasksForDelegationController(codeUser, keyword, startDate, endDate);
        }

        public Visit GetVisitById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null !");
            return Db.GetVisitById(id);
        }

        public Visit UpdateVisit(Visit visit)
        {
            return Db.UpdateVisit(visit);
        }

        public List<int> GetIdsDeclarationHavingVisits(List<int> declarationsIds)
        {
            return Db.GetIdsDeclarationHavingVisits(declarationsIds);
        }

        public List<Visit> GetDeclarationsVisits(List<int> declarationsIds)
        {
            return Db.GetDeclarationsVisits(declarationsIds);
        }

        #endregion

        #region AuthorizationVisits

        public AuthorizationVisit AddAuthorizationVisit(AuthorizationVisit visit)
        {
            return Db.AddAuthorizationVisit(visit);
        }

        public List<AuthorizationVisit> CompleteAuthorizationVisitsWithStatus(List<AuthorizationVisit> visits)
        {
            var status = Db.GetStatusByInstanceId(visits.Select(a => a.InstanceId.ToString()).ToList());
            var statusMapping = Db.GetStatusMappings();
            visits.ForEach(x =>
            {
                var engineStatus = status.First(b => b.Id == x.InstanceId.ToString());
                var mStatus = statusMapping.First(y => y.EngineStatusName == engineStatus.CurrentStepName);
                x.EngineStatus = engineStatus.CurrentStepName;
                x.StatusId = mStatus.ID;
                x.UiStatus = mStatus.UIStatusName;
            });
            return visits;
        }

        public List<GetTasksForDelegationControllerAuthorizationDemand_Result> GetTasksForDelegationControllerAuthorizationVisit(int codeUser, string keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                startDate = new DateTime(startDate.Value.Year, startDate.Value.Month, startDate.Value.Day, 0, 0, 0);
            if (endDate.HasValue)
                endDate = new DateTime(endDate.Value.Year, endDate.Value.Month, endDate.Value.Day, 23, 59, 59);

            return Db.GetTasksForDelegationControllerAuthorizationVisit(codeUser, keyword, startDate, endDate);
        }

        public AuthorizationVisit GetAuthorizationVisitById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null !");
            return Db.GetAuthorizationVisitById(id);
        }

        public AuthorizationVisit UpdateAuthorizationVisit(AuthorizationVisit visit)
        {
            return Db.UpdateAuthorizationVisit(visit);
        }

        public List<int> GetIdsDeclarationHavingAuthorizationVisits(List<int> authorizationsIds)
        {
            return Db.GetIdsAuthorizationHavingVisits(authorizationsIds);
        }

        public List<AuthorizationVisit> GetAuthorizationVisits(List<int> authorizationsIds)
        {
            return Db.GetAuthorizationVisits(authorizationsIds);
        }

        #endregion

        #region Meetings
        public Meeting AddMeeting(Meeting meeting)
        {
            return Db.AddMeeting(meeting);
        }

        public Meeting GetMeetingById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null !");
            return Db.GetMeetingById(id);
        }

        public List<Meeting> GetMeetingByAuthorizationId(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null !");
            return Db.GetMeetingByAuthorizationId(id);
        }

        public Meeting UpdateMeeting(Meeting meeting)
        {
            return Db.UpdateMeeting(meeting);
        }

        public List<Meeting> CompleteMeetingsWithStatus(List<Meeting> meetings)
        {
            var status = Db.GetStatusByInstanceId(meetings.Select(a => a.InstanceId.ToString()).ToList());
            var statusMapping = Db.GetStatusMappings();
            meetings.ForEach(x =>
            {
                var engineStatus = status.First(b => b.Id == x.InstanceId.ToString());
                var mStatus = statusMapping.First(y => y.EngineStatusName == engineStatus.CurrentStepName);
                x.EngineStatus = engineStatus.CurrentStepName;
                x.StatusId = mStatus.ID;
                x.UiStatus = mStatus.UIStatusName;
            });
            return meetings;
        }
        #endregion

        #region BankHoliday

        public List<BankHoliday> GetBankHolidaysForCurrentYear()
        {
            return Db.GetBankHolidaysForCurrentYear();
        }

        public List<BankHoliday> addKnownBankHolidays(List<BankHoliday> holidays)
        {
            return Db.addKnownBankHolidays(holidays);
        }

        public BankHoliday addKnownBankHoliday(BankHoliday holiday)
        {
            return Db.addKnownBankHoliday(holiday);
        }


        public BankHoliday removeKnownBankHoliday(int Id)
        {
            return Db.removeKnownBankHoliday(Id);
        }

        public BankHoliday editKnownBankHoliday(int Id)
        {
            return Db.editKnownBankHoliday(Id);
        }
        #endregion

        #region ClassificationDemande

        public List<ClassificationDemande> GetClassifications()
        {
            return Db.GetClassifications();
        }

        #endregion

        #region TreatmentHistory 

        public List<GetDemandeHistory_Result> GetDemandeHistory(int codeOperator)
        {
            return Db.GetDemandeHistory(codeOperator);
        }

        public List<GetDemandeVisitsHistory_Result> GetDemandeVisitsHistory(int codeOperator)
        {
            return Db.GetDemandeVisitsHistory(codeOperator);
        }

        #endregion

        #region TreatmentHistoryForLocalPurchaseAuthorization

        public List<GetDemandeHistoryForLPA_Result> GetDemandeHistoryForLPA(int codeAuthorization)
        {
            return Db.GetDemandeHistoryForLPA(codeAuthorization);
        }

        public List<GetDemandeVisitsHistoryForLPA_Result> GetDemandeVisitsHistoryForLPA(int codeAuthorization)
        {
            return Db.GetDemandeVisitsHistoryForLPA(codeAuthorization);
        }

        public List<GetDemandeMeetingsHistoryForLPA_Result> GetDemandeMeetingsHistoryForLPA(int codeAuthorization)
        {
            return Db.GetDemandeMeetingsHistoryForLPA(codeAuthorization);
        }

        #endregion


        // Begin Bidouh Mustapha

        #region PlasticWastes

        public PlasticWaste GetPlasticWasteById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetPlasticWasteById(id);
        }

        public PlasticWaste GetPlasticWasteByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetPlasticWasteByName(name);
        }

        public List<PlasticWaste> GetPlasticWastes()
        {
            return Db.GetPlasticWastes();
        }

        #endregion

        #region PEGrades

        public PEGrade GetPEGradeById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetPEGradeById(id);
        }

        public PEGrade GetPEGradeByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetPEGradeByName(name);
        }

        public List<PEGrade> GetPEGrades()
        {
            return Db.GetPEGrades();
        }

        #endregion

        #region TechnicalApplications

        public TechnicalApplication GetTechnicalApplicationById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetTechnicalApplicationById(id);
        }

        public TechnicalApplication GetTechnicalApplicationByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetTechnicalApplicationByName(name);
        }

        public List<TechnicalApplication> GetTechnicalApplications()
        {
            return Db.GetTechnicalApplications();
        }

        #endregion

        #region ElectricityConsumptions

        public ElectricityConsumption GetElectricityConsumptionById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetElectricityConsumptionById(id);
        }

        public ElectricityConsumption GetElectricityConsumptionByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("The para is null", "name");
            return Db.GetElectricityConsumptionByName(name);
        }

        public List<ElectricityConsumption> GetElectricityConsumptions()
        {
            return Db.GetElectricityConsumptions();
        }

        #endregion

        #region ProductsOfRecycler

        public ProductsOfRecycler GetProductOfRecyclerById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id !!");
            return Db.GetProductOfRecyclerById(id);
        }

        public List<ProductsOfRecycler> GetProductsOfRecyclers()
        {
            return Db.GetProductsOfRecyclers();
        }

        #endregion

        // End Bidouh Mustapha

        // Start Plastic Waste Recyclers (PWR)

        // Start Wastes

        #region Register_PWR_PlasticWastesStock

        public List<Register_PWR_PlasticWastesStock> GetRegister_PWR_PlasticWastesStockByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_PlasticWastesStockByYearAndImporter(codeYear);
        }
        public Register_PWR_PlasticWastesStock GetRegister_PWR_PlasticWastesStockByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesStockByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_PlasticWastesStockDetail

        public List<Register_PWR_PlasticWastesStockDetail> GetRegister_PWR_PlasticWastesStockDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesStockDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_PlasticWastesStockDetail GetRegister_PWR_PlasticWastesStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_PlasticWastesStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_PlasticWastesStockDetail AddRegister_PWR_PlasticWastesStockDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_PlasticWastesStockDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_PlasticWastesStockDetail(declaration);

            return declaration;
        }
        public Register_PWR_PlasticWastesStockDetail UpdateRegister_PWR_PlasticWastesStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_PlasticWastesStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesStockDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_PlasticWastesStockDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_PlasticWastesStockTypes
        public Register_PWR_PlasticWastesStockTypes GetRegister_PWR_PlasticWastesStockTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_PlasticWastesStockTypes(codeYear, codeOperator, codeWaste);
        }
        public List<Register_PWR_PlasticWastesStockTypes> GetRegister_PWR_PlasticWastesStockTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesStockTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_PlasticWastesStockTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_PlasticWastesStockTypes(codeYear, codeOperator, codeWaste);
        }
        public Register_PWR_PlasticWastesStockTypes UpdateRegister_PWR_PlasticWastesStockTypes(int CodeDeclaration, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No GetRegister_PWR_PlasticWastesStockTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_PlasticWastesStockTypes(declaration, codeWaste);

            return declaration;
        }
        public void DeleteRegister_PWR_PlasticWastesStockTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesStockTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_PlasticWastesStockTypes(declaration);
        }

        #endregion

        #region Register_PWR_PlasticWastesImported

        public List<Register_PWR_PlasticWastesImported> GetRegister_PWR_PlasticWastesImportedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_PlasticWastesImportedByYearAndImporter(codeYear);
        }
        public Register_PWR_PlasticWastesImported GetRegister_PWR_PlasticWastesImportedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesImportedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_PlasticWastesImportedDetail

        public List<Register_PWR_PlasticWastesImportedDetail> GetRegister_PWR_PlasticWastesImportedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesImportedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_PlasticWastesImportedDetail GetRegister_PWR_PlasticWastesImportedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_PlasticWastesImportedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_PlasticWastesImportedDetail AddRegister_PWR_PlasticWastesImportedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_PlasticWastesImportedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_PlasticWastesImportedDetail(declaration);

            return declaration;
        }
        public Register_PWR_PlasticWastesImportedDetail UpdateRegister_PWR_PlasticWastesImportedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_PlasticWastesImportedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesImportedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_PlasticWastesImportedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_PlasticWastesImportedTypes
        public Register_PWR_PlasticWastesImportedTypes GetRegister_PWR_PlasticWastesImportedTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_PlasticWastesImportedTypes(codeYear, codeOperator, codeWaste);
        }
        public List<Register_PWR_PlasticWastesImportedTypes> GetRegister_PWR_PlasticWastesImportedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesImportedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_PlasticWastesImportedTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_PlasticWastesImportedTypes(codeYear, codeOperator, codeWaste);
        }
        public Register_PWR_PlasticWastesImportedTypes UpdateRegister_PWR_PlasticWastesImportedTypes(int CodeDeclaration, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesImportedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesImportedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_PlasticWastesImportedTypes(declaration, codeWaste);

            return declaration;
        }
        public void DeleteRegister_PWR_PlasticWastesImportedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesImportedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesImportedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_PlasticWastesImportedTypes(declaration);
        }

        #endregion

        #region Register_PWR_LocalPurchasesForPlasticWastes

        public List<Register_PWR_LocalPurchasesForPlasticWastes> GetRegister_PWR_LocalPurchasesForPlasticWastesByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesByYearAndImporter(codeYear);
        }
        public Register_PWR_LocalPurchasesForPlasticWastes GetRegister_PWR_LocalPurchasesForPlasticWastesByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_LocalPurchasesForPlasticWastesDetail

        public List<Register_PWR_LocalPurchasesForPlasticWastesDetail> GetRegister_PWR_LocalPurchasesForPlasticWastesDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_LocalPurchasesForPlasticWastesDetail GetRegister_PWR_LocalPurchasesForPlasticWastesDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_LocalPurchasesForPlasticWastesDetail AddRegister_PWR_LocalPurchasesForPlasticWastesDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_LocalPurchasesForPlasticWastesDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_LocalPurchasesForPlasticWastesDetail(declaration);

            return declaration;
        }
        public Register_PWR_LocalPurchasesForPlasticWastesDetail UpdateRegister_PWR_LocalPurchasesForPlasticWastesDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_LocalPurchasesForPlasticWastesDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_LocalPurchasesForPlasticWastesDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_LocalPurchasesForPlasticWastesDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_LocalPurchasesForPlasticWastesTypes
        public Register_PWR_LocalPurchasesForPlasticWastesTypes GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(codeYear, codeOperator, codeWaste);
        }
        public List<Register_PWR_LocalPurchasesForPlasticWastesTypes> GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_LocalPurchasesForPlasticWastesTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_LocalPurchasesForPlasticWastesTypes(codeYear, codeOperator, codeWaste);
        }
        public Register_PWR_LocalPurchasesForPlasticWastesTypes UpdateRegister_PWR_LocalPurchasesForPlasticWastesTypes(int CodeDeclaration, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_LocalPurchasesForPlasticWastesTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_LocalPurchasesForPlasticWastesTypes(declaration, codeWaste);

            return declaration;
        }
        public void DeleteRegister_PWR_LocalPurchasesForPlasticWastesTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_LocalPurchasesForPlasticWastesTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_LocalPurchasesForPlasticWastesTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_LocalPurchasesForPlasticWastesTypes(declaration);
        }

        #endregion

        #region Register_PWR_PlasticWastesConsumed

        public List<Register_PWR_PlasticWastesConsumed> GetRegister_PWR_PlasticWastesConsumedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_PlasticWastesConsumedByYearAndImporter(codeYear);
        }
        public Register_PWR_PlasticWastesConsumed GetRegister_PWR_PlasticWastesConsumedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesConsumedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_PlasticWastesConsumedDetail

        public List<Register_PWR_PlasticWastesConsumedDetail> GetRegister_PWR_PlasticWastesConsumedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesConsumedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_PlasticWastesConsumedDetail GetRegister_PWR_PlasticWastesConsumedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_PlasticWastesConsumedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_PlasticWastesConsumedDetail AddRegister_PWR_PlasticWastesConsumedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_PlasticWastesConsumedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_PlasticWastesConsumedDetail(declaration);

            return declaration;
        }
        public Register_PWR_PlasticWastesConsumedDetail UpdateRegister_PWR_PlasticWastesConsumedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_PlasticWastesConsumedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesConsumedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_PlasticWastesConsumedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_PlasticWastesConsumedTypes
        public Register_PWR_PlasticWastesConsumedTypes GetRegister_PWR_PlasticWastesConsumedTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_PlasticWastesConsumedTypes(codeYear, codeOperator, codeWaste);
        }
        public List<Register_PWR_PlasticWastesConsumedTypes> GetRegister_PWR_PlasticWastesConsumedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_PlasticWastesConsumedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_PlasticWastesConsumedTypes(int codeYear, int codeOperator, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_PlasticWastesConsumedTypes(codeYear, codeOperator, codeWaste);
        }
        public Register_PWR_PlasticWastesConsumedTypes UpdateRegister_PWR_PlasticWastesConsumedTypes(int CodeDeclaration, int codeWaste)
        {
            if (codeWaste == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesConsumedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesConsumedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_PlasticWastesConsumedTypes(declaration, codeWaste);

            return declaration;
        }
        public void DeleteRegister_PWR_PlasticWastesConsumedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_PlasticWastesConsumedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_PlasticWastesConsumedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_PlasticWastesConsumedTypes(declaration);
        }

        #endregion

        // End Wastes

        // Start Finished Products Of Recyclers

        #region Register_PWR_FinishedProductsManufactured

        public List<Register_PWR_FinishedProductsManufactured> GetRegister_PWR_FinishedProductsManufacturedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_FinishedProductsManufacturedByYearAndImporter(codeYear);
        }
        public Register_PWR_FinishedProductsManufactured GetRegister_PWR_FinishedProductsManufacturedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsManufacturedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_FinishedProductsManufacturedDetail

        public List<Register_PWR_FinishedProductsManufacturedDetail> GetRegister_PWR_FinishedProductsManufacturedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsManufacturedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_FinishedProductsManufacturedDetail GetRegister_PWR_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_FinishedProductsManufacturedDetail AddRegister_PWR_FinishedProductsManufacturedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_FinishedProductsManufacturedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_FinishedProductsManufacturedDetail(declaration);

            return declaration;
        }
        public Register_PWR_FinishedProductsManufacturedDetail UpdateRegister_PWR_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsManufacturedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_FinishedProductsManufacturedTypes
        public Register_PWR_FinishedProductsManufacturedTypes GetRegister_PWR_FinishedProductsManufacturedTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_FinishedProductsManufacturedTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public List<Register_PWR_FinishedProductsManufacturedTypes> GetRegister_PWR_FinishedProductsManufacturedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsManufacturedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_FinishedProductsManufacturedTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_FinishedProductsManufacturedTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public Register_PWR_FinishedProductsManufacturedTypes UpdateRegister_PWR_FinishedProductsManufacturedTypes(int CodeDeclaration, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_FinishedProductsManufacturedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsManufacturedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_FinishedProductsManufacturedTypes(declaration, codeProductOfRecyclers);

            return declaration;
        }
        public void DeleteRegister_PWR_FinishedProductsManufacturedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_FinishedProductsManufacturedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsManufacturedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_FinishedProductsManufacturedTypes(declaration);
        }

        #endregion

        #region Register_PWR_TotalSalesForFinishedProducts

        public List<Register_PWR_TotalSalesForFinishedProducts> GetRegister_PWR_TotalSalesForFinishedProductsByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_TotalSalesForFinishedProductsByYearAndImporter(codeYear);
        }
        public Register_PWR_TotalSalesForFinishedProducts GetRegister_PWR_TotalSalesForFinishedProductsByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_TotalSalesForFinishedProductsByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_TotalSalesForFinishedProductsDetail

        public List<Register_PWR_TotalSalesForFinishedProductsDetail> GetRegister_PWR_TotalSalesForFinishedProductsDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_TotalSalesForFinishedProductsDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_TotalSalesForFinishedProductsDetail GetRegister_PWR_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_TotalSalesForFinishedProductsDetail AddRegister_PWR_TotalSalesForFinishedProductsDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_TotalSalesForFinishedProductsDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_TotalSalesForFinishedProductsDetail(declaration);

            return declaration;
        }
        public Register_PWR_TotalSalesForFinishedProductsDetail UpdateRegister_PWR_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_TotalSalesForFinishedProductsDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_TotalSalesForFinishedProductsTypes
        public Register_PWR_TotalSalesForFinishedProductsTypes GetRegister_PWR_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_TotalSalesForFinishedProductsTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public List<Register_PWR_TotalSalesForFinishedProductsTypes> GetRegister_PWR_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_TotalSalesForFinishedProductsTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_TotalSalesForFinishedProductsTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public Register_PWR_TotalSalesForFinishedProductsTypes UpdateRegister_PWR_TotalSalesForFinishedProductsTypes(int CodeDeclaration, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_TotalSalesForFinishedProductsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_TotalSalesForFinishedProductsTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_TotalSalesForFinishedProductsTypes(declaration, codeProductOfRecyclers);

            return declaration;
        }
        public void DeleteRegister_PWR_TotalSalesForFinishedProductsTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_TotalSalesForFinishedProductsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_TotalSalesForFinishedProductsTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_TotalSalesForFinishedProductsTypes(declaration);
        }

        #endregion

        #region Register_PWR_FinishedProductsStock

        public List<Register_PWR_FinishedProductsStock> GetRegister_PWR_FinishedProductsStockByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_FinishedProductsStockByYearAndImporter(codeYear);
        }
        public Register_PWR_FinishedProductsStock GetRegister_PWR_FinishedProductsStockByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsStockByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_FinishedProductsStockDetail

        public List<Register_PWR_FinishedProductsStockDetail> GetRegister_PWR_FinishedProductsStockDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsStockDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_FinishedProductsStockDetail GetRegister_PWR_FinishedProductsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_FinishedProductsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_FinishedProductsStockDetail AddRegister_PWR_FinishedProductsStockDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_FinishedProductsStockDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_FinishedProductsStockDetail(declaration);

            return declaration;
        }
        public Register_PWR_FinishedProductsStockDetail UpdateRegister_PWR_FinishedProductsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_FinishedProductsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsStockDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_FinishedProductsStockDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_FinishedProductsStockTypes
        public Register_PWR_FinishedProductsStockTypes GetRegister_PWR_FinishedProductsStockTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_FinishedProductsStockTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public List<Register_PWR_FinishedProductsStockTypes> GetRegister_PWR_FinishedProductsStockTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_FinishedProductsStockTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_FinishedProductsStockTypes(int codeYear, int codeOperator, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_FinishedProductsStockTypes(codeYear, codeOperator, codeProductOfRecyclers);
        }
        public Register_PWR_FinishedProductsStockTypes UpdateRegister_PWR_FinishedProductsStockTypes(int CodeDeclaration, int codeProductOfRecyclers)
        {
            if (codeProductOfRecyclers == 0) throw new ArgumentException("The para is null", "codeProductOfRecyclers");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_FinishedProductsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsStockTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_FinishedProductsStockTypes(declaration, codeProductOfRecyclers);

            return declaration;
        }
        public void DeleteRegister_PWR_FinishedProductsStockTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_FinishedProductsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_FinishedProductsStockTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_FinishedProductsStockTypes(declaration);
        }

        #endregion

        // End Finished Products Of Recyclers

        // Start ElectricityConsumption

        #region Register_PWR_ElectricityConsumption

        public List<Register_PWR_ElectricityConsumption> GetRegister_PWR_ElectricityConsumptionByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PWR_ElectricityConsumptionByYearAndImporter(codeYear);
        }
        public Register_PWR_ElectricityConsumption GetRegister_PWR_ElectricityConsumptionByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_ElectricityConsumptionByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_ElectricityConsumptionDetail

        public List<Register_PWR_ElectricityConsumptionDetail> GetRegister_PWR_ElectricityConsumptionDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_ElectricityConsumptionDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PWR_ElectricityConsumptionDetail GetRegister_PWR_ElectricityConsumptionDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PWR_ElectricityConsumptionDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PWR_ElectricityConsumptionDetail AddRegister_PWR_ElectricityConsumptionDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PWR_ElectricityConsumptionDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PWR_ElectricityConsumptionDetail(declaration);

            return declaration;
        }
        public Register_PWR_ElectricityConsumptionDetail UpdateRegister_PWR_ElectricityConsumptionDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PWR_ElectricityConsumptionDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PWR_ElectricityConsumptionDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PWR_ElectricityConsumptionDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PWR_ElectricityConsumptionTypes
        public Register_PWR_ElectricityConsumptionTypes GetRegister_PWR_ElectricityConsumptionTypes(int codeYear, int codeOperator, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PWR_ElectricityConsumptionTypes(codeYear, codeOperator, codeElectricityConsumption);
        }
        public List<Register_PWR_ElectricityConsumptionTypes> GetRegister_PWR_ElectricityConsumptionTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PWR_ElectricityConsumptionTypes(codeYear, codeOperator);
        }
        public void AddRegister_PWR_ElectricityConsumptionTypes(int codeYear, int codeOperator, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PWR_ElectricityConsumptionTypes(codeYear, codeOperator, codeElectricityConsumption);
        }
        public Register_PWR_ElectricityConsumptionTypes UpdateRegister_PWR_ElectricityConsumptionTypes(int CodeDeclaration, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_ElectricityConsumptionTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_ElectricityConsumptionTypes with the supplied id was found in database !");

            Db.UpdateRegister_PWR_ElectricityConsumptionTypes(declaration, codeElectricityConsumption);

            return declaration;
        }
        public void DeleteRegister_PWR_ElectricityConsumptionTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PWR_ElectricityConsumptionTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PWR_ElectricityConsumptionTypes with the supplied id was found in database !");

            Db.DeleteRegister_PWR_ElectricityConsumptionTypes(declaration);
        }

        #endregion

        #region Register_PWR_MonitoringImportsForPlasticWasteDetail

        public Register_PWR_MonitoringImportsForPlasticWastesDetail AddRegister_PWR_MonitoringImportsForPlasticWastesDetail(int codeYear, int codeOperator, Register_PWR_MonitoringImportsForPlasticWastesDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PWR_MonitoringImportsForPlasticWastesDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PWR_MonitoringImportsForPlasticWastesDetail GetRegister_PWR_MonitoringImportsForPlasticWastesDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PWR_MonitoringImportsForPlasticWastesDetailById(id);
        }

        public void UpdateRegister_PWR_MonitoringImportsForPlasticWastesDetail(int codeDeclarationToUpdate, Register_PWR_MonitoringImportsForPlasticWastesDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PWR_MonitoringImportsForPlasticWastesDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PWR_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Supplier = declaration.Supplier;

            Db.UpdateRegister_PWR_MonitoringImportsForPlasticWastesDetail(declarationToUpdate);
        }

        public void DeleteRegister_PWR_MonitoringImportsForPlasticWastesDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PWR_MonitoringImportsForPlasticWastesDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PWR_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PWR_MonitoringImportsForPlasticWastesDetail(declarationToDelete);
        }

        #endregion

        #region Register_PWR_MonitoringImportsForPlasticWaste

        public Register_PWR_MonitoringImportsForPlasticWastes GetRegister_PWR_MonitoringImportsForPlasticWastesByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PWR_MonitoringImportsForPlasticWastesByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion


        #region Register_PWR_MonitoringLocalPurchasesForPlasticWasteDetail

        public Register_PWR_MonitoringLocalPurchasesForPlasticWastesDetail AddRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(int codeYear, int codeOperator, Register_PWR_MonitoringLocalPurchasesForPlasticWastesDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PWR_MonitoringLocalPurchasesForPlasticWastesDetail GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetailById(id);
        }

        public void UpdateRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(int codeDeclarationToUpdate, Register_PWR_MonitoringLocalPurchasesForPlasticWastesDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PWR_MonitoringLocalPurchasesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.CodePlasticWaste = declaration.CodePlasticWaste;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.PurchaseDate = declaration.PurchaseDate.Date;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate.Date;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;

            Db.UpdateRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(declarationToUpdate);
        }

        public void DeleteRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PWR_MonitoringLocalPurchasesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PWR_MonitoringLocalPurchasesForPlasticWastesDetail(declarationToDelete);
        }

        #endregion

        #region Register_PWR_MonitoringLocalPurchasesForPlasticWaste

        public Register_PWR_MonitoringLocalPurchasesForPlasticWastes GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PWR_MonitoringLocalPurchasesForPlasticWastesByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_PWR_MonitoringSalesForPlasticWasteDetail

        public Register_PWR_MonitoringSalesForFinishedProductsDetail AddRegister_PWR_MonitoringSalesForFinishedProductsDetail(int codeYear, int codeOperator, Register_PWR_MonitoringSalesForFinishedProductsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PWR_MonitoringSalesForFinishedProductsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PWR_MonitoringSalesForFinishedProductsDetail GetRegister_PWR_MonitoringSalesForFinishedProductsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PWR_MonitoringSalesForFinishedProductsDetailById(id);
        }

        public void UpdateRegister_PWR_MonitoringSalesForFinishedProductsDetail(int codeDeclarationToUpdate, Register_PWR_MonitoringSalesForFinishedProductsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PWR_MonitoringSalesForFinishedProductsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PWR_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.CodeProduct = declaration.CodeProduct;
            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.OrderReceiptNumber = declaration.OrderReceiptNumber;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.SaleDate = declaration.SaleDate;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;

            Db.UpdateRegister_PWR_MonitoringSalesForFinishedProductsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PWR_MonitoringSalesForFinishedProductsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PWR_MonitoringSalesForFinishedProductsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PWR_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PWR_MonitoringSalesForFinishedProductsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PWR_MonitoringSalesForPlasticWaste

        public Register_PWR_MonitoringSalesForFinishedProducts GetRegister_PWR_MonitoringSalesForFinishedProductsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PWR_MonitoringSalesForFinishedProductsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion


        #region Register_PD_StockOfMonthDetail

        public Register_PD_StockOfMonthDetail AddRegister_PD_StockOfMonthDetail(int codeYear, int codeOperator, Register_PD_StockOfMonthDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PD_StockOfMonthDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PD_StockOfMonthDetail GetRegister_PD_StockOfMonthDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PD_StockOfMonthDetailById(id);
        }

        public void UpdateRegister_PD_StockOfMonthDetail(int codeDeclarationToUpdate, Register_PD_StockOfMonthDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PD_StockOfMonthDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PD_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.CodePEGrade = declaration.CodePEGrade;
            declarationToUpdate.CodeMonth = declaration.CodeMonth;
            declarationToUpdate.Date = declaration.Date;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;

            Db.UpdateRegister_PD_StockOfMonthDetail(declarationToUpdate);
        }

        public void DeleteRegister_PD_StockOfMonthDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PD_StockOfMonthDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PD_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PD_StockOfMonthDetail(declarationToDelete);
        }

        #endregion

        #region Register_PD_StockOfMonth

        public Register_PD_StockOfMonth GetRegister_PD_StockOfMonthByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PD_StockOfMonthByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_IEPB_StockOfMonthDetail

        public Register_IEPB_StockOfMonthDetail AddRegister_IEPB_StockOfMonthDetail(int codeYear, int codeOperator, Register_IEPB_StockOfMonthDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_IEPB_StockOfMonthDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_IEPB_StockOfMonthDetail GetRegister_IEPB_StockOfMonthDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_IEPB_StockOfMonthDetailById(id);
        }

        public void UpdateRegister_IEPB_StockOfMonthDetail(int codeDeclarationToUpdate, Register_IEPB_StockOfMonthDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_IEPB_StockOfMonthDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_IEPB_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CodeUsage = declaration.CodeUsage;
            declarationToUpdate.CodeMonth = declaration.CodeMonth;
            declarationToUpdate.Date = declaration.Date;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;

            Db.UpdateRegister_IEPB_StockOfMonthDetail(declarationToUpdate);
        }

        public void DeleteRegister_IEPB_StockOfMonthDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_IEPB_StockOfMonthDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_IEPB_MonitoringImportsForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_IEPB_StockOfMonthDetail(declarationToDelete);
        }

        #endregion

        #region Register_IEPB_StockOfMonth

        public Register_IEPB_StockOfMonth GetRegister_IEPB_StockOfMonthByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_IEPB_StockOfMonthByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_IEPB_MonitoringImportsForPlasticBagsDetail

        public Register_IEPB_MonitoringImportsForPlasticBagsDetail AddRegister_IEPB_MonitoringImportsForPlasticBagsDetail(int codeYear, int codeOperator, Register_IEPB_MonitoringImportsForPlasticBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_IEPB_MonitoringImportsForPlasticBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_IEPB_MonitoringImportsForPlasticBagsDetail GetRegister_IEPB_MonitoringImportsForPlasticBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_IEPB_MonitoringImportsForPlasticBagsDetailById(id);
        }

        public void UpdateRegister_IEPB_MonitoringImportsForPlasticBagsDetail(int codeDeclarationToUpdate, Register_IEPB_MonitoringImportsForPlasticBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_IEPB_MonitoringImportsForPlasticBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_IEPB_MonitoringImportsForPlasticBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeUsage = declaration.CodeUsage;
            declarationToUpdate.CodeBagType = declaration.CodeBagType;
            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Date = declaration.Date;
            declarationToUpdate.Currency = declaration.Currency;
            declarationToUpdate.InvoiceAmount = declaration.InvoiceAmount;

            Db.UpdateRegister_IEPB_MonitoringImportsForPlasticBagsDetail(declarationToUpdate);
        }

        public void DeleteRegister_IEPB_MonitoringImportsForPlasticBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_IEPB_MonitoringImportsForPlasticBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_IEPB_MonitoringImportsForPlasticBagsDetail with the supplied id was found in database !");

            Db.DeleteRegister_IEPB_MonitoringImportsForPlasticBagsDetail(declarationToDelete);
        }

        #endregion

        #region Register_IEPB_MonitoringImportsForPlasticBags

        public Register_IEPB_MonitoringImportsForPlasticBags GetRegister_IEPB_MonitoringImportsForPlasticBagsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_IEPB_MonitoringImportsForPlasticBagsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_IEPB_MonitoringExportsForPlasticBagsDetail

        public Register_IEPB_MonitoringExportsForPlasticBagsDetail AddRegister_IEPB_MonitoringExportsForPlasticBagsDetail(int codeYear, int codeOperator, Register_IEPB_MonitoringExportsForPlasticBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_IEPB_MonitoringExportsForPlasticBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_IEPB_MonitoringExportsForPlasticBagsDetail GetRegister_IEPB_MonitoringExportsForPlasticBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_IEPB_MonitoringExportsForPlasticBagsDetailById(id);
        }

        public void UpdateRegister_IEPB_MonitoringExportsForPlasticBagsDetail(int codeDeclarationToUpdate, Register_IEPB_MonitoringExportsForPlasticBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_IEPB_MonitoringExportsForPlasticBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_IEPB_MonitoringExportsForPlasticBagsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodeBagType = declaration.CodeBagType;
            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ExportLicenseNumber = declaration.ExportLicenseNumber;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Date = declaration.Date;

            Db.UpdateRegister_IEPB_MonitoringExportsForPlasticBagsDetail(declarationToUpdate);
        }

        public void DeleteRegister_IEPB_MonitoringExportsForPlasticBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_IEPB_MonitoringExportsForPlasticBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_IEPB_MonitoringExportsForPlasticBagsDetail with the supplied id was found in database !");

            Db.DeleteRegister_IEPB_MonitoringExportsForPlasticBagsDetail(declarationToDelete);
        }

        #endregion

        #region Register_IEPB_MonitoringExportsForPlasticBags

        public Register_IEPB_MonitoringExportsForPlasticBags GetRegister_IEPB_MonitoringExportsForPlasticBagsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_IEPB_MonitoringExportsForPlasticBagsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_IEPB_MonitoringSalesForPlasticBagsDetail

        public Register_IEPB_MonitoringSalesForPlasticBagsDetail AddRegister_IEPB_MonitoringSalesForPlasticBagsDetail(int codeYear, int codeOperator, Register_IEPB_MonitoringSalesForPlasticBagsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_IEPB_MonitoringSalesForPlasticBagsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_IEPB_MonitoringSalesForPlasticBagsDetail GetRegister_IEPB_MonitoringSalesForPlasticBagsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_IEPB_MonitoringSalesForPlasticBagsDetailById(id);
        }

        public void UpdateRegister_IEPB_MonitoringSalesForPlasticBagsDetail(int codeDeclarationToUpdate, Register_IEPB_MonitoringSalesForPlasticBagsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_IEPB_MonitoringSalesForPlasticBagsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_IEPB_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.SaleDate = declaration.SaleDate;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity_kg_ = declaration.Quantity_kg_;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.CodeBagType = declaration.CodeBagType;

            Db.UpdateRegister_IEPB_MonitoringSalesForPlasticBagsDetail(declarationToUpdate);
        }

        public void DeleteRegister_IEPB_MonitoringSalesForPlasticBagsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_IEPB_MonitoringSalesForPlasticBagsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_IEPB_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_IEPB_MonitoringSalesForPlasticBagsDetail(declarationToDelete);
        }

        #endregion

        #region Register_IEPB_MonitoringSalesForPlasticBags

        public Register_IEPB_MonitoringSalesForPlasticBags GetRegister_IEPB_MonitoringSalesForPlasticBagsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_IEPB_MonitoringSalesForPlasticBagsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion


        // End ElectricityConsumption

        // End Plastic Waste Recyclers (PWR)

        // Start polyethylene transformers (PT)

        // Start Raw Material 

        #region Register_PT_RawMaterialsStock

        public List<Register_PT_RawMaterialsStock> GetRegister_PT_RawMaterialsStockByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_RawMaterialsStockByYearAndImporter(codeYear);
        }
        public Register_PT_RawMaterialsStock GetRegister_PT_RawMaterialsStockByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsStockByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_RawMaterialsStockDetail

        public List<Register_PT_RawMaterialsStockDetail> GetRegister_PT_RawMaterialsStockDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsStockDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_RawMaterialsStockDetail GetRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_RawMaterialsStockDetail AddRegister_PT_RawMaterialsStockDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_RawMaterialsStockDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_RawMaterialsStockDetail(declaration);

            return declaration;
        }
        public Register_PT_RawMaterialsStockDetail UpdateRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsStockDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_RawMaterialsStockDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_RawMaterialsStockTypes
        public Register_PT_RawMaterialsStockTypes GetRegister_PT_RawMaterialsStockTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_RawMaterialsStockTypes(codeYear, codeOperator, codeMaterial);
        }
        public List<Register_PT_RawMaterialsStockTypes> GetRegister_PT_RawMaterialsStockTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsStockTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_RawMaterialsStockTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_RawMaterialsStockTypes(codeYear, codeOperator, codeMaterial);
        }
        public Register_PT_RawMaterialsStockTypes UpdateRegister_PT_RawMaterialsStockTypes(int CodeDeclaration, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsStockTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_RawMaterialsStockTypes(declaration, codeMaterial);

            return declaration;
        }
        public void DeleteRegister_PT_RawMaterialsStockTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsStockTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_RawMaterialsStockTypes(declaration);
        }

        #endregion

        #region Register_PT_RawMaterialsImported

        public List<Register_PT_RawMaterialsImported> GetRegister_PT_RawMaterialsImportedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_RawMaterialsImportedByYearAndImporter(codeYear);
        }
        public Register_PT_RawMaterialsImported GetRegister_PT_RawMaterialsImportedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsImportedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_RawMaterialsImportedDetail

        public List<Register_PT_RawMaterialsImportedDetail> GetRegister_PT_RawMaterialsImportedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsImportedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_RawMaterialsImportedDetail GetRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_RawMaterialsImportedDetail AddRegister_PT_RawMaterialsImportedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_RawMaterialsImportedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_RawMaterialsImportedDetail(declaration);

            return declaration;
        }
        public Register_PT_RawMaterialsImportedDetail UpdateRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsImportedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_RawMaterialsImportedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_RawMaterialsImportedTypes
        public Register_PT_RawMaterialsImportedTypes GetRegister_PT_RawMaterialsImportedTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_RawMaterialsImportedTypes(codeYear, codeOperator, codeMaterial);
        }
        public List<Register_PT_RawMaterialsImportedTypes> GetRegister_PT_RawMaterialsImportedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsImportedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_RawMaterialsImportedTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_RawMaterialsImportedTypes(codeYear, codeOperator, codeMaterial);
        }
        public Register_PT_RawMaterialsImportedTypes UpdateRegister_PT_RawMaterialsImportedTypes(int CodeDeclaration, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsImportedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsImportedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_RawMaterialsImportedTypes(declaration, codeMaterial);

            return declaration;
        }
        public void DeleteRegister_PT_RawMaterialsImportedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsImportedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsImportedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_RawMaterialsImportedTypes(declaration);
        }

        #endregion

        #region Register_PT_LocalPurchasesForRawMaterials

        public List<Register_PT_LocalPurchasesForRawMaterials> GetRegister_PT_LocalPurchasesForRawMaterialsByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsByYearAndImporter(codeYear);
        }
        public Register_PT_LocalPurchasesForRawMaterials GetRegister_PT_LocalPurchasesForRawMaterialsByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_LocalPurchasesForRawMaterialsDetail

        public List<Register_PT_LocalPurchasesForRawMaterialsDetail> GetRegister_PT_LocalPurchasesForRawMaterialsDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_LocalPurchasesForRawMaterialsDetail GetRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_LocalPurchasesForRawMaterialsDetail AddRegister_PT_LocalPurchasesForRawMaterialsDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_LocalPurchasesForRawMaterialsDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_LocalPurchasesForRawMaterialsDetail(declaration);

            return declaration;
        }
        public Register_PT_LocalPurchasesForRawMaterialsDetail UpdateRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_LocalPurchasesForRawMaterialsDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_LocalPurchasesForRawMaterialsDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_LocalPurchasesForRawMaterialsTypes
        public Register_PT_LocalPurchasesForRawMaterialsTypes GetRegister_PT_LocalPurchasesForRawMaterialsTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsTypes(codeYear, codeOperator, codeMaterial);
        }
        public List<Register_PT_LocalPurchasesForRawMaterialsTypes> GetRegister_PT_LocalPurchasesForRawMaterialsTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_LocalPurchasesForRawMaterialsTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_LocalPurchasesForRawMaterialsTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_LocalPurchasesForRawMaterialsTypes(codeYear, codeOperator, codeMaterial);
        }
        public Register_PT_LocalPurchasesForRawMaterialsTypes UpdateRegister_PT_LocalPurchasesForRawMaterialsTypes(int CodeDeclaration, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_LocalPurchasesForRawMaterialsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_LocalPurchasesForRawMaterialsTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_LocalPurchasesForRawMaterialsTypes(declaration, codeMaterial);

            return declaration;
        }
        public void DeleteRegister_PT_LocalPurchasesForRawMaterialsTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_LocalPurchasesForRawMaterialsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_LocalPurchasesForRawMaterialsTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_LocalPurchasesForRawMaterialsTypes(declaration);
        }

        #endregion

        #region Register_PT_RawMaterialsConsumed

        public List<Register_PT_RawMaterialsConsumed> GetRegister_PT_RawMaterialsConsumedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_RawMaterialsConsumedByYearAndImporter(codeYear);
        }
        public Register_PT_RawMaterialsConsumed GetRegister_PT_RawMaterialsConsumedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsConsumedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_RawMaterialsConsumedDetail

        public List<Register_PT_RawMaterialsConsumedDetail> GetRegister_PT_RawMaterialsConsumedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsConsumedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_RawMaterialsConsumedDetail GetRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_RawMaterialsConsumedDetail AddRegister_PT_RawMaterialsConsumedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_RawMaterialsConsumedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_RawMaterialsConsumedDetail(declaration);

            return declaration;
        }
        public Register_PT_RawMaterialsConsumedDetail UpdateRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsConsumedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_RawMaterialsConsumedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_RawMaterialsConsumedTypes
        public Register_PT_RawMaterialsConsumedTypes GetRegister_PT_RawMaterialsConsumedTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_RawMaterialsConsumedTypes(codeYear, codeOperator, codeMaterial);
        }
        public List<Register_PT_RawMaterialsConsumedTypes> GetRegister_PT_RawMaterialsConsumedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_RawMaterialsConsumedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_RawMaterialsConsumedTypes(int codeYear, int codeOperator, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeMaterial");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_RawMaterialsConsumedTypes(codeYear, codeOperator, codeMaterial);
        }
        public Register_PT_RawMaterialsConsumedTypes UpdateRegister_PT_RawMaterialsConsumedTypes(int CodeDeclaration, int codeMaterial)
        {
            if (codeMaterial == 0) throw new ArgumentException("The para is null", "codeWaste");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsConsumedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsConsumedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_RawMaterialsConsumedTypes(declaration, codeMaterial);

            return declaration;
        }
        public void DeleteRegister_PT_RawMaterialsConsumedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_RawMaterialsConsumedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_RawMaterialsConsumedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_RawMaterialsConsumedTypes(declaration);
        }

        #endregion

        // End Raw Material 

        // Start Finished Products of Transformers

        #region Register_PT_FinishedProductsManufactured

        public List<Register_PT_FinishedProductsManufactured> GetRegister_PT_FinishedProductsManufacturedByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_FinishedProductsManufacturedByYearAndImporter(codeYear);
        }
        public Register_PT_FinishedProductsManufactured GetRegister_PT_FinishedProductsManufacturedByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsManufacturedByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_FinishedProductsManufacturedDetail

        public List<Register_PT_FinishedProductsManufacturedDetail> GetRegister_PT_FinishedProductsManufacturedDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsManufacturedDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_FinishedProductsManufacturedDetail GetRegister_PT_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_FinishedProductsManufacturedDetail AddRegister_PT_FinishedProductsManufacturedDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_FinishedProductsManufacturedDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_FinishedProductsManufacturedDetail(declaration);

            return declaration;
        }
        public Register_PT_FinishedProductsManufacturedDetail UpdateRegister_PT_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsManufacturedDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_FinishedProductsManufacturedDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_FinishedProductsManufacturedTypes
        public Register_PT_FinishedProductsManufacturedTypes GetRegister_PT_FinishedProductsManufacturedTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_FinishedProductsManufacturedTypes(codeYear, codeOperator, codeProduct);
        }
        public List<Register_PT_FinishedProductsManufacturedTypes> GetRegister_PT_FinishedProductsManufacturedTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsManufacturedTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_FinishedProductsManufacturedTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_FinishedProductsManufacturedTypes(codeYear, codeOperator, codeProduct);
        }
        public Register_PT_FinishedProductsManufacturedTypes UpdateRegister_PT_FinishedProductsManufacturedTypes(int CodeDeclaration, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_FinishedProductsManufacturedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsManufacturedTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_FinishedProductsManufacturedTypes(declaration, codeProduct);

            return declaration;
        }
        public void DeleteRegister_PT_FinishedProductsManufacturedTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_FinishedProductsManufacturedTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsManufacturedTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_FinishedProductsManufacturedTypes(declaration);
        }

        #endregion

        #region Register_PT_TotalSalesForFinishedProducts

        public List<Register_PT_TotalSalesForFinishedProducts> GetRegister_PT_TotalSalesForFinishedProductsByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_TotalSalesForFinishedProductsByYearAndImporter(codeYear);
        }
        public Register_PT_TotalSalesForFinishedProducts GetRegister_PT_TotalSalesForFinishedProductsByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_TotalSalesForFinishedProductsByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_TotalSalesForFinishedProductsDetail

        public List<Register_PT_TotalSalesForFinishedProductsDetail> GetRegister_PT_TotalSalesForFinishedProductsDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_TotalSalesForFinishedProductsDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_TotalSalesForFinishedProductsDetail GetRegister_PT_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_TotalSalesForFinishedProductsDetail AddRegister_PT_TotalSalesForFinishedProductsDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_TotalSalesForFinishedProductsDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_TotalSalesForFinishedProductsDetail(declaration);

            return declaration;
        }
        public Register_PT_TotalSalesForFinishedProductsDetail UpdateRegister_PT_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_TotalSalesForFinishedProductsDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_TotalSalesForFinishedProductsDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_TotalSalesForFinishedProductsTypes
        public Register_PT_TotalSalesForFinishedProductsTypes GetRegister_PT_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_TotalSalesForFinishedProductsTypes(codeYear, codeOperator, codeProduct);
        }
        public List<Register_PT_TotalSalesForFinishedProductsTypes> GetRegister_PT_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_TotalSalesForFinishedProductsTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_TotalSalesForFinishedProductsTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_TotalSalesForFinishedProductsTypes(codeYear, codeOperator, codeProduct);
        }
        public Register_PT_TotalSalesForFinishedProductsTypes UpdateRegister_PT_TotalSalesForFinishedProductsTypes(int CodeDeclaration, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_TotalSalesForFinishedProductsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_TotalSalesForFinishedProductsTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_TotalSalesForFinishedProductsTypes(declaration, codeProduct);

            return declaration;
        }
        public void DeleteRegister_PT_TotalSalesForFinishedProductsTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_TotalSalesForFinishedProductsTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_TotalSalesForFinishedProductsTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_TotalSalesForFinishedProductsTypes(declaration);
        }

        #endregion

        #region Register_PT_FinishedProductsStock

        public List<Register_PT_FinishedProductsStock> GetRegister_PT_FinishedProductsStockByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_FinishedProductsStockByYearAndImporter(codeYear);
        }
        public Register_PT_FinishedProductsStock GetRegister_PT_FinishedProductsStockByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsStockByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_FinishedProductsStockDetail

        public List<Register_PT_FinishedProductsStockDetail> GetRegister_PT_FinishedProductsStockDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsStockDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_FinishedProductsStockDetail GetRegister_PT_FinishedProductsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_FinishedProductsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_FinishedProductsStockDetail AddRegister_PT_FinishedProductsStockDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_FinishedProductsStockDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_FinishedProductsStockDetail(declaration);

            return declaration;
        }
        public Register_PT_FinishedProductsStockDetail UpdateRegister_PT_FinishedProductsStockDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_FinishedProductsStockDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsStockDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_FinishedProductsStockDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_FinishedProductsStockTypes
        public Register_PT_FinishedProductsStockTypes GetRegister_PT_FinishedProductsStockTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_FinishedProductsStockTypes(codeYear, codeOperator, codeProduct);
        }
        public List<Register_PT_FinishedProductsStockTypes> GetRegister_PT_FinishedProductsStockTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_FinishedProductsStockTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_FinishedProductsStockTypes(int codeYear, int codeOperator, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_FinishedProductsStockTypes(codeYear, codeOperator, codeProduct);
        }
        public Register_PT_FinishedProductsStockTypes UpdateRegister_PT_FinishedProductsStockTypes(int CodeDeclaration, int codeProduct)
        {
            if (codeProduct == 0) throw new ArgumentException("The para is null", "codeProduct");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_FinishedProductsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsStockTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_FinishedProductsStockTypes(declaration, codeProduct);

            return declaration;
        }
        public void DeleteRegister_PT_FinishedProductsStockTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_FinishedProductsStockTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_FinishedProductsStockTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_FinishedProductsStockTypes(declaration);
        }

        #endregion

        // End Finished Products of Transformers

        // Start ElectricityConsumption

        #region Register_PT_ElectricityConsumption

        public List<Register_PT_ElectricityConsumption> GetRegister_PT_ElectricityConsumptionByYearAndImporter(int codeYear)
        {
            return Db.GetRegister_PT_ElectricityConsumptionByYearAndImporter(codeYear);
        }
        public Register_PT_ElectricityConsumption GetRegister_PT_ElectricityConsumptionByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_ElectricityConsumptionByYearAndImporter(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_ElectricityConsumptionDetail

        public List<Register_PT_ElectricityConsumptionDetail> GetRegister_PT_ElectricityConsumptionDetailByYearAndImporter(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_ElectricityConsumptionDetailByYearAndImporter(codeYear, codeOperator);
        }
        public Register_PT_ElectricityConsumptionDetail GetRegister_PT_ElectricityConsumptionDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");

            return Db.GetRegister_PT_ElectricityConsumptionDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
        }
        public Register_PT_ElectricityConsumptionDetail AddRegister_PT_ElectricityConsumptionDetail(int codeDeclarationType, int codeMonth, double value)
        {
            var declaration = new Register_PT_ElectricityConsumptionDetail()
            {
                CodeDeclarationType = codeDeclarationType,
                CodeMonth = codeMonth,
                Total_T_ = value,
                DateFirstEntry = DateTime.Now
            };
            Db.AddRegister_PT_ElectricityConsumptionDetail(declaration);

            return declaration;
        }
        public Register_PT_ElectricityConsumptionDetail UpdateRegister_PT_ElectricityConsumptionDetailByCodeDTypeAndMonth(int codeDeclarationType, int codeMonth, double value)
        {
            if (codeDeclarationType == 0) throw new ArgumentException("The codeDeclarationType is null");
            if (codeMonth == 0) throw new ArgumentException("The codeMonth is null");
            if (value == 0) throw new ArgumentException("The value is null");
            var declaration = this.GetRegister_PT_ElectricityConsumptionDetailByCodeDTypeAndMonth(codeDeclarationType, codeMonth);
            if (declaration == null) throw new Exception("No Register_PT_ElectricityConsumptionDetail with the supplied codeDeclarationType and codeMonth was found in database !!");

            return Db.UpdateRegister_PT_ElectricityConsumptionDetailByCodeDTypeAndMonth(declaration, value);
        }

        #endregion

        #region Register_PT_ElectricityConsumptionTypes
        public Register_PT_ElectricityConsumptionTypes GetRegister_PT_ElectricityConsumptionTypes(int codeYear, int codeOperator, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            return Db.GetRegister_PT_ElectricityConsumptionTypes(codeYear, codeOperator, codeElectricityConsumption);
        }
        public List<Register_PT_ElectricityConsumptionTypes> GetRegister_PT_ElectricityConsumptionTypes(int codeYear, int codeOperator)
        {
            return Db.GetRegister_PT_ElectricityConsumptionTypes(codeYear, codeOperator);
        }
        public void AddRegister_PT_ElectricityConsumptionTypes(int codeYear, int codeOperator, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (codeOperator == 0) throw new ArgumentException("The para is null", "codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null", "codeYear");

            Db.AddRegister_PT_ElectricityConsumptionTypes(codeYear, codeOperator, codeElectricityConsumption);
        }
        public Register_PT_ElectricityConsumptionTypes UpdateRegister_PT_ElectricityConsumptionTypes(int CodeDeclaration, int codeElectricityConsumption)
        {
            if (codeElectricityConsumption == 0) throw new ArgumentException("The para is null", "codeElectricityConsumption");
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_ElectricityConsumptionTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_ElectricityConsumptionTypes with the supplied id was found in database !");

            Db.UpdateRegister_PT_ElectricityConsumptionTypes(declaration, codeElectricityConsumption);

            return declaration;
        }
        public void DeleteRegister_PT_ElectricityConsumptionTypes(int CodeDeclaration)
        {
            if (CodeDeclaration == 0) throw new ArgumentException("The para is null", "CodeDeclaration");

            var declaration = Db.GetRegister_PT_ElectricityConsumptionTypes(CodeDeclaration);
            if (declaration == null) throw new Exception("No Register_PT_ElectricityConsumptionTypes with the supplied id was found in database !");

            Db.DeleteRegister_PT_ElectricityConsumptionTypes(declaration);
        }

        #endregion

        // End ElectricityConsumption

        #region Register_PT_MonitoringImportsForRawMaterialsDetail

        public Register_PT_MonitoringImportsForRawMaterialsDetail AddRegister_PT_MonitoringImportsForRawMaterialsDetail(int codeYear, int codeOperator, Register_PT_MonitoringImportsForRawMaterialsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PT_MonitoringImportsForRawMaterialsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PT_MonitoringImportsForRawMaterialsDetail GetRegister_PT_MonitoringImportsForRawMaterialsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PT_MonitoringImportsForRawMaterialsDetailById(id);
        }

        public void UpdateRegister_PT_MonitoringImportsForRawMaterialsDetail(int codeDeclarationToUpdate, Register_PT_MonitoringImportsForRawMaterialsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PT_MonitoringImportsForRawMaterialsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PT_MonitoringImportsForRawMaterialsDetail with the supplied id was found in database !");

            declarationToUpdate.CodeCurrency = declaration.CodeCurrency;
            declarationToUpdate.CodeSourceCountry = declaration.CodeSourceCountry;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CodePEGrade = declaration.CodePEGrade;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.InvoiceAmount = declaration.InvoiceAmount;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;

            Db.UpdateRegister_PT_MonitoringImportsForRawMaterialsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PT_MonitoringImportsForRawMaterialsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PT_MonitoringImportsForRawMaterialsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PT_MonitoringImportsForRawMaterialsDetail with the supplied id was found in database !");

            Db.DeleteRegister_PT_MonitoringImportsForRawMaterialsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PT_MonitoringImportsForRawMaterials

        public Register_PT_MonitoringImportsForRawMaterials GetRegister_PT_MonitoringImportsForRawMaterialsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PT_MonitoringImportsForRawMaterialsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_MonitoringLocalPurchasesForRawMaterials

        public Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail AddRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(int codeYear, int codeOperator, Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetailById(id);
        }

        public void UpdateRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(int codeDeclarationToUpdate, Register_PT_MonitoringLocalPurchasesForRawMaterialsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PT_MonitoringLocalPurchasesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.CodePEGrade = declaration.CodePEGrade;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.PurchaseDate = declaration.PurchaseDate.Date;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate.Date;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;

            Db.UpdateRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PT_MonitoringLocalPurchasesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PT_MonitoringLocalPurchasesForRawMaterialsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PT_MonitoringLocalPurchasesForRawMaterials

        public Register_PT_MonitoringLocalPurchasesForRawMaterials GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PT_MonitoringLocalPurchasesForRawMaterialsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_PT_MonitoringSalesForFinishedProductsDetail

        public Register_PT_MonitoringSalesForFinishedProductsDetail AddRegister_PT_MonitoringSalesForFinishedProductsDetail(int codeYear, int codeOperator, Register_PT_MonitoringSalesForFinishedProductsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PT_MonitoringSalesForFinishedProductsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PT_MonitoringSalesForFinishedProductsDetail GetRegister_PT_MonitoringSalesForFinishedProductsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PT_MonitoringSalesForFinishedProductsDetailById(id);
        }

        public void UpdateRegister_PT_MonitoringSalesForFinishedProductsDetail(int codeDeclarationToUpdate, Register_PT_MonitoringSalesForFinishedProductsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PT_MonitoringSalesForFinishedProductsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PT_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.CodeProduct = declaration.CodeProduct;
            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.OrderReceiptNumber = declaration.OrderReceiptNumber;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.SaleDate = declaration.SaleDate;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;

            Db.UpdateRegister_PT_MonitoringSalesForFinishedProductsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PT_MonitoringSalesForFinishedProductsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PT_MonitoringSalesForFinishedProductsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PT_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PT_MonitoringSalesForFinishedProductsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PT_MonitoringSalesForFinishedProducts

        public Register_PT_MonitoringSalesForFinishedProducts GetRegister_PT_MonitoringSalesForFinishedProductsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PT_MonitoringSalesForFinishedProductsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        // End polyethylene transformers (PT)

        // End Bidouh Mustapha

        #region Register_PD_MonitoringImportsForRawMaterialsDetail

        public Register_PD_MonitoringImportsForRawMaterialsDetail AddRegister_PD_MonitoringImportsForRawMaterialsDetail(int codeYear, int codeOperator, Register_PD_MonitoringImportsForRawMaterialsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PD_MonitoringImportsForRawMaterialsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PD_MonitoringImportsForRawMaterialsDetail GetRegister_PD_MonitoringImportsForRawMaterialsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PD_MonitoringImportsForRawMaterialsDetailById(id);
        }

        public void UpdateRegister_PD_MonitoringImportsForRawMaterialsDetail(int codeDeclarationToUpdate, Register_PD_MonitoringImportsForRawMaterialsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PD_MonitoringImportsForRawMaterialsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PD_MonitoringImportsForRawMaterialsDetail with the supplied id was found in database !");

            declarationToUpdate.CodePEGrade = declaration.CodePEGrade;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;
            declarationToUpdate.CustomsRegistryNumber = declaration.CustomsRegistryNumber;
            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.ProformaInvoiceNumber = declaration.ProformaInvoiceNumber;
            declarationToUpdate.FinalInvoiceNumber = declaration.FinalInvoiceNumber;
            declarationToUpdate.ImportLicenseNumber = declaration.ImportLicenseNumber;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Quantity_T_ = declaration.Quantity_T_;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.Supplier = declaration.Supplier;
            declarationToUpdate.Date = declaration.Date;

            Db.UpdateRegister_PD_MonitoringImportsForRawMaterialsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PD_MonitoringImportsForRawMaterialsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PD_MonitoringImportsForRawMaterialsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PD_MonitoringImportsForRawMaterialsDetail with the supplied id was found in database !");

            Db.DeleteRegister_PD_MonitoringImportsForRawMaterialsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PD_MonitoringImportsForRawMaterials

        public Register_PD_MonitoringImportsForRawMaterials GetRegister_PD_MonitoringImportsForRawMaterialsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PD_MonitoringImportsForRawMaterialsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region Register_PD_MonitoringSalesForRawMaterialsDetail

        public Register_PD_MonitoringSalesForRawMaterialsDetail AddRegister_PD_MonitoringSalesForRawMaterialsDetail(int codeYear, int codeOperator, Register_PD_MonitoringSalesForRawMaterialsDetail declarationDetail)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.AddRegister_PD_MonitoringSalesForRawMaterialsDetail(codeYear, codeOperator, declarationDetail);
        }

        public Register_PD_MonitoringSalesForRawMaterialsDetail GetRegister_PD_MonitoringSalesForRawMaterialsDetailById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetRegister_PD_MonitoringSalesForRawMaterialsDetailById(id);
        }

        public void UpdateRegister_PD_MonitoringSalesForRawMaterialsDetail(int codeDeclarationToUpdate, Register_PD_MonitoringSalesForRawMaterialsDetail declaration)
        {
            if (codeDeclarationToUpdate == 0) throw new ArgumentException("The para is null : codeDeclarationToUpdate");

            var declarationToUpdate = this.GetRegister_PD_MonitoringSalesForRawMaterialsDetailById(codeDeclarationToUpdate);
            if (declarationToUpdate == null) throw new ArgumentException("No Register_PD_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            declarationToUpdate.DeliveryNumber = declaration.DeliveryNumber;
            declarationToUpdate.CodeClient = declaration.CodeClient;
            declarationToUpdate.CodePerformanceBondType = declaration.CodePerformanceBondType;
            declarationToUpdate.InvoiceNumber = declaration.InvoiceNumber;
            declarationToUpdate.DeliveryReceiptNumber = declaration.DeliveryReceiptNumber;
            declarationToUpdate.SaleDate = declaration.SaleDate;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.PerformanceBondNumber = declaration.PerformanceBondNumber;
            declarationToUpdate.PerformanceDate = declaration.PerformanceDate;
            declarationToUpdate.Quantity_KG_ = declaration.Quantity_KG_;
            declarationToUpdate.Mark = declaration.Mark;
            declarationToUpdate.Reference = declaration.Reference;
            declarationToUpdate.CodeMaterial = declaration.CodeMaterial;
            declarationToUpdate.CodePEGrade = declaration.CodePEGrade;
            declarationToUpdate.CodeTechnicalApplication = declaration.CodeTechnicalApplication;

            Db.UpdateRegister_PD_MonitoringSalesForRawMaterialsDetail(declarationToUpdate);
        }

        public void DeleteRegister_PD_MonitoringSalesForRawMaterialsDetail(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetRegister_PD_MonitoringSalesForRawMaterialsDetailById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PD_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteRegister_PD_MonitoringSalesForRawMaterialsDetail(declarationToDelete);
        }

        #endregion

        #region Register_PD_MonitoringSalesForRawMaterials

        public Register_PD_MonitoringSalesForRawMaterials GetRegister_PD_MonitoringSalesForRawMaterialsByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetRegister_PD_MonitoringSalesForRawMaterialsByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion


        #region LocalPurchaseAuthorisation

        public LocalPurchaseAuthorisation AddLocalPurchaseAuthorisation(LocalPurchaseAuthorisation localPurchaseAuthorisation)
        {
            return Db.AddLocalPurchaseAuthorisation(localPurchaseAuthorisation);
        }

        public LocalPurchaseAuthorisation GetLocalPurchaseAuthorisationById(int id)
        {
            if (id == 0) throw new ArgumentException("The para is null : id");

            return Db.GetLocalPurchaseAuthorisationById(id);
        }

        public void UpdateLocalPurchaseAuthorisation(int codeAuthorisationToUpdate, LocalPurchaseAuthorisation authorisation)
        {

            if (codeAuthorisationToUpdate == 0) throw new ArgumentException("The para is null : codeAuthorisationToUpdate");

            var authorisationToUpdate = authorisation; //this.GetLocalPurchaseAuthorisationById(codeAuthorisationToUpdate);
            if (authorisationToUpdate == null) throw new ArgumentException("No UpdateLocalPurchaseAuthorisation with the supplied id was found in database !");


            Db.UpdateLocalPurchaseAuthorisation(authorisationToUpdate);
        }

        public void UpdateStateLocalPurchaseAuthorisation(int codeAuthorisationToUpdate, LocalPurchaseAuthorisation authorisation)
        {
            if (codeAuthorisationToUpdate == 0) throw new ArgumentException("The para is null : codeAuthorisationToUpdate");

            var authorisationToUpdate = authorisation;
            if (authorisationToUpdate == null) throw new ArgumentException("No UpdateLocalPurchaseAuthorisation with the supplied id was found in database !");

            Db.UpdateStateLocalPurchaseAuthorisation(authorisationToUpdate);
        }



        public void DeleteLocalPurchaseAuthorisation(int codeDeclarationToDelete)
        {
            if (codeDeclarationToDelete == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var declarationToDelete = this.GetLocalPurchaseAuthorisationById(codeDeclarationToDelete);
            if (declarationToDelete == null) throw new ArgumentException("No Register_PD_MonitoringSalesForPlasticWasteDetail with the supplied id was found in database !");

            Db.DeleteLocalPurchaseAuthorisation(declarationToDelete);
        }

        public List<LocalPurchaseAuthorisation> GetLocalPurchaseAuthorisationByYearAndOperrator(int codeYear, int codeOperator)
        {
            if (codeOperator == 0) throw new ArgumentException("The para is null : codeOperator");
            if (codeYear == 0) throw new ArgumentException("The para is null : codeYear");

            return Db.GetLocalPurchaseAuthorizationByYearAndOperrator(codeYear, codeOperator);
        }

        #endregion

        #region LocalPurchaseAuthorisationMaterialsAndPEGrades
        public void DeleteLocalPurchaseAuthorisationMaterialsAndPEGrades(int codeAuthorization)
        {
            if (codeAuthorization == 0) throw new ArgumentException("The para is null : codeDeclarationToDelete");

            var authorization = GetLocalPurchaseAuthorisationById(codeAuthorization);
            if (authorization == null) throw new ArgumentException("No LocalPurchaseAuthorisationMaterialsAndPEGrades with the supplied id was found in database !");

            Db.DeleteLocalPurchaseAuthorisationMaterialsAndPEGrades(authorization);
        }

        public void UpdateLocalPurchaseAuthorisationMaterialsAndPEGrades(LocalPurchaseAuthorisation authorisation)
        {
            if (authorisation == null) throw new ArgumentException("The para is null : authorisation");

            Db.UpdateLocalPurchaseAuthorisationMaterialsAndPEGrades(authorisation);
        }

        #endregion

        #region BilanMatiere
        public int GetTransformateursBilanMatiere(int codeOperator, int codeYear)
        {
            return Db.GetTransformateursBilanMatiere(codeOperator, codeYear);
        }
        public int GetDistributeursBilanMatiere(int codeOperator, int codeYear)
        {
            return Db.GetDistributeursBilanMatiere(codeOperator, codeYear);
        }
        public int GetRecycleursBilanMatiere(int codeOperator, int codeYear)
        {
            return Db.GetRecycleursBilanMatiere(codeOperator, codeYear);
        }
        public int GetImportersExportersBilanMatiere(int codeOperator, int codeYear)
        {
            return Db.GetImportersExportersBilanMatiere(codeOperator, codeYear);
        }

        public BilanMatiere GetBilanMatiereValues(int codeOperator, int codeYear)
        {
            return Db.GetBilanMatiereValues(codeOperator, codeYear);
        }
        #endregion

        //-youssef 19042024

        #region FormesJuridique
        public List<FormesJuridique> GetFormesJuridique()
        {
            return Db.GetFormesJuridique();
        }

        #endregion

        #region ActivitesDeclarantes
        public List<ActivitesDeclarante> GetActivitesDeclarantes()
        {
            return Db.GetActivitesDeclarantes();
        }
        public List<ActivitesDeclarante> GetActivitesDeclarantesById(int id)
        {
            return Db.GetActivitesDeclarantesById(id);
        }
        public List<ActivitesDeclarante> GetActivitesDeclarantesByIdOperatorTypes(int IdOperatorTypes)
        {
            return Db.GetActivitesDeclarantesByIdOperatorTypes(IdOperatorTypes);
        }
        #endregion

    }
}
