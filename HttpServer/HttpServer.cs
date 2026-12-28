// Copyright (C) 2016 by David Jeske, Barend Erasmus and donated to the public domain

using log4net;
using HttpServer;
using HttpServer.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace HttpServer
{

    public class HttpServer
    {
        #region Fields

        private int Port;
        private TcpListener Listener;
        private HttpProcessor Processor;
        private volatile bool IsActive = true;

        #endregion

        private static readonly ILog log = LogManager.GetLogger(typeof(HttpServer));

        #region Public Methods
        public HttpServer(int port, List<Route> routes, Func<HttpRequest,bool> allow = null)
        {
            this.Port = port;
            this.Processor = new HttpProcessor { Allow = allow };

            foreach (var route in routes)
            {
                this.Processor.AddRoute(route);
            }
        }

        public void Listen()
        {
            var listener = new TcpListener(IPAddress.Loopback, Port);
            var slots = new SemaphoreSlim(16);
            Listener = listener;
            try
            {
                if (!IsActive) return;
                listener.Start();
                while (IsActive)
                {
                    var socket = listener.AcceptTcpClient();
                    if (!slots.Wait(0)) { socket.Close(); continue; }
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        try
                        {
                            using (socket)
                            {
                                socket.ReceiveTimeout = socket.SendTimeout = 5000;
                                Processor.HandleClient(socket);
                            }
                        }
                        catch (Exception ex) { log.Warn(ex.GetType().Name); }
                        finally { slots.Release(); }
                    });
                }
            }
            catch (SocketException ex) { if (IsActive) log.Error(ex); }
            catch (ObjectDisposedException) when (!IsActive) { }
            finally { listener.Stop(); }
        }
        public void Stop()
        {
            IsActive = false;
            Listener?.Stop();
        }
        #endregion

    }
}



