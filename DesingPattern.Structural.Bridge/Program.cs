// See https://aka.ms/new-console-template for more information

INotificationChannel channel = new WhatsAppNotificationChannel();

var welcomeNotification = new WelcomeNotification(channel);
welcomeNotification.Notify("We are happy to see you here!");

channel = new EmailNotificationChannel();
var dailyReportNotification = new DailyReportNotification(channel);
dailyReportNotification.Notify("Today the FED will decided to cut or not the basic interest rate.");