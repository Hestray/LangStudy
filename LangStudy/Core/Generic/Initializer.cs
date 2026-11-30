using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using static Constants;

namespace LangStudy {
	internal class Initializer {
		StreamReader configFile;
		internal string		 outputDir { get; private set; }
		internal string		 configDir { get; private set; } // TEMPORARY
		internal string[] LineContent { get; private set;  }


		public Initializer() { ReadConfig(); }

		private void ReadConfig()
		{
			// open config.ini
			try
			{
				outputDir = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
				configDir = Path.Combine(outputDir, Constants.ConfigPath);
				configFile		= new StreamReader(configDir);
			} catch (Exception e)
			{
				// TODO: handle
			}

			var content = configFile.ReadToEnd();
			if (content == null)
				return;

			List<string> listLineContent = new List<string>();
			foreach (var line in content.Split("\r\n"))
			{
				listLineContent.Add(line);
			}

			LineContent = listLineContent.ToArray();
		}
	}

	private void Reset()
	{
		// TODO: put everything to default values
	}
}
