namespace COAT.Chat;

using COAT.Content;
using COAT.Net;
using COAT.Net.Files;
using COAT.Net.Pages;
using COAT.UI.Physical;
using COAT.Utils;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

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
            byte[] data = PageManager.World.GetFile();
            PageManager.World.SetPage(data);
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
            // WIP
        });
    }
}
