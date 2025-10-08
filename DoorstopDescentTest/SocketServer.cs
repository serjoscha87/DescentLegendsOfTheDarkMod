using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Fleck;

namespace Doorstop
{
    public class SocketServer : MonoBehaviour
    {
        public static SocketServer Instance { get; private set; }

        private WebSocketServer _server;

        // thread-safe Collection um Clients zu tracken
        private readonly ConcurrentDictionary<IWebSocketConnection, bool> _clients = new ConcurrentDictionary<IWebSocketConnection, bool>();

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            StartServer();
        }

        private void StartServer()
        {
            try
            {
                _server = new WebSocketServer("ws://127.0.0.1:8080");
                _server.Start(socket =>
                {
                    socket.OnOpen = () =>
                    {
                        //Debug.Log($"[WS] Open: {socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort}");
                        _clients.TryAdd(socket, true);
                    };

                    socket.OnClose = () =>
                    {
                        //Debug.Log("[WS] Close");
                        _clients.TryRemove(socket, out _);
                    };

                    socket.OnMessage = message =>
                    {
                        //Debug.Log("[WS] Msg: " + message);
                        // Beispiel: Echo zurücksenden
                        try
                        {
                            socket.Send("Echo: " + message);
                        }
                        catch (Exception ex)
                        {
                            //Debug.LogWarning("[WS] Send failed: " + ex);
                        }
                        // Falls du Unity-APIs aufrufen willst: dispatche das auf den Main Thread!
                    };

                    socket.OnError = ex => Debug.LogWarning("[WS] Error: " + ex);
                });

                //Debug.Log("[WS] Server gestartet auf ws://127.0.0.1:8080");
            }
            catch (Exception e)
            {
                //Debug.LogError("[WS] Server konnte nicht gestartet werden: " + e);
            }
        }

        // Broadcast an alle verbundenen Clients
        public void SendToAll(string message)
        {
            // Snapshot der Keys, um Enumeration-Änderungen zu vermeiden
            var clients = _clients.Keys.ToList();
            foreach (var client in clients)
            {
                try
                {
                    client.Send(message);
                }
                catch (Exception ex)
                {
                    //Debug.LogWarning("[WS] SendToAll failed: " + ex);
                }
            }
        }

        // Optional: Sende an einen einzelnen Client (z.B. wenn du Referenz hast)
        public void SendToClient(IWebSocketConnection client, string message)
        {
            if (client == null) return;
            try
            {
                client.Send(message);
            }
            catch (Exception ex)
            {
                //Debug.LogWarning("[WS] SendToClient failed: " + ex);
            }
        }

        // Sauberes Schließen aller Verbindungen
        public void CloseAll()
        {
            var clients = _clients.Keys.ToList();
            foreach (var client in clients)
            {
                try
                {
                    client.Close();
                }
                catch (Exception ex)
                {
                    //Debug.LogWarning("[WS] Close failed: " + ex);
                }

                _clients.TryRemove(client, out _);
            }
        }

        void OnApplicationQuit()
        {
            CloseAll();
            _server?.Dispose();
            _server = null;
            Instance = null;
            Debug.Log("[WS] Server gestoppt");
        }
    }
}