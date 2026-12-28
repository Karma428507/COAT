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
        // Frees all memory when out of server
        Events.OnLoaded += () =>
        {
            if (LobbyController.Online)
                return;

            NetLoader.Streams.Clear();
        };

        Events.OnLobbyEntered += () =>
        {
            NetLoader.Streams.Clear();
        };
    }
}
