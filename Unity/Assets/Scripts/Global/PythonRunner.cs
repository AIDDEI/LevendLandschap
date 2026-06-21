using UnityEngine;
using System.Diagnostics;

public class PythonRunner : MonoBehaviour
{
    private Process maskProcess;
    private Process markerProcess;

    // Start mask detection by launching mask_detection.py
    public void StartMaskDetection()
    {
        StopMaskDetection();
        maskProcess = RunPythonScript("mask_detection.py");
    }

    // Stop the mask detection process if it is running
    public void StopMaskDetection()
    {
        StopProcess(maskProcess);
        maskProcess = null;
    }

    // Start marker detection by launching marker_detection.py
    public void StartMarkerDetection()
    {
        StopMarkerDetection();
        markerProcess = RunPythonScript("marker_detection.py");
    }

    // Stop the marker detection process if it is running
    public void StopMarkerDetection()
    {
        StopProcess(markerProcess);
        markerProcess = null;
    }

    // Launch a Python script as a background process, passing the camera index as an argument
    private Process RunPythonScript(string scriptName)
    {
        int cameraIndex = PlayerPrefs.GetInt("CameraIndex", 0);

        ProcessStartInfo start = new ProcessStartInfo();

        start.FileName = "python";
        start.Arguments = $"\"{Application.dataPath}/../../Python/{scriptName}\" {cameraIndex}";
        start.UseShellExecute = false;
        start.CreateNoWindow = true;

        try
        {
            Process process = Process.Start(start);
            return process;
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError(e.Message);
            return null;
        }
    }

    // Kill a running process, ignoring errors if it has already exited
    private void StopProcess(Process process)
    {
        if (process == null)
        {
            return;
        }

        try
        {
            if (!process.HasExited)
            {
                process.Kill();
            }
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogWarning($"Failed to stop process: {e.Message}");
        }
    }

    // Ensure all Python processes are stopped when the application quits or the object is destroyed
    void OnApplicationQuit()
    {
        StopMaskDetection();
        StopMarkerDetection();
    }

    void OnDestroy()
    {
        StopMaskDetection();
        StopMarkerDetection();
    }
}
