namespace COAT.Net.NetFiles;

using COAT.IO;
using COAT.Net.NetFiles;
using COAT.Utils;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;

/// <summary> The cache system handling file storage and requests. </summary>
public class NetCache
{
    /// <summary> The midpoint buffer between the packet buffer and NetFile. </summary>
    private Dictionary<NetQueue, Writer> Stream = new();
    /// <summary> Main cache that handles storing the NetFiles after processing. </summary>
    private Dictionary<NetQueue, NetFile> Cache = new();

    public Dictionary<NetQueue, NetFile>.KeyCollection Keys => Cache.Keys;

    /// <summary> Adds a NetFile to the cache. </summary>
    public void AddNetFile(byte type, byte[] data) => AddNetFile(type, data, Tools.AccId);
    public void AddNetFile(byte type, byte[] data, uint owner)
    {
        NetQueue queue = new NetQueue(owner, type);
        queue.Resolved = true;
        this[queue] = new NetFile(data);
    }

    /// <summary> Adds a spray to the cache. </summary>
    public void AddSpray(string path) => AddSpray(path, Tools.AccId);
    public void AddSpray(string path, uint owner)
    {
        NetQueue queue = new NetQueue(Tools.AccId, NetFile.NET_FILE_TYPE_SPRAY);
        queue.Resolved = true;
        this[queue] = new NetFile(path);
    }

    /// <summary> Allocates the stream data. </summary>
    public void AllocateStream(NetQueue queue, int length) =>
        Stream[queue] = new(Marshal.AllocHGlobal(length), length);

    /// <summary> De-allocates the stream data and converts it to a NetFile. </summary>
    public NetFile ResolveStream(NetQueue queue)
    {
        bool exists = TryGetStream(queue, out var stream);

        if (!exists)
            return null;

        queue.Resolved = true;
        this[queue] = new NetFile(GetStream(queue));
        Stream.Remove(queue);
        return this[queue];
    }

    /// <summary> Returns if there's a key from the streams dictionary. </summary>
    public bool TryGetStream(NetQueue queue, out Writer writer)
    {
        writer = null; // Set for now.

        foreach (KeyValuePair<NetQueue, Writer> pair in Stream)
        {
            if (pair.Key == queue)
            {
                writer = pair.Value;
                return true;
            }
        }

        return false;
    }

    public void Remove(NetQueue queue) =>
        Cache.Remove(queue);

    public void Clear()
    {
        Stream.Clear();
        Cache.Clear();
    }

    public bool TryGetValue(uint ID, byte type, out NetFile value) => TryGetValue(new NetQueue(ID, type), out value);
    public bool TryGetValue(NetQueue queue, out NetFile value)
    {
        if (!ContainsKey(queue))
        {
            value = null;
            return false;
        }

        value = this[queue];
        return true;
    }

    /// <summary> Checks if a key exist (should ignore the Resolved flag). </summary>
    public bool ContainsKey(uint ID, byte type) => ContainsKey(new NetQueue(ID, type));
    public bool ContainsKey(NetQueue key)
    {
        foreach (NetQueue queue in Cache.Keys)
            if (queue == key)
                return true;

        return false;
    }

    /// <summary> Privite get function for stream. </summary>
    private Writer GetStream(NetQueue key)
    {
        foreach (NetQueue queue in Stream.Keys)
            if (queue == key)
                return Stream[queue];

        throw new System.Exception("Key could not be found");
    }

    /// <summary> Privite get function. </summary>
    private NetFile Get(NetQueue key)
    {
        foreach (NetQueue queue in Cache.Keys)
            if (queue == key)
                return Cache[queue];

        throw new System.Exception("Key could not be found");
    }

    /// <summary> Privite set function. </summary>
    private void Set(NetQueue queue, NetFile file)
    {
        // Work on later
    }

    // Quick way to access the dictionary
    public NetFile this[NetQueue key]
    {
        get => Get(key);
        set => Cache[key] = value;
    }

    // More specific way to access it
    public NetFile this[uint ID, byte type]
    {
        get => this[new NetQueue(ID, type)];
        set => this[new NetQueue(ID, type)] = value;
    }
}
