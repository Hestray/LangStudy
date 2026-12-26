using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;

namespace Blocker.Core {
	public enum StopCondition {
		TASK = 0,           // checks if TASK is done; if not, corruption continues unless task is being actively done
							// Task's process must not be included in the blacklist (throw an error if it is)
		INTERVAL,           // checks for time interval (depends on the system's time and synchronization with internet time, to prevent tempering)
		ANKI_DECK,          // sub-category of TASK (of which the number of decks can be set) ; DEFAULT for the app
		CORRUPTION_STATE    // check for corruption state == 0, which can be brought down by studying (thus effectively making it a study countdown)
							// requires a custom CORRUPTION_SPEED that depends on the amount of time you want to spend studying
							// you start with full corruption in this mode
	}

	public enum BlacklistMode
	{
		ALL	= 0,		// WARNING: only takes the currently open processes and doesn't update yet
		CUSTOM,			// has to be set by user
		MINIMAL,		// TODO: decide on a set (e.g. check games folder, steam-based games, browser, etc.)
		NONE			// useful for stop_condition == corruption_state

	}


	// TODO: MAKE THIS CLASS A SINGLETON
	internal class ProcessHandler {
		private BlacklistMode Mode;
		public ImmutableArray<string> BlacklistProcesses { get; }

		/// <summary>
		/// Blacklist the entire set of processes the computer has.
		/// TODO: modify so that the constructor doesn't handle cases, and only initializes
		/// TODO: modify so that the CUSTOM mode requires blacklist, but none other
		/// </summary>
		public ProcessHandler(BlacklistMode mode, string?[] blacklist)
		{
			Mode = mode;

			switch (Mode)
			{
				case BlacklistMode.ALL:
				{
					// TODO: add a "whitelist" (of system processes, such as svchost or explorer)
					var procList	= Process.GetProcesses();
					if (procList != null && procList.Length != 0)
					{
						HashSet<string> processes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

						foreach (var proc in procList)
						{
							try
							{
								var session = Process.GetCurrentProcess().SessionId;
								var winPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + Path.DirectorySeparatorChar;

								if (proc.Id == Environment.ProcessId)
									continue; // do not add this session to the hash set

								// TODO: fix this by requesting kernel32 to give proc handle
								// throws on elevated processes
								if (proc.MainModule == null || proc.SessionId == 0 || proc.MainModule.FileName.StartsWith(winPath))
									continue;

								if (proc.SessionId >= session && proc.MainWindowHandle > 0)
									processes.Add(proc.ProcessName);
							} catch (Exception)
							{
								// an attempt to disregard elevated processes; not working, Win32Exception activates before try-catch
							} finally
							{
								proc.Dispose();
							}
						}

						BlacklistProcesses = processes.ToImmutableArray<string>();
					}

					break;
				}

				case BlacklistMode.CUSTOM:
				{
					// just call the ProcessHandling(blacklist), man...
					if (blacklist != null && blacklist.Length != 0)
						BlacklistProcesses = blacklist.ToImmutableArray<string>();

					break;
				}

				case BlacklistMode.MINIMAL:
				{
					// TODO: set this to something
					break;
				}
			}
		}

		public ProcessHandler(string[] blacklist)
		{
			BlacklistProcesses = blacklist.ToImmutableArray<string>();
			Mode = BlacklistMode.CUSTOM;
		}


		public void ListProcesses()
		{
			var procList = Process.GetProcesses();
			if (procList == null || procList.Length == 0)
				return;

			foreach (var proc in procList)
			{
				if (proc == null)
					continue; // jump over

				try
				{
					if (proc.MainWindowHandle != 0)
						Console.WriteLine($"{proc.ProcessName}, {proc.MachineName}, {proc.Id}, {proc.SessionId}, {proc.MainWindowHandle}");
				} catch (Exception e)
				{
					// TODO: do whatever to the exception and discard handles
					continue;
				}
			}
		}

		public bool KillProcesses() {
			if (BlacklistProcesses == null || BlacklistProcesses.Length == 0)
			{
				// nothing to blacklist
				return true; 
			}
			
			var procList	= Process.GetProcesses();
			if (procList == null || procList.Length == 0)
			{
				// no process exists
				return true;
			}

			// TODO: add a proper elevation check
			foreach (var proc in procList)
			{
				foreach (var blProc in BlacklistProcesses)
				{
					if (proc.ProcessName == blProc)
					{
						// kill
						try
						{
							proc.Kill();
						} catch (Exception e)
						{
							// TODO: send notif and discard handles
							return false;
						}
					}
				}
			}
			
			return true;
		}

		/// <summary>
		/// Used to spawn Anki
		/// </summary>
		/// <returns></returns>
		public static bool SpawnProcess() { return true; }

		/// <summary>
		/// DEMO FOR NOW.
		/// </summary>
		void KillerScript()
		{
			int count = 0;
			string[] blacklistKeywords = { "Riot", "League", "notepad" };

			// span a bunch of notepad processes
			var num = new Random();
			int myNum = (int)(num.NextInt64() % 10 + 5);

			var notepadApp = new ProcessStartInfo();
			notepadApp.FileName = "Notepad";

			for (int i = 0; i < myNum; ++i)
			{
				Process.Start(notepadApp);
			}

			// close the blacklisted processes
			while (true)
			{
				foreach (var keyword in blacklistKeywords)
				{
					var procList = Process.GetProcessesByName(keyword);
					if (procList != null || procList.Length != 0)
					{
						foreach (var proc in procList)
						{
							Console.WriteLine("You are not allowed to have this open! {0}: {1}", proc.ProcessName, proc.Id);
							proc.Kill();
							count++;
						}
					}
				}
			}

			Console.WriteLine("There have been a total of {0} processes that were killed.", count);
		}
	}
}
