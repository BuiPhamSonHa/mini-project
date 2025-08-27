using GDevice.Page;
using GDevice.StompClient;
using System;
using System.Collections.Generic;
using WebSocketSharp;

namespace GDevice.Websocket
{
    public class TruckCameraWebsocketClient
    {
        public FiveSPage FiveSPage { get; set; }
        public TruckLiveStreamPage TruckLiveStreamPage { get; set; }
        public TruckPlaybackPage TruckPlaybackPage { get; set; }
        public Dictionary<string, string> Headers = new Dictionary<string, string> {
                    {
                        "accept-version",
                        "1.1,1.2"
                    },
                    {
                        "heart-beat",
                        "10000,10000"
                    },
                    {
                        "x-access-token",
                        ""
                    }
                };

        public TruckCameraWebsocketClient()
        {
            this.EndPoint = "wss://camera-dssm-live.ghtk.vn/streaming/websocket";
        }



        // Methods
        private void Client_OnClose(object sender, CloseEventArgs e)
        {
            Console.WriteLine("===Closed websocket===" + e.Code + e.Reason);
            if (TruckLiveStreamPage != null)
            {
                TruckLiveStreamPage.Client_OnClose(sender, e);
            }
            if (TruckPlaybackPage != null)
            {
                TruckPlaybackPage.Client_OnClose(sender, e);
            }
            this.Client.PingTimer.Stop();
        }

        private void Client_OnError(object sender, ErrorEventArgs e)
        {
            Console.WriteLine("===Error websocket===" + e.Message);
            this.Client.PingTimer.Stop();
        }

        private void Client_OnOpen(object sender, EventArgs e)
        {
            Console.WriteLine("===Open websocket===");
            if(TruckLiveStreamPage != null)
            {
                TruckLiveStreamPage.Client_OnOpen(sender, e);
            }
            if (TruckPlaybackPage != null)
            {
                TruckPlaybackPage.Client_OnOpen(sender, e);
            }
        }

        public void InitialWebSocketClient()
        {
            try
            {
                Headers["x-access-token"] = MainWindow.OAuth.access_token;
                this.Client = new StompWebsocketClient(this.EndPoint);
                this.Client.OnOpen += new EventHandler(this.Client_OnOpen);
                this.Client.OnClose += new EventHandler<CloseEventArgs>(this.Client_OnClose);
                this.Client.OnError += new EventHandler<ErrorEventArgs>(this.Client_OnError);
                this.Client.Connect(Headers);
            }
            catch (Exception exception1)
            {
                Console.WriteLine(exception1.Message);
            }
        }

        public void Disconnect()
        {
            this.Client.Disconnect();
        }

        // Properties
        public StompWebsocketClient Client { get; set; }

        public string EndPoint { get; set; }

    }
}
