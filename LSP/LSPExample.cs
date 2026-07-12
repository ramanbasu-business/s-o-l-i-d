using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP
{
    public class LSPExample
    {
        public void Run()
        {
            Console.WriteLine("LSP example:");
            Console.WriteLine("A readable file is expected.");
            Console.WriteLine("A writable file is expected.");
            Console.WriteLine();


            var readableFiles = new List<IReadableSqlFile>
            {
                new SqlFile("create-users.sql", "CREATE TABLE Users (...);"),
                new ReadOnlySqlFile("view-users.sql", "SELECT * FROM Users;")
            };

            var fileManager = new SqlFileManager();


            Console.WriteLine("Text loaded from readable files:");
            Console.WriteLine(fileManager.GetTextFromFiles(readableFiles));

            var writableFiles = new List<IWritableSqlFile>
            {
                new SqlFile("create-users.sql", "CREATE TABLE Users (...);"),
                new SqlFile("add-index.sql", "CREATE INDEX IX_Users_Email ON Users(Email);")
            };

            Console.WriteLine("Saving writable files:");
            fileManager.SaveTextIntoFiles(writableFiles);


            Console.WriteLine();
            Console.WriteLine("LSP idea: use the right interface for the job, so any implementation can be swapped in safely.");
        }
    }

    public interface IReadableSqlFile
    {
        string LoadText();
    }

    public interface IWritableSqlFile
    {
        void SaveText();
    }

    public class SqlFile : IReadableSqlFile, IWritableSqlFile
    {
        public string FilePath { get; set; }
        public string FileText { get; set; }

        public SqlFile(string filePath, string fileText)
        {
            FilePath = filePath;
            FileText = fileText;
        }

        public string LoadText()
        {
            return $"Loaded from {FilePath}: {FileText}";
        }

        public void SaveText()
        {
            Console.WriteLine($"Saved {FilePath}");
        }
    }

    public class ReadOnlySqlFile : IReadableSqlFile
    {
        public string FilePath { get; set; }
        public string FileText { get; set; }

        public ReadOnlySqlFile(string filePath, string fileText)
        {
            FilePath = filePath;
            FileText = fileText;
        }

        public string LoadText()
        {
            return $"Loaded from read-only file {FilePath}: {FileText}";
        }
    }

    public class SqlFileManager
    {
        public string GetTextFromFiles(List<IReadableSqlFile> readableFiles)
        {
            var builder = new StringBuilder();

            foreach (var file in readableFiles)
            {
                builder.AppendLine(file.LoadText());
            }

            return builder.ToString();
        }

        public void SaveTextIntoFiles(List<IWritableSqlFile> writableFiles)
        {
            foreach (var file in writableFiles)
            {
                file.SaveText();
            }
        }
    }
}
