using Unity.Netcode; //gives access to NGO's networking classes.
using UnityEngine;

// Network Test
public class NetworkTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("NetworkTest Started!");

        //assigns the function to trigger when an event happens. In this case, if a client connects to a server, OnClientConnected would run.
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected; 
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }
    public void StartHost() //Starts a Host. Which is both a server and a client in the same game instance.
    {
        NetworkManager.Singleton.StartHost(); //Singleton accesses the active NetworkManager in the scene.
    }

    public void StartClient() //attempts to connect to a Host/server.
    {
        NetworkManager.Singleton.StartClient();
    }
    private void OnClientConnected(ulong clientID) 
    {
        Debug.Log("Client connected! Client ID: " + clientID);
    }

    private void OnClientDisconnected(ulong clientID)
    {
        Debug.Log("Client disconnected! Client ID: " + clientID);
    }
}
