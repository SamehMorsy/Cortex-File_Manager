using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Cortex.Concurrency
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public Guid? OperationId { get; set; }
        public OperationType? OperationType { get; set; }
        public string Message { get; set; } = string.Empty;

        public LogEntry Clone()
        {
            return new LogEntry
            {
                Timestamp = Timestamp,
                OperationId = OperationId,
                OperationType = OperationType,
                Message = Message
            };
        }
    }

    public class LogEntryEventArgs : EventArgs
    {
        public LogEntry Entry { get; }

        public LogEntryEventArgs(LogEntry entry)
        {
            Entry = entry ?? throw new ArgumentNullException(nameof(entry));
        }
    }


    public class LogManager
    {
        private readonly List<LogEntry> logs = new List<LogEntry>();
        private readonly object lockObject = new object();

        public event EventHandler<LogEntryEventArgs> LogAdded;

        public void AddLog(string message, OperationTask operation = null)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            LogEntry entry = new LogEntry
            {
                Timestamp = DateTime.Now,
                OperationId = operation?.Id,
                OperationType = operation?.Type,
                Message = message
            };

            lock (lockObject)
            {
                logs.Add(entry);
            }

            // Notification is deliberately outside the lock and has no WinForms dependency.
            RaiseLogAdded(entry.Clone());
        }

        // Both the collection and each LogEntry are independent copies.
        public List<LogEntry> GetAllLogs()
        {
            lock (lockObject)
            {
                List<LogEntry> snapshots = new List<LogEntry>();

                foreach (LogEntry entry in logs)
                {
                    snapshots.Add(entry.Clone());
                }

                return snapshots;
            }
        }

        public void ClearLogs()
        {
            lock (lockObject)
            {
                logs.Clear();
            }
        }

        private void RaiseLogAdded(LogEntry entry)
        {
            EventHandler<LogEntryEventArgs> handler = LogAdded;

            if (handler == null)
                return;

            LogEntryEventArgs args = new LogEntryEventArgs(entry);

            foreach (Delegate subscriber in handler.GetInvocationList())
            {
                try
                {
                    ((EventHandler<LogEntryEventArgs>)subscriber)(this, args);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Log subscriber failed: {ex.Message}");
                }
            }
        }
    }
}
