using System;
using System.IO;
using System.Diagnostics;

namespace ImageSearch.Utils
{
    /// <summary>
    /// Logger class for error handling and logging
    /// </summary>
    public static class Logger
    {
        private static readonly object _lock = new object();
        private static string _logFilePath;
        private static LogLevel _currentLogLevel = LogLevel.Info;
        
        /// <summary>
        /// Log levels
        /// </summary>
        public enum LogLevel
        {
            Debug = 0,
            Info = 1,
            Warning = 2,
            Error = 3,
            Critical = 4
        }
        
        /// <summary>
        /// Initialize logger
        /// </summary>
        public static void Initialize(string logFilePath = null, LogLevel minLevel = LogLevel.Info)
        {
            _logFilePath = logFilePath ?? GetDefaultLogFilePath();
            _currentLogLevel = minLevel;
            
            // Create log directory if it doesn't exist
            var logDirectory = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(logDirectory) && !Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            
            LogInfo("Logger initialized", "Logger");
        }
        
        /// <summary>
        /// Get default log file path
        /// </summary>
        private static string GetDefaultLogFilePath()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var appPath = Path.Combine(appDataPath, "ImageSearch");
            var logPath = Path.Combine(appPath, "logs");
            
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            
            return Path.Combine(logPath, $"ImageSearch_{DateTime.Now:yyyyMMdd}.log");
        }
        
        /// <summary>
        /// Log debug message
        /// </summary>
        public static void LogDebug(string message, string source = null)
        {
            Log(message, LogLevel.Debug, source);
        }
        
        /// <summary>
        /// Log info message
        /// </summary>
        public static void LogInfo(string message, string source = null)
        {
            Log(message, LogLevel.Info, source);
        }
        
        /// <summary>
        /// Log warning message
        /// </summary>
        public static void LogWarning(string message, string source = null)
        {
            Log(message, LogLevel.Warning, source);
        }
        
        /// <summary>
        /// Log error message
        /// </summary>
        public static void LogError(string message, string source = null)
        {
            Log(message, LogLevel.Error, source);
        }
        
        /// <summary>
        /// Log error with exception
        /// </summary>
        public static void LogError(Exception ex, string source = null)
        {
            LogError($"{ex.Message}\n{ex.StackTrace}", source);
        }
        
        /// <summary>
        /// Log critical error
        /// </summary>
        public static void LogCritical(string message, string source = null)
        {
            Log(message, LogLevel.Critical, source);
        }
        
        /// <summary>
        /// Log message with specified level
        /// </summary>
        private static void Log(string message, LogLevel level, string source = null)
        {
            if (level < _currentLogLevel)
                return;
            
            lock (_lock)
            {
                try
                {
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    var levelString = level.ToString().ToUpper();
                    var sourceString = !string.IsNullOrEmpty(source) ? $" [{source}]" : string.Empty;
                    var logMessage = $"[{timestamp}] [{levelString}]{sourceString}: {message}";
                    
                    // Write to file
                    File.AppendAllText(_logFilePath, logMessage + Environment.NewLine);
                    
                    // Also write to debug output
                    Debug.WriteLine(logMessage);
                    
                    // If it's an error or critical, also write to event log
                    if (level >= LogLevel.Error)
                    {
                        WriteToEventLog(logMessage, level);
                    }
                }
                catch (Exception ex)
                {
                    // Fallback to debug output if logging fails
                    Debug.WriteLine($"Failed to log message: {ex.Message}");
                    Debug.WriteLine($"Original message: {message}");
                }
            }
        }
        
        /// <summary>
        /// Write to Windows Event Log
        /// </summary>
        private static void WriteToEventLog(string message, LogLevel level)
        {
            try
            {
                if (!EventLog.SourceExists("ImageSearch"))
                {
                    EventLog.CreateEventSource("ImageSearch", "Application");
                }
                
                var eventLogEntryType = level switch
                {
                    LogLevel.Error => EventLogEntryType.Error,
                    LogLevel.Critical => EventLogEntryType.FailureAudit,
                    _ => EventLogEntryType.Warning
                };
                
                EventLog.WriteEntry("ImageSearch", message, eventLogEntryType);
            }
            catch
            {
                // Ignore event log errors
            }
        }
        
