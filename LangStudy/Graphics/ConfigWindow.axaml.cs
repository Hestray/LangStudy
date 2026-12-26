using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using LangStudy.Core;
using System;
using System.ComponentModel;
using System.Threading;

namespace LangStudy {
	public partial class ConfigWindow : Window {
		private int _time = 1;
		
		public string Line { get; set; }
		public int Time {	get => _time;
			set
			{
				if (_time == value) return;
				_time = value;
				PropertyChanged?.Invoke(this, new(nameof(Time)));
			}
		}
		public ConfigWindow()
		{
			InitializeComponent();

			blockTypeChoice.ItemsSource = new string[]
			{
				"WORKLOAD IN TIME", "TIME INTERVAL", "WORKLOAD IN TASKS"
			};


			if (Design.IsDesignMode)
				return;

			////
			//Initializer init = new Initializer();	

			//Title	= init.configDir;
			////ContentTextBlock.Text = "Welcome to Avalonia!";

			//if (init.LineContent != null)
			//	Helper.VarDump(ContentTextBlock, init.LineContent); // FOR DEBUGGING PURPOSES
		}

		public event PropertyChangedEventHandler? PropertyChanged;
	}
}