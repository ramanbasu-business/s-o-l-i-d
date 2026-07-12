using System;

namespace SOLID.NONDIP
{
    public class NonDIPExample
    {
        public void Run()
        {
            Console.WriteLine("Non-DIP example:");
            Console.WriteLine("The exporter creates concrete loggers itself, so the class is tightly coupled.");
            Console.WriteLine();

            var exporter = new DataExporter();
            exporter.ExportDataFromFile();

            Console.WriteLine();
            Console.WriteLine("Non-DIP idea: changing the logger usually means changing the exporter.");
        }
    }

    public class DataExporter
    {
        public void ExportDataFromFile()
        {
            try
            {
                throw new InvalidOperationException("Demo failure while exporting data.");
            }
            catch (InvalidOperationException exception)
            {
                var logger = new FileLogger();
                logger.LogMessage(exception.Message);
            }
            catch (Exception exception)
            {
                var logger = new DatabaseLogger();
                logger.LogMessage(exception.Message);
            }
        }
    }

    public class FileLogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"FileLogger: {message}");
        }
    }

    public class DatabaseLogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"DatabaseLogger: {message}");
        }
    }
}
