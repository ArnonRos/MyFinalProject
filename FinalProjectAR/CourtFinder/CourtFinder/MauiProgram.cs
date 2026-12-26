using Microsoft.Extensions.Logging;
using Services;
using ViewModels;
using Views;

namespace CourtFinder
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // רישום שירות מסד הנתונים כ-Singleton (מופע יחיד לכל חיי האפליקציה)
            builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

            // רישום ה-ViewModels והדפים שמשתמשים בשירות
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<ResultsViewModel>();
            builder.Services.AddTransient<CourtDetailsViewModel>();
            builder.Services.AddTransient<FavoritesViewModel>();
            builder.Services.AddTransient<UpdateDetailsViewModel>();
            builder.Services.AddTransient<AdminViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ResultsPage>();
            builder.Services.AddTransient<CourtDetailsPage>();
            builder.Services.AddTransient<FavoritesPage>();
            builder.Services.AddTransient<UpdateDetailsPage>();
            builder.Services.AddTransient<AdminPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
