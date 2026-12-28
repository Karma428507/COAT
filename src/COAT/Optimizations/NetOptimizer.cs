namespace COAT.Optimizations;

using COAT.Content;
using COAT.IO;
using COAT.Net;
using COAT.Net.Endpoints;
using COAT.Net.Files;
using COAT.Net.Sprays;
using COAT.UI.Menus.Sub;
using COAT.Utils;
using Steamworks.Ugc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary> Manages file downloads and uploads. </summary>
public class NetOptimizer
{
    /// <summary> Handles the memory management of networking. </summary>
    public static void Load()
    {
        // Frees memory of netfiles that are from removed players
        Events.EveryDozen += () =>
        {
            foreach (NetQueue queue in NetLoader.Streams.Keys)
            {
                bool dontDelete = false;

                // Skip if self or owner (change later)
                if (queue.ID == Tools.AccId || queue.ID == LobbyController.LastOwner)
                    continue;

                // Would use the method in networking but this is faster
                foreach (var con in Networking.Server.Manager?.Connected)
                {
                    if (queue.ID == con.Id)
                    {
                        dontDelete = true;
                        break;
                    }
                }

                // Frees the unused data
                if (dontDelete)
                    continue;
                
                if (NetLoader.Streams[queue] != null && NetLoader.Streams[queue].memory != null)
                    Marshal.FreeHGlobal(NetLoader.Streams[queue].memory);

                NetLoader.Streams.Remove(queue);
            }
        };

        // Frees all memory when out of server
        Events.OnLoaded += () =>
        {
            if (LobbyController.Online)
                return;

            foreach (NetQueue queue in NetLoader.Streams.Keys)
            {
                if (NetLoader.Streams[queue] != null && NetLoader.Streams[queue].memory != null)
                    Marshal.FreeHGlobal(NetLoader.Streams[queue].memory);

                NetLoader.Streams.Remove(queue);
            }
        };
    }
}
