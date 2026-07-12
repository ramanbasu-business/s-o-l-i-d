using Microsoft.Data.SqlClient;
using System;

namespace SOLID.DIP
{
    public class DIPExample
    {
        public void Run()
        {
            Console.WriteLine("DIP example:");
            Console.WriteLine("The exporter depends on an abstraction, so the logger can change safely.");
            Console.WriteLine();

            var fileExport = new DataExporter(new FileLogger());
            fileExport.ExportData("Customer report");

            var databaseExport = new DataExporter(new DatabaseLogger());
            databaseExport.ExportData("Sales report");

            Console.WriteLine();
            Console.WriteLine("DIP idea: the high-level exporter does not know which logger it uses.");
        }
    }


    // Main Execution
    public class DataExporter
    {
        public void ExportDataFromFile()
        {
            ExceptionLogger exceptionLogger;

            try
            {
                // code to export data to database
            }
            catch (IOException e)
            {
                exceptionLogger = new ExceptionLogger(new DBLogger());
                exceptionLogger.LogException(e);
            }
            catch (SqlException e)
            {
                exceptionLogger = new ExceptionLogger(new FileLogger());
                exceptionLogger.LogException(e);
            }
            catch (Exception e)
            {
                exceptionLogger = new ExceptionLogger(new FileLogger());
                exceptionLogger.LogException(e);
            }
        }
    }


    public interface ILogger
    {
        void LogMessage(string message);
    }

    public class ExceptionLogger
    {
        private readonly ILogger logger;

        public ExceptionLogger(ILogger pLogger)
        {
            this.logger = pLogger;
        }

        //public void LogMessage(Exception aException)
        //{
        //    //Console.WriteLine($"ExceptionLogger: {message}");

        //    FileLogger fileLogger = new FileLogger();
        //    fileLogger.LogMessage(GetUserReadableMessage(aException));
        //}

        //public void LogToDatabase(Exception aException)
        //{
        //    // code to log exception to database
        //    DBLogger dBLogger = new DBLogger();
        //    dBLogger.LogMessage(GetUserReadableMessage(aException));
        //}

        public void LogException(Exception aException)
        {
            string strMessage = GetUserReadableMessage(aException);
            this.logger.LogMessage(strMessage);
        }

        private string GetUserReadableMessage(Exception aException)
        {
            // code to convert Exception's stack trace and message to user readable format.
            return aException.Message;
        }
    }



    public class FileLogger : ILogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"FileLogger: {message}");
        }
    }

    public class DBLogger : ILogger
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"DBLogger: {message}");
        }
    }

}

