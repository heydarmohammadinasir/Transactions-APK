using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Mopups.Hosting;
using Plugin.LocalNotification;
using System.Runtime.InteropServices;
using Transactions.Services;
using Transactions.ViewModels;
using Transactions.Views;

namespace Transactions
{    
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            // 🔧 مقداردهی اولیه SQLite
            SQLitePCL.Batteries_V2.Init();

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() // Toolkit
                .UseLocalNotification() // فعال‌سازی نوتیفیکیشن
                .ConfigureMopups()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("IRANSansWeb Persian.ttf", "IRANSansWeb");                    
                });

            // گرفتن مسیر دیتابیس
            string dbPath = GetDatabasePath();
            builder.Services.AddSingleton(s => new DatabaseService(dbPath));
            builder.Services.AddSingleton(s =>
            {
                if (!File.Exists(dbPath))
                {
                    return new DatabaseService(dbPath);
                }
                else
                {
                    return new DatabaseService(dbPath);
                }
            });

            //builder.Services.AddSingleton<DatabaseService>(s => new DatabaseService(s.GetRequiredService<DatabaseService>()));
            builder.Services.AddSingleton<TransactionService>();

            builder.Services.AddSingleton<TransactionsPage>();                 
            builder.Services.AddSingleton<SettingsPage>();
            builder.Services.AddSingleton<TransactionsVM>();
            builder.Services.AddSingleton<SettingsPageVM>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            return app;
        }
        private static string GetDatabasePath()
        {
            string dbFileName = "Transactions.db";
            string folder;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
            else
            {
#if ANDROID
                folder = FileSystem.AppDataDirectory;
#elif IOS
                folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
#else
                folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
#endif
            }

            return Path.Combine(folder, dbFileName);
        }
    }
}