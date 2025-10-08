using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Doorstop
{
    public class MiniWebServer : MonoBehaviour
    {
        public static MiniWebServer Instance { get; private set; }

        private HttpListener _listener;
        private Thread _thread;
        private string _rootPath;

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

        void StartServer()
        {
            // Root-Verzeichnis (z. B. im gleichen Ordner wie deine DLL oder ein Unterordner)
            _rootPath = "public"; // Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "public");
            if (!Directory.Exists(_rootPath))
            {
                //Debug.LogWarning($"[WebServer] Ordner '{_rootPath}' existiert nicht!");
                Directory.CreateDirectory(_rootPath);
                // TODO copy app files to the public dir
            }

            _listener = new HttpListener();
            _listener.Prefixes.Add("http://127.0.0.1:80/");
            _listener.Start();

            _thread = new Thread(ListenLoop) { IsBackground = true };
            _thread.Start();

            //Debug.Log($"[WebServer] läuft auf http://127.0.0.1:80/ und serviert Dateien aus {_rootPath}");
        }

        void ListenLoop()
        {
            try
            {
                while (_listener.IsListening)
                {
                    var ctx = _listener.GetContext();
                    HandleRequest(ctx);
                }
            }
            catch (HttpListenerException)
            {
            } // Listener gestoppt
            catch (Exception ex)
            {
                //Debug.LogError("[WebServer] Fehler in ListenLoop: " + ex);
            }
        }

        void HandleRequest(HttpListenerContext ctx)
        {
            try
            {
                string urlPath = ctx.Request.Url.AbsolutePath.TrimStart('/');
                if (string.IsNullOrEmpty(urlPath))
                    urlPath = "index.html";

                string filePath = Path.Combine(_rootPath, urlPath);

                if (File.Exists(filePath))
                {
                    byte[] data = File.ReadAllBytes(filePath);
                    string mime = GetMimeType(Path.GetExtension(filePath));
                    ctx.Response.ContentType = mime;
                    ctx.Response.ContentLength64 = data.Length;
                    ctx.Response.OutputStream.Write(data, 0, data.Length);
                }
                else
                {
                    byte[] data = Encoding.UTF8.GetBytes("<h3>404 Not Found</h3>");
                    ctx.Response.StatusCode = 404;
                    ctx.Response.ContentType = "text/html";
                    ctx.Response.OutputStream.Write(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[WebServer] Fehler bei Anfrage: " + ex);
            }
            finally
            {
                try
                {
                    ctx.Response.OutputStream.Close();
                }
                catch { }
            }
        }

        string GetMimeType(string ext)
        {
            switch (ext.ToLower())
            {
                case ".html":
                case ".htm": return "text/html; charset=utf-8";
                case ".js": return "application/javascript";
                case ".css": return "text/css";
                case ".json": return "application/json";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".svg": return "image/svg+xml";
                default: return "application/octet-stream";
            }
        }

        void OnApplicationQuit()
        {
            try
            {
                _listener?.Stop();
                _listener?.Close();
                _thread?.Join(500);
            }
            catch { }
        }
    }
}