using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using System.Threading;

namespace LangStudy {
	public partial class ConfigWindow : Window {
		public string Line { get; set; }
		public ConfigWindow()
		{
			InitializeComponent();

			//
			Initializer init = new Initializer();	

			Title	= init.configDir;
			ContentTextBlock.Text = "Welcome to Avalonia!";

			Show();
			Helper.VarDump(ContentTextBlock, init.LineContent); // FOR DEBUGGING PURPOSES
		}
	}
}