        /// <summary>
        /// Get log file contents
        /// </summary>
        public static string GetLogContents()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    return File.ReadAllText(_logFilePath);
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Logger");
            }
            
            return "No log file found";
        }
        
        /// <summary>
        /// Clear log file
        /// </summary>
        public static void ClearLog()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    File.WriteAllText(_logFilePath, string.Empty);
                    LogInfo("Log file cleared", "Logger");
                }
            }
            catch (Exception ex)
            {
                LogError(ex, "Logger");
            }
        }
        
        /// <summary>
        /// Set log level
        /// </summary>
        public static void SetLogLevel(LogLevel level)
        {
            _currentLogLevel = level;
            LogInfo($"Log level changed to {level}", "Logger");
        }
        
        /// <summary>
        /// Get current log level
        /// </summary>
        public static LogLevel GetLogLevel()
        {
            return _currentLogLevel;
        }
        
        /// <summary>
        /// Get log file path
        /// </summary>
        public static string GetLogFilePath()
        {
            return _logFilePath;
        }
    }
    
    /// <summary>
    /// Exception handling utilities
    /// </summary>
    public static class ExceptionHandler
    {
        /// <summary>
        /// Handle exception with logging and user notification
        /// </summary>
        public static void HandleException(Exception ex, string userMessage, string source = null)
        {
            // Log the exception
            Logger.LogError(ex, source);
            
            // Show user-friendly message
            MessageBox.Show(
                userMessage,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        
        /// <summary>
        /// Handle exception with custom dialog
        /// </summary>
        public static void HandleExceptionWithDialog(Exception ex, string title, string source = null)
        {
            // Log the exception
            Logger.LogError(ex, source);
            
            // Show detailed error dialog
            using (var dialog = new ErrorDialog(ex, title))
            {
                dialog.ShowDialog();
            }
        }
        
        /// <summary>
        /// Handle file access exception
        /// </summary>
        public static void HandleFileAccessException(Exception ex, string filePath, string source = null)
        {
            var userMessage = $"Unable to access file: {Path.GetFileName(filePath)}\n\n" +
                            $"Error: {ex.Message}\n\n" +
                            "The file may be in use, protected, or corrupted.";
            
            HandleException(ex, userMessage, source);
        }
        
        /// <summary>
        /// Handle metadata extraction exception
        /// </summary>
        public static void HandleMetadataException(Exception ex, string filePath, string source = null)
        {
            var userMessage = $"Unable to extract metadata from: {Path.GetFileName(filePath)}\n\n" +
                            $"Error: {ex.Message}\n\n" +
                            "The file may be corrupted or not supported.";
            
            HandleException(ex, userMessage, source);
        }
        
        /// <summary>
        /// Handle processing exception
        /// </summary>
        public static void HandleProcessingException(Exception ex, int processedCount, int totalCount, string source = null)
        {
            var userMessage = $"Error during processing.\n\n" +
                            $"Processed: {processedCount}/{totalCount}\n" +
                            $"Error: {ex.Message}\n\n" +
                            "Some files may not have been processed successfully.";
            
            HandleException(ex, userMessage, source);
        }
    }
    
    /// <summary>
    /// Error dialog for detailed error display
    /// </summary>
    public class ErrorDialog : Form
    {
        private readonly Exception _exception;
        private readonly TextBox _detailsTextBox;
        
        public ErrorDialog(Exception ex, string title)
        {
            _exception = ex ?? throw new ArgumentNullException(nameof(ex));
            
            this.Text = title;
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ShowIcon = true;
            this.Icon = SystemIcons.Error;
            
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            
            // Message label
            var messageLabel = new Label
            {
                Text = ex.Message,
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true,
                MaximumSize = new Size(550, 0)
            };
            
            // Details panel
            var detailsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            
            var detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1
            };
            
            _detailsTextBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9),
                Text = GetExceptionDetails(ex)
            };
            
            detailsLayout.Controls.Add(_detailsTextBox, 0, 0);
            detailsPanel.Controls.Add(detailsLayout);
            
            // Button panel
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 0, 0)
            };
            
            var copyButton = new Button
            {
                Text = "Copy",
                Width = 80
            };
            
            var closeButton = new Button
            {
                Text = "Close",
                Width = 80,
                DialogResult = DialogResult.OK
            };
            
            this.AcceptButton = closeButton;
            this.CancelButton = closeButton;
            
            copyButton.Click += CopyButton_Click;
            
            buttonPanel.Controls.Add(copyButton);
            buttonPanel.Controls.Add(closeButton);
            
            // Add to layout
            layout.Controls.Add(messageLabel, 0, 0);
            layout.Controls.Add(detailsPanel, 0, 1);
            layout.SetRowSpan(buttonPanel, 2);
            layout.Controls.Add(buttonPanel, 1, 0);
            
            this.Controls.Add(layout);
        }
        
        private string GetExceptionDetails(Exception ex)
        {
            var details = new System.Text.StringBuilder();
            
            details.AppendLine($"Type: {ex.GetType().FullName}");
            details.AppendLine();
            details.AppendLine($"Message: {ex.Message}");
            details.AppendLine();
            details.AppendLine($"Stack Trace:");
            details.AppendLine(ex.StackTrace);
            
            // Include inner exceptions
            var currentEx = ex.InnerException;
            while (currentEx != null)
            {
                details.AppendLine();
                details.AppendLine($"--- Inner Exception ---");
                details.AppendLine($"Type: {currentEx.GetType().FullName}");
                details.AppendLine($"Message: {currentEx.Message}");
                details.AppendLine($"Stack Trace:");
                details.AppendLine(currentEx.StackTrace);
                currentEx = currentEx.InnerException;
            }
            
            return details.ToString();
        }
        
        private void CopyButton_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(_detailsTextBox.Text);
                MessageBox.Show("Error details copied to clipboard", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to copy to clipboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
    /// <summary>
    /// Result wrapper for operations that can fail
    /// </summary>
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T Value { get; }
        public Exception Error { get; }
        public string ErrorMessage { get; }
        
        private Result(bool isSuccess, T value, Exception error, string errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
            ErrorMessage = errorMessage;
        }
        
        public static Result<T> Success(T value)
        {
            return new Result<T>(true, value, null, null);
        }
        
        public static Result<T> Failure(Exception error, string errorMessage = null)
        {
            return new Result<T>(false, default, error, errorMessage ?? error?.Message);
        }
        
        public static Result<T> Failure(string errorMessage)
        {
            return new Result<T>(false, default, null, errorMessage);
        }
        
        public Result<TOut> OnSuccess<TOut>(Func<T, TOut> func)
        {
            if (IsSuccess)
            {
                try
                {
                    return Result<TOut>.Success(func(Value));
                }
                catch (Exception ex)
                {
                    return Result<TOut>.Failure(ex);
                }
            }
            return Result<TOut>.Failure(Error, ErrorMessage);
        }
        
        public Result<T> OnFailure(ActionException> action)
        {
            if (!IsSuccess)
            {
                action(Error);
            }
            return this;
        }
        
        public T GetValueOrDefault(T defaultValue = default)
        {
            return IsSuccess ? Value : defaultValue;
        }
    }
}