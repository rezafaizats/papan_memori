using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

public class MultiDisplaySetup : MonoBehaviour
{
    // Mengimpor fungsi Windows API untuk mencari Window berdasarkan ID Proses
    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    const uint SWP_SHOWWINDOW = 0x0040;
    
    private IntPtr myWindowHandle = IntPtr.Zero;
    private uint myProcessId;

    void Start()
    {
        // Mencegah Unity membatasi FPS saat kehilangan fokus
        Application.runInBackground = true; 

        // Mengunci FPS di 60 agar beban GPU terbagi rata di 4 layar 4K
        QualitySettings.vSyncCount = 0;  // Matikan VSync bawaan dulu
        Application.targetFrameRate = 60; // Paksa kunci di 60 FPS (atau 30 FPS jika PC berat)

        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        myProcessId = (uint)Process.GetCurrentProcess().Id;

        // Beri jeda sedikit agar Windows OS selesai mendaftarkan Window aplikasi ke sistem
        Invoke("ApplyWindowPosition", 0.5f);
    }

    void ApplyWindowPosition()
    {
        // Cari handle window yang punya Process ID sama dengan game ini
        EnumWindows(new EnumWindowsProc(FindMyWindow), IntPtr.Zero);

        if (myWindowHandle != IntPtr.Zero)
        {
            string[] args = Environment.GetCommandLineArgs();
            int posX = 0, posY = 0, width = 2160, height = 3840;

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-posx" && i + 1 < args.Length) int.TryParse(args[i + 1], out posX);
                if (args[i] == "-posy" && i + 1 < args.Length) int.TryParse(args[i + 1], out posY);
                if (args[i] == "-w" && i + 1 < args.Length) int.TryParse(args[i + 1], out width);
                if (args[i] == "-h" && i + 1 < args.Length) int.TryParse(args[i + 1], out height);
            }

            // Paksa geser window yang tepat ke koordinat target
            SetWindowPos(myWindowHandle, IntPtr.Zero, posX, posY, width, height, SWP_SHOWWINDOW);
        }
    }

    private bool FindMyWindow(IntPtr hWnd, IntPtr lParam)
    {
        uint procId;
        GetWindowThreadProcessId(hWnd, out procId);
        if (procId == myProcessId)
        {
            myWindowHandle = hWnd;
            return false; // Berhenti mencari jika sudah ketemu
        }
        return true;
    }
}