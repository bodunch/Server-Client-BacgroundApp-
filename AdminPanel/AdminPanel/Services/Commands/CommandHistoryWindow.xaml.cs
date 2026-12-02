using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AdminPanel.Services.Commands
{
    public partial class CommandHistoryWindow : Window
    {
        private readonly HistoryCommandsFile _historyFile;

        public CommandHistoryWindow(HistoryCommandsFile historyFile)
        {
            InitializeComponent();
            _historyFile = historyFile ?? throw new ArgumentNullException(nameof(historyFile));
            LoadHistory();
        }

        private void LoadHistory()
        {
            string content = _historyFile.ReadAllHistory();
            HistoryTextBox.Text = string.IsNullOrEmpty(content) ? "No commands have been entered yet" : content;

            HistoryTextBox.CaretIndex = HistoryTextBox.Text.Length;
            HistoryTextBox.ScrollToEnd();
        }
    }
}
