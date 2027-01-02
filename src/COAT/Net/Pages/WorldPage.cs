namespace COAT.Net.Pages;

using COAT.Utils;
using System.Collections.Generic;
using UnityEngine;

/// <summary> Handles different "pages" or long term net data like world and player info. </summary>
public class WorldPage : Page<WorldPage>
{
    public int Test = 0;

    public string NameTest;

    //public List<string> DoorList;

    public WorldPage() : base(0)
    {
        if (LobbyController.IsOwner)
        {
            NameTest = Mapping.Scene;
        }
    }

}
