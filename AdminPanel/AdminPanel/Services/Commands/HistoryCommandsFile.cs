using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace AdminPanel.Services.Commands
{
    public class HistoryCommandsFile
    {
        public static readonly string _commandsFile = "commandhistoryfile.txt";

        public HistoryCommandsFile()
        {
            EnsureFilesExist();
        }

        private void EnsureFilesExist()
        {
            if (!File.Exists(_commandsFile)) File.Create(_commandsFile).Close();
        }

        public void WriteCommandToFile(string machineName, string command)
        {
            using var writer = new StreamWriter(_commandsFile, append: true, encoding: Encoding.UTF8);
            DateTime time = DateTime.Now;

            writer.WriteLine($"[{time.ToString("dd.MM.yyyy HH.mm.ss")}] | Machine: {machineName} | Command: {command}");
        }

        public string ReadAllHistory()
        {
            if (!File.Exists(_commandsFile))
                return string.Empty;

            return File.ReadAllText(_commandsFile, Encoding.UTF8);
        }
    }
}
