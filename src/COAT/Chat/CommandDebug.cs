namespace COAT.Chat;

using COAT.Content;
using COAT.IO;
using COAT.Net;
using COAT.Net.Pages;
using COAT.Net.NetFiles;
using COAT.UI.Physical;
using COAT.Utils;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary> The normal commands. </summary>
public class CommandDebug : CommandHandler
{
    public override void Load()
    {
        Register("list", "Lists each player", args =>
        {
            string text = "";
            Networking.EachPlayer(c => text = text + $"{c.Id}");
            Chat.Receive(text);
        });

        Register("dumpprov", "Looks at the entities list", args =>
        {
            for (int i = 0; i < (int)EntityType.Ball; i++)
            {
                Chat.Receive($"\t{Entities.Providers.ContainsKey((EntityType)i)}\n");
            }
        });

        Register("world", "Prints the world data", args =>
        {
            string JSON = PageManager.World.GetJSON();

            if (JSON != null)
                Chat.Receive(JSON);

            PageManager.World.SetPage(JSON);
        });

        Register("cache", "Prints the NetCaches", args =>
        {
            Chat.Receive($"Printing NetCaches {NetLoader.Streams.Keys.Count}");

            // Issue: Same queue has multiple entries
            foreach (NetQueue queue in NetLoader.Streams.Keys)
                Chat.Receive($"\tID: {queue.ID}, Type: {queue.Type}, Size: {NetLoader.Streams[queue].Data.Length}");
        });

        Register("download", "Download the caches", args =>
        {
            foreach (NetQueue queue in NetLoader.Streams.Keys)
            {
                string Path = FileManager.MergeDLLPath("downloads", $"ID{queue.ID}_{queue.Type}");
                FileManager.CreateBinaryFile(Path, NetLoader.Streams[queue].Data);
            }
        });
    }
}
