using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.IO;

public class UDPReceiver : MonoBehaviour
{
    public int port = 5055;

    private UdpClient client;
    private Thread receiveThread;
    private bool running = true;

    private string latestMessage = null;
    private readonly object lockObject = new object();

    public List<MarkerData> markers = new List<MarkerData>();
    public Texture2D maskTexture;
    public Texture2D frameTexture;

    private string maskPath = "C:/Temp/MaskOutput/mask.png";
    private string framePath = "C:/Temp/MaskOutput/frame.png";

    // Start the UDP client and launch the background receive thread
    void Start()
    {
        client = new UdpClient(port);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    // Continuously receive UDP packets on a background thread and store the latest message
    void ReceiveData()
    {
        IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, port);

        while(running)
        {
            try
            {
                byte[] data = client.Receive(ref anyIP);
                string message = Encoding.UTF8.GetString(data);

                lock (lockObject)
                {
                    latestMessage = message;
                }
            }
            catch (SocketException)
            {
                if (!running)
                {
                    break;
                }
            }
            catch (Exception err)
            {
                Debug.LogError(err.ToString());
            }
        }
    }

    // On the main thread, retrieve and process the latest received message
    void Update()
    {
        string message = null;

        lock (lockObject)
        {
            if (latestMessage != null)
            {
                message = latestMessage;
                latestMessage = null;
            }
        }

        if (message != null)
        {
            ProcessMessage(message);
        }
    }

    // Parse the incoming JSON message and handle it based on its type
    void ProcessMessage(string message)
    {
        try
        {
            Wrapper wrapper = JsonUtility.FromJson<Wrapper>(message);

            if (wrapper.type == "markers" && wrapper.data != null)
            {
                markers = new List<MarkerData>(wrapper.data);
            }
            else if (wrapper.type == "mask_ready")
            {
                LoadTexturesFromDisk();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Failed to parse message: " + e.Message);
        }
    }

    // Load the mask and frame textures from disk after Python signals they are ready
    void LoadTexturesFromDisk()
    {
        if (File.Exists(maskPath))
        {
            byte[] bytes = File.ReadAllBytes(maskPath);
            maskTexture = new Texture2D(2, 2);
            maskTexture.LoadImage(bytes);
        }

        if (File.Exists(framePath))
        {
            byte[] bytes = File.ReadAllBytes(framePath);
            frameTexture = new Texture2D(2, 2);
            frameTexture.LoadImage(bytes);
        }
    }

    // Clear the stored mask and frame textures
    public void ClearMask()
    {
        maskTexture = null;
        frameTexture = null;
    }

    // Stop the receiver when the application quits or the object is destroyed
    void OnApplicationQuit()
    {
        StopReceiver();
    }

    void OnDestroy()
    {
        StopReceiver();
    }

    // Shut down the UDP client and background thread cleanly
    public void StopReceiver()
    {
        running = false;

        if (client != null)
        {
            client.Close();
            client = null;
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(100);
            receiveThread = null;
        }
    }
}

#region DATA MODELS

[Serializable]
public class MarkerData
{
    public int type_id;
    public int instance_id;
    public int x;
    public int y;
    public float angle;
}

[Serializable]
public class Wrapper
{
    public string type;
    public MarkerData[] data;
}

#endregion
