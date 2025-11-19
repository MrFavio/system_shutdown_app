using System;
using System.Diagnostics;

namespace system_shutdown_app
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnExecuteClicked(object sender, EventArgs e)
        {
            string command = TimeInput.Text?.Trim();

            if (string.IsNullOrEmpty(command))
            {
                await DisplayAlert("Error", "Enter the appropriate length of time!", "OK");
                return;
            }

            if (int.TryParse(command, out int time))
            {
                if (time < 0)
                {
                    await DisplayAlert("Error", "Time cannot be negative!", "OK");
                    return;
                }

                if (HoursRadio.IsChecked)
                {
                    time = time * 3600;
                }
                else
                {
                    time = time * 60;
                }

                if (time == 0)
                {
                    time = 1;
                }

                try
                {
                    var process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = "cmd.exe",
                            Arguments = $"/c shutdown -s -t {time}",
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        }
                    };

                    process.Start();

                    string error = await process.StandardError.ReadToEndAsync();

                    process.WaitForExit();

                    if (!string.IsNullOrWhiteSpace(error))
                    {
                        if (error.Contains("(1190)"))
                        {
                            OutputEditor.Text = $"A shutdown is already in progress.";
                        }
                        else
                        {
                            OutputEditor.Text = $"CMD Error:\n{error}";
                        }
                    }
                    else
                    {
                        string unit = HoursRadio.IsChecked ? "hour(s)" : "minute(s)";
                        int displayTime = HoursRadio.IsChecked ? time / 3600 : time / 60;
                        OutputEditor.Text = $"System will shutdown in {displayTime} {unit}.";
                    }
                }
                catch (Exception ex)
                {
                    OutputEditor.Text = $"Error: {ex.Message}";
                }
            }
            else
            {
                await DisplayAlert("Error", "Invalid value!", "OK");
                return;
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c shutdown -a",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();

                string error = await process.StandardError.ReadToEndAsync();

                process.WaitForExit();

                if (!string.IsNullOrWhiteSpace(error))
                {
                    if (error.Contains("(1116)"))
                    {
                        OutputEditor.Text = $"No shutdown was in progress.";
                    }
                    else
                    {
                        OutputEditor.Text = $"CMD Error:\n{error}";
                    }
                } 
                else
                {
                    OutputEditor.Text = $"System shutdown canceled.";
                }
            }
            catch (Exception ex)
            {
                OutputEditor.Text = $"Error: {ex.Message}";
            }
        }
    }
}
