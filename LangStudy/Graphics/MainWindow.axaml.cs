using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace LangStudy;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Start_OnClick(object? sender, RoutedEventArgs e)
    {
        string[] blacklistKeywords  = { "Riot", "League", "notepad", "explorer" };

		ProcessHandling pH          = new ProcessHandling(blacklistKeywords);
        pH.ListProcesses();
        //ProcessHandling pH = new ProcessHandling();
        //Thread.Sleep(5000);
        //foreach (var p in pH.BlacklistProcesses)
        //    Debug.WriteLine(p);

        //// TODO: launch function that kills all processes and presists until corruption == 0, time window elapsed, or tasks are done
        //while (true) // change condition
        //    pH.KillProcesses();

        //// TODO: add an update func to this class so that the processes are updated if mode == ALL is selected

        
    }

    private void Config_OnClick(object? sender, RoutedEventArgs e)
    {
        // TODO: change to be within the same window instead of a new window
        var window = new ConfigWindow();
    }
}