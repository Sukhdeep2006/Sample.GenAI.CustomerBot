using System.Configuration;
using System.Reflection;

namespace Sample.GenAI.DataAccessLayer.Configuration
{
    public static class ConfigurationHelper
    {
        public static string GetDatabaseFolderPath()
        {
            // Get the directory where the DataAccessLayer assembly is located
            var assemblyLocation = Assembly.GetExecutingAssembly().Location;
            var assemblyDirectory = Path.GetDirectoryName(assemblyLocation) ?? AppDomain.CurrentDomain.BaseDirectory;
            var projectDatabasePath = Path.Combine(assemblyDirectory, "Database");
            
            if (Directory.Exists(projectDatabasePath))
            {
                return projectDatabasePath;
            }

            string? databasePath = null;
            var configPath = Path.Combine(assemblyDirectory, "DAL-App.config");
            
            if (File.Exists(configPath))
            {
                try
                {
                    var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = configPath };
                    var configuration = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
                    
                    databasePath = configuration.AppSettings.Settings["DatabaseFolderPath"]?.Value;
                }
                catch
                {
                }
            }

            if (!string.IsNullOrEmpty(databasePath) && Directory.Exists(databasePath))
            {
                return databasePath;
            }

            throw new DirectoryNotFoundException(
                $"Database folder not found. Searched locations:\n" +
                $"1. Project folder: {projectDatabasePath}\n" +
                $"2. Config setting: {databasePath ?? "not specified or not found"}");
        }
    }
}
