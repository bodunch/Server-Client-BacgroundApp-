using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using AdminPanel.Services.Commands;

namespace AdminPanel.ViewModel.SendCommand
{
    public class SendCommandToServer
    {
        private HistoryCommandsFile hcf = new HistoryCommandsFile();

        public async Task SendCommandPowerOff(string machineName, HttpClient httpClient)
        {
            hcf.WriteCommandToFile(machineName, "pcoff");
            await SendRequestAsync(machineName, "pcoff", httpClient);
        }

        public async Task SendCommandReboot(string machineName, HttpClient httpClient)
        {
            hcf.WriteCommandToFile(machineName, "pcreboot");
            await SendRequestAsync(machineName, "pcreboot", httpClient);
        }

        public async Task SendCommandNetworOff(string machineName, HttpClient httpClient)
        {
            hcf.WriteCommandToFile(machineName, "network");
            await SendRequestAsync(machineName, "network", httpClient);
        }

        public async Task SendAdminCustomCommand(string machineName, HttpClient httpClient, string command)
        {
            if (string.IsNullOrEmpty(command)) return;
            hcf.WriteCommandToFile(machineName, command);
            await SendRequestAsync(machineName, command, httpClient);
        }

        private async Task SendRequestAsync(string machineName, string commandText, HttpClient httpClient)
        {
            if (string.IsNullOrEmpty(machineName))
            {
                machineName = Environment.MachineName;
            }

            try
            {
                var payload = new { CommandText = commandText };
                HttpResponseMessage response = await httpClient.PostAsJsonAsync($"http://localhost:5000/api/commands/send?machineName={machineName}", payload);

                if (!response.IsSuccessStatusCode)
                {
                    string errorDetails = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Server return bad status code. Status: {response.StatusCode}):\n{errorDetails}", "Server error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error with connection with server: {ex.Message}", "Network error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
