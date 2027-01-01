namespace COAT.Net.Pages;

using COAT.Net.NetFiles;
using System;

/// <summary> Handles different "pages" or long term net data like world and player info. </summary>
[Obsolete("May remove inheritted NetFiles due to the SprayFile issue")]
public class PageFile : NetFile
{
    public PageFile(string path) : base(path)
    {
        Log.Error("Page file cannot from a physical storage media.");
    }

    public PageFile(byte[] data) : base(data)
    {
    }
}
