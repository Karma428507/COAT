namespace COAT.Net.Files;

using COAT.Content;
using COAT.IO;
using COAT.Net;
using COAT.Net.Sprays;
using COAT.UI.Menus.Sub;

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary> Manages file downloads and uploads. </summary>
public class NetLoader
{
    /// <summary> Size of the packet that contains an net file chunk. </summary>
    public const int CHUNK_SIZE = 512;
    /// <summary> List of all streams for net file loading + cache system. </summary>
    public static NetCache Streams = new();

    /// <summary> Mainly defines the download events. </summary>
    public static void Load()
    {
        Events.OnDownload += (type, owner, data) =>
        {
            switch (type)
            {
                case NetFile.NET_FILE_TYPE_NULL:
                    HandleNull(owner, data);
                    break;
                case NetFile.NET_FILE_TYPE_SPRAY:
                    SprayManager.HandleSpray(owner, data);
                    break;
            }

            Log.Debug($"Downloaded net file type of: {type}");
        };
    }

    /// <summary> Uploads a net file to the clients or server. </summary>
    public static void Upload(uint owner, byte type, byte[] data, Action<IntPtr, int> result = null)
    {
        // initialize a new stream
        Networking.Send(PacketType.NetFileChunk, w =>
        {
            w.Id(owner);
            w.Byte(type);
            w.Bool(false);
            w.Int(data.Length);
        }, result, 10);

        // send data over the stream
        for (int i = 0; i < data.Length; i += CHUNK_SIZE) Networking.Send(PacketType.NetFileChunk, w =>
        {
            w.Id(owner);
            w.Byte(type);
            w.Bool(true);
            w.Bytes(data, i, Mathf.Min(CHUNK_SIZE, data.Length - i));
        }, result, CHUNK_SIZE + 6);
    }

    /// <summary> Loads a spray from the client or server. </summary>
    public static void Download(Reader r)
    {
        var id = r.Id();
        byte type = r.Byte();
        NetQueue queue = new NetQueue(id, type);

        if (type == NetFile.NET_FILE_TYPE_SPRAY && !SpraySettings.Enabled) return;

        if (!r.Bool()) // Initial packet
        {
            if (Streams.TryGetStream(queue, out var stream))
            {
                Log.Warning("Overriding the old stream");
                Marshal.FreeHGlobal(stream.memory);
            }

            Log.Info("Downloading net file#" + id);

            int length = r.Int();
            Streams.AllocateStream(queue, length);
        }
        else // Data packet
        {
            if (!Streams.TryGetStream(queue, out var stream))
            {
                Log.Error("Stream's initial packet was lost!");
                return;
            }

            stream.Bytes(r.Bytes(r.length - 7));

            // Executes when the file is all loaded
            if (stream.Position >= stream.length)
            {
                NetFile netFile = Streams.ResolveStream(queue);
                Events.OnDownload.Fire(type, id, netFile.Data);
            }

            Log.Debug($"Downloaded {100f * stream.Position / stream.length:0.00}%");
        }
    }

    /// <summary> Only prints debug information of a complete net file after </summary>
    private static void HandleNull(uint owner, byte[] data)
    {
        Log.Debug("Null net file download completed.");
        Log.Debug($"\t- Owner: {owner}, Data length: {(data != null ? data.Length : "N/A")}");
    }
}
