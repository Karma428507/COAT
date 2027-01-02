namespace COAT.Net.Pages;

using COAT.IO;
using COAT.Net;
using COAT.Net.NetFiles;
using COAT.Utils;

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary> The container class for all of the pages (long term server data). </summary>
public abstract class Page<T> where T : Page<T>
{
    /// <summary> The index number to determine what page it is. </summary>
    //public virtual int Index { get; set; }

    //public int Ok;

    protected Page(int index)
    {
        // Initial loading
        //Index = index;
        //LoadProperties();
    }

    /// <summary> Adds a property to the page and submits it to the main page. </summary>
    public void ChangeProperty(string key, object obj)
    {
        if (LobbyController.IsOwner)
        {

        }
        else
        {

        }
    }

    public string GetJSON() => JsonUtility.ToJson(this);

    public T SetPage(string json) => JsonUtility.FromJson<T>(json);
}
