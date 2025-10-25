using log4net;
using System;

namespace Test_Taste_Console_Application.Utilities
{
    public static class Logger
    {
        public static readonly ILog Instance = LogManager.GetLogger(typeof(Program));

        public static void LogInfo(string message)
        {
            Instance.Info(message);
        }

        public static void LogWarning(string message)
        {
            Instance.Warn(message);
        }

        public static void LogError(string message, Exception ex = null) {
            if (ex != null)
            {
                Instance.Error(message, ex);
                return;
            }
            Instance.Error(message);
        }
    }
}
