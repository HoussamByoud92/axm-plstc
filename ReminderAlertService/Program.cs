using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DataAccess;
using Helpers;
using Utilities;

namespace ReminderAlertService
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                var date = DateTime.Now;

                var monthlyReminderDaysFromConfig = ConfigurationManager.AppSettings["MonthlyReminderDays"] as string;
                var monthlyReminderDays = GetMonthlyDays(monthlyReminderDaysFromConfig);

                var monthlyOverdueNotificationDays = ConfigurationManager.AppSettings["MonthlyOverdueNotificationDays"] as string;
                var monthlyOverdueDays = GetMonthlyDays(monthlyOverdueNotificationDays);

                var verificationForThePreviousMonthValue = ConfigurationManager.AppSettings["VerificationForThePreviousMonth"] as string;
                var verificationForThePreviousMonth = GetMonthlyDaysProperties(verificationForThePreviousMonthValue);

                Year year;
                using (var u = new UtilitiesClass())
                {
                    year = u.GetYearByName(date.Year);
                }
                LocalLogging("Start get Reminder Alert", null);
                foreach (var d in monthlyReminderDays)
                {
                    if (d == date.Day)
                    {
                        using (var u = new UtilitiesClass())
                        {
                            var declarants = u.GetDeclarantsMustCompleteRegister2(year.Id, date.Month);
                            var registerRemindersNotifications = new List<RegistersRemindersNotification>();
                            declarants.ForEach(x =>
                            {
                                registerRemindersNotifications.Add(new RegistersRemindersNotification
                                {
                                    CodeDeclarant = x.Id,
                                    CodeYear = year.Id,
                                    CodeMonth = date.Month,
                                    ReminderSent = false
                                });
                            });
                            u.AddRegistersRemindersNotifications(registerRemindersNotifications);
                        }
                    }
                    else continue;
                }
                LocalLogging("End get Reminder Alert", null);
                LocalLogging("Start get delay Alert", null);
                var index = 0;
                foreach (var d in monthlyOverdueDays)
                {
                    var propertie = verificationForThePreviousMonth[index];
                    index++;

                    if (d == date.Day)
                    {
                        using (var u = new UtilitiesClass())
                        {
                            var declarantsWithMonthsLate = u.GetDeclarantsWithMonthsLate(year.Id, date.Month, !propertie);

                            var registersDelayNotifications = new List<RegistersDelayNotification>();
                            foreach (var item in declarantsWithMonthsLate)
                            {
                                var lastName = item.Value.Last().Name;

                                registersDelayNotifications.Add(new RegistersDelayNotification
                                {
                                    CodeDeclarant = item.Key.Id,
                                    CodeYear = year.Id,
                                    CodeMonth = date.Month,
                                    DelayNotificationSent = false,
                                    LateMonthsName = item.Value.Select(a => a.Name).Aggregate(
                                          (current, next) => next != lastName ? current + ", " + next : current + " et " + next),
                                    LateMonthsArabicName = item.Value.Select(a => a.ArabicName).Aggregate(
                                          (current, next) => current + " و " + next),
                                });
                            }
                            u.AddRegistersDelayNotifications(registersDelayNotifications);
                        }
                    }
                    else continue;
                }
                LocalLogging("End get delay Alert", null);
                SendRemindersNotification(year.Id, date.Month);
                SendDelayNotification(year.Id);
            }
            catch (Exception ex)
            {
                LocalLogging("Global Error", ex);
            }
        }

        public static void SendRemindersNotification(int codeYear, int codeMonth)
        {
            var reminderNotificationRangeValue = ConfigurationManager.AppSettings["ReminderNotificationRange"] as string;
            if (!int.TryParse(reminderNotificationRangeValue, out var reminderNotificationRange))
                throw new ArgumentException("Couldn't parse the value !", "ReminderNotificationRange");
            var timeToSleepValue = ConfigurationManager.AppSettings["TimeToSleep"] as string;
            if (!int.TryParse(timeToSleepValue, out var timeToSleep)) 
                throw new Exception("unable to parse timeToSleep found in configuration file");

            using (var u = new UtilitiesClass())
            {
                var notificationsToSent = u.GetRegistersRemindersNotificationsByRange(codeYear, codeMonth, reminderNotificationRange);
                while(notificationsToSent != null)
                {
                    new EmailingClass().SendReminder(notificationsToSent);
                    u.UpdateRegistersRemindersNotificationsByRange(notificationsToSent);
                    Thread.Sleep(timeToSleep);
                    notificationsToSent = u.GetRegistersRemindersNotificationsByRange(codeYear, codeMonth, reminderNotificationRange);
                }
            }               
        }

        public static void SendDelayNotification(int codeYear)
        {
            var overdueNotificationRangeValue = ConfigurationManager.AppSettings["OverdueNotificationRange"] as string;
            if (!int.TryParse(overdueNotificationRangeValue, out var overdueNotificationRange))
                throw new ArgumentException("Couldn't parse the value !", "OverdueNotificationRange");
            var timeToSleepValue = ConfigurationManager.AppSettings["TimeToSleep"] as string;
            if (!int.TryParse(timeToSleepValue, out var timeToSleep))
                throw new Exception("unable to parse timeToSleep found in configuration file");

            using (var u = new UtilitiesClass())
            {
                var notificationsToSent = u.GetRegistersDelayNotificationsByRange(codeYear, overdueNotificationRange);
                while (notificationsToSent != null)
                {
                    new EmailingClass().SendDelayNotification(notificationsToSent);
                    u.UpdateRegistersDelayNotificationsByRange(notificationsToSent);
                    Thread.Sleep(timeToSleep);
                    notificationsToSent = u.GetRegistersDelayNotificationsByRange(codeYear, overdueNotificationRange);
                }
            }
        }

        public static List<int> GetMonthlyDays(string monthlyDaysFromConfig)
        {
            var monthlyDays = new List<int>();
            int configDay;

            if (monthlyDaysFromConfig.Contains(';'))
            {
                monthlyDaysFromConfig.Split(';').ToList().ForEach(x =>
                {
                    if (!int.TryParse(x, out configDay))
                        throw new ArgumentException("Couldn't parse the value!", "monthlyDaysFromConfig");
                    monthlyDays.Add(configDay);
                });
            }
            else
            {
                if (!int.TryParse(monthlyDaysFromConfig, out configDay))
                    throw new ArgumentException("Couldn't parse the value!", "monthlyDaysFromConfig");
                monthlyDays.Add(configDay);
            }
            return monthlyDays;
        }

        public static List<bool> GetMonthlyDaysProperties(string verificationForThePreviousMonthFromConfig)
        {
            var monthlyDaysProperties = new List<bool>();
            bool configPropertie;

            if (verificationForThePreviousMonthFromConfig.Contains(';'))
            {
                verificationForThePreviousMonthFromConfig.Split(';').ToList().ForEach(x =>
                {
                    if (!bool.TryParse(x, out configPropertie))
                        throw new ArgumentException("Couldn't parse the value!", "verificationForThePreviousMonthFromConfig");
                    monthlyDaysProperties.Add(configPropertie);
                });
            }
            else
            {
                if (!bool.TryParse(verificationForThePreviousMonthFromConfig, out configPropertie))
                    throw new ArgumentException("Couldn't parse the value!", "verificationForThePreviousMonthFromConfig");
                monthlyDaysProperties.Add(configPropertie);
            }
            return monthlyDaysProperties;
        }

        private static void LocalLogging(string msg, Exception exp = null)
        {
            try
            {
                Console.WriteLine(msg);

                var w = File.AppendText(ConfigurationManager.AppSettings["LogFilePath"] + "LOG_AlertService_" + HelperClass.GetWeekNumber() + "_" + DateTime.Now.Year + ".txt");
                w.WriteLine(DateTime.Now + " : " + msg);
                if (exp != null)
                {
                    w.WriteLine("Exception : " + exp);
                    if (exp.InnerException != null) w.WriteLine("Inner Exception : " + exp.InnerException);
                }
                w.Close();
            }
            catch
            {
                // ignored
            }
        }
    }
}

