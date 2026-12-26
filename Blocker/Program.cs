using Blocker.Core;

Console.WriteLine("Hello, World!");

string[] blacklistKeywords = { "Riot", "League", "Notepad", "explorer" };

ProcessHandler pH = new ProcessHandler(blacklistKeywords);
pH.ListProcesses();
//ProcessHandling pH = new ProcessHandling();
//Thread.Sleep(5000);
//foreach (var p in pH.BlacklistProcesses)
//    Debug.WriteLine(p);

//// TODO: launch function that kills all processes and presists until corruption == 0, time window elapsed, or tasks are done
//while (true) // change condition
//	pH.KillProcesses();

//// TODO: add an update func to this class so that the processes are updated if mode == ALL is selected
