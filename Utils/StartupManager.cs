using System;
using System.Reflection;
using System.Windows.Forms;

namespace LegacySymbolKeyboard.Utils
{
    internal class StartupManager
    {
        private const string taskName = "LegacySymbolKeyboard Startup Task";
        private static readonly string exePath = Application.ExecutablePath;
        private static readonly string username = Environment.UserName;

        #region Task Scheduler 常數
        // TASK_TRIGGER_TYPE2
        private const int TASK_TRIGGER_LOGON = 9;

        // TASK_ACTION_TYPE
        private const int TASK_ACTION_EXEC = 0;

        // TASK_CREATION
        private const int TASK_CREATE_OR_UPDATE = 6;

        // TASK_LOGON_TYPE
        private const int TASK_LOGON_INTERACTIVE_TOKEN = 3;

        // TASK_RUNLEVEL
        private const int TASK_RUNLEVEL_LUA = 0;
        private const int TASK_RUNLEVEL_HIGHEST = 1;
        #endregion

        #region COM 反射方法
        private static object InvokeCom(object instance, string memberName, params object[] args)
        {
            return instance.GetType().InvokeMember(
                memberName,
                BindingFlags.InvokeMethod,
                null,
                instance,
                args);
        }

        private static object GetCom(object instance, string memberName)
        {
            return instance.GetType().InvokeMember(
                memberName,
                BindingFlags.GetProperty,
                null,
                instance,
                null);
        }

        private static void SetCom(object instance, string memberName, object value)
        {
            instance.GetType().InvokeMember(
                memberName,
                BindingFlags.SetProperty,
                null,
                instance,
                new[] { value });
        }
        #endregion

        private static object GetScheduler()
        {
            Type type = Type.GetTypeFromProgID("Schedule.Service");
            object scheduler = Activator.CreateInstance(type);
            InvokeCom(scheduler, "Connect");
            return scheduler;
        }

        private static object GetRootFolder(object scheduler)
        {
            return InvokeCom(scheduler, "GetFolder", "\\");
        }

        private static object GetTaskOrNull(object rootFolder)
        {
            try
            {
                return InvokeCom(rootFolder, "GetTask", taskName);
            }
            catch
            {
                return null;
            }
        }

        public static bool IsStartupEnabled()
        {
            object scheduler = GetScheduler();
            object rootFolder = GetRootFolder(scheduler);
            object task = GetTaskOrNull(rootFolder);
            if (task == null) return false;

            try
            {
                return (bool)GetCom(task, "Enabled");
            }
            catch
            {
                return false;
            }
        }

        public static bool IsAdminEnabled()
        {
            object scheduler = GetScheduler();
            object rootFolder = GetRootFolder(scheduler);
            object task = GetTaskOrNull(rootFolder);
            if (task == null) return false;

            try
            {
                object definition = GetCom(task, "Definition");
                object principal = GetCom(definition, "Principal");
                int runLevel = (int)GetCom(principal, "RunLevel");
                return runLevel == TASK_RUNLEVEL_HIGHEST;
            }
            catch
            {
                return false;
            }
        }

        public static bool EnableStartup(bool admin)
        {
            try
            {
                object scheduler = GetScheduler();
                object rootFolder = GetRootFolder(scheduler);

                // 一般
                object taskDef = InvokeCom(scheduler, "NewTask", 0);
                object principal = GetCom(taskDef, "Principal");
                SetCom(principal, "RunLevel", admin ? TASK_RUNLEVEL_HIGHEST : TASK_RUNLEVEL_LUA);

                // 觸發程序
                object triggers = GetCom(taskDef, "Triggers");
                object trigger = InvokeCom(triggers, "Create", TASK_TRIGGER_LOGON);
                SetCom(trigger, "UserId", username);

                // 動作
                object actions = GetCom(taskDef, "Actions");
                object action = InvokeCom(actions, "Create", TASK_ACTION_EXEC);
                SetCom(action, "Path", exePath);

                // 條件
                object settings = GetCom(taskDef, "Settings");
                object idleSettings = GetCom(settings, "IdleSettings");
                SetCom(idleSettings, "StopOnIdleEnd", false); // 閒置
                SetCom(settings, "DisallowStartIfOnBatteries", false); // 開啟/關閉
                SetCom(settings, "StopIfGoingOnBatteries", false); // 開啟/關閉

                // 建立工作
                InvokeCom(
                    rootFolder,
                    "RegisterTaskDefinition",
                    taskName,
                    taskDef,
                    TASK_CREATE_OR_UPDATE,
                    null,
                    null,
                    TASK_LOGON_INTERACTIVE_TOKEN,
                    null);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool DisableStartup()
        {
            object scheduler = GetScheduler();
            object rootFolder = GetRootFolder(scheduler);

            try
            {
                if (!IsStartupEnabled()) return false;
                InvokeCom(rootFolder, "DeleteTask", taskName, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
