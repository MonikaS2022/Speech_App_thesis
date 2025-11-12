using UnityEngine;
using System;
using System.Threading.Tasks;
using System.IO;

public class CrashTrap : MonoBehaviour
{
    void Awake()
    {
        // tell us where the file will be written
        Debug.Log("[CrashTrap] persistentDataPath = " + Application.persistentDataPath);

        Application.logMessageReceived += (msg, stack, type) =>
        {
            if (type == LogType.Exception || type == LogType.Error)
                SafeAppend($"[LOG] {type}: {msg}\n{stack}\n");
        };

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            SafeAppend($"[Unhandled] {e.ExceptionObject}\n");

        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            SafeAppend($"[Task] {e.Exception}\n{e.Exception?.StackTrace}\n");
            e.SetObserved();
        };

        DontDestroyOnLoad(gameObject);
    }

    static void SafeAppend(string text)
    {
        try
        {
            var path = Path.Combine(Application.persistentDataPath, "exceptions.txt");
            File.AppendAllText(path, $"[{DateTime.Now:O}] {text}\n");
        }
        catch { }
    }
}
