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
        // should spawn a blocker process
        Blocker blocker = new Blocker(); // TODO: FIX
    }

    private void Config_OnClick(object? sender, RoutedEventArgs e)
    {
        // TODO: change to be within the same window instead of a new window
        var window = new ConfigWindow();
		window.Show();
	}
}