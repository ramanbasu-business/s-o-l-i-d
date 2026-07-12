using System;

namespace SOLID.NONDIP
{
    public class NonDIPExample
    {
        public void Run()
        {
            Console.WriteLine("DIP example:");
            Console.WriteLine("High-level code depends on abstractions, not concrete classes. Avoid Tightly Coupled classes");

            Console.WriteLine("The DataExporter class depends on the ILogger interface, not on a specific logger implementation.");
            Console.WriteLine();

            var fileExporter = new DataExporter();
            fileExporter.ExportDataFromFile();

            Console.WriteLine();
            Console.WriteLine("DIP idea: the exporter stays unchanged even when the logging detail changes.");
        }
    }

    public class FileLogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"FileLogger: {message}");
        }
    }

    public class DBLogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"DBLogger: {message}");
        }
    }


    /// <summary>
    ///  Whenever the client wants to introduce a new logger, we must alter ExceptionLogger by adding a new method.
    ///  Why does this issue occur? 
    ///  Because ExceptionLogger directly contacts the low-level classes FileLogger and 
    ///  DbLogger to log the exception. This is tight coupliing.
    /// </summary>
        public class ExceptionLogger
        {
            public void LogMessage(Exception aException)
            {
                //Console.WriteLine($"ExceptionLogger: {message}");

                FileLogger fileLogger = new FileLogger();
                fileLogger.LogMessage(GetUserReadableMessage(aException));
            }

            public void LogToDatabase(Exception aException)
            {
                // code to log exception to database
                DBLogger dBLogger = new DBLogger();
                dBLogger.LogMessage(GetUserReadableMessage(aException));
            }

            private string GetUserReadableMessage(Exception aException)
            {
                // code to convert Exception's stack trace and message to user readable format.
                return aException.Message;
            }
        }

    public class DataExporter
    {
        public void ExportDataFromFile()
        {
            try
            {
                // code to export data to database
            }
            catch (IOException e)
            {
                new ExceptionLogger().LogToDatabase(e);
            }
            catch (Exception e)
            {
                new ExceptionLogger().LogMessage(e);
            }
        }
    }

}
