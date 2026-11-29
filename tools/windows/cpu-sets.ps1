$ErrorActionPreference = 'Stop'
Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

public static class CpuSets
{
    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetSystemCpuSetInformation(IntPtr information, uint length, out uint returned, IntPtr process, uint flags);

    public static string[] Read()
    {
        uint length;
        GetSystemCpuSetInformation(IntPtr.Zero, 0, out length, IntPtr.Zero, 0);
        if (length == 0) throw new Win32Exception();
        IntPtr buffer = Marshal.AllocHGlobal((int)length);
        try
        {
            if (!GetSystemCpuSetInformation(buffer, length, out length, IntPtr.Zero, 0)) throw new Win32Exception();
            List<string> lines = new List<string>();
            int offset = 0;
            while (offset + 19 <= length)
            {
                int size = Marshal.ReadInt32(buffer, offset);
                if (size <= 0) break;
                if (Marshal.ReadInt32(buffer, offset + 4) == 0 && Marshal.ReadInt16(buffer, offset + 12) == 0)
                    lines.Add(Marshal.ReadByte(buffer, offset + 14) + " " + Marshal.ReadByte(buffer, offset + 18));
                offset += size;
            }
            return lines.ToArray();
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }
}
'@
[CpuSets]::Read()
