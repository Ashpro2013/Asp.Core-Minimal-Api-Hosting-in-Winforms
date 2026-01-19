using Microsoft.AspNetCore.Builder;

namespace ApiInWinforms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            StartApiServer();
            Application.Run(new Form1());
        }
        static void StartApiServer()
        {
            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();

            app.MapGet("/api/items", () => "Hello from WinForms");

            Task.Run(() => app.Run("http://0.0.0.0:5005"));
        }
    }
}