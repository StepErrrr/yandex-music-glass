using System;
using System.Windows;
namespace Glass;

static class Program
{
    [STAThread]
    static void Main()
    {
        using var single = new System.Threading.Mutex(true, @"Local\YandexMusicGlass-beta", out bool first);
        if (!first) return;
        var app = new Application();
        app.Run(new Widget());
    }
}
