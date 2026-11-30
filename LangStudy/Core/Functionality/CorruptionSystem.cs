using System;
using System.Collections.Generic;
using System.Text;

namespace LangStudy.Core.Functionality {
	enum StopCondition
	{
		TASK = 0,			// checks if TASK is done; if not, corruption continues unless task is being actively done
							// Task's process must not be included in the blacklist (throw an error if it is)
		INTERVAL,			// checks for time interval (depends on the system's time and synchronization with internet time, to prevent tempering)
		ANKI_DECK,			// sub-category of TASK (of which the number of decks can be set) ; DEFAULT for the app
		CORRUPTION_STATE	// check for corruption state == 0, which can be brought down by studying (thus effectively making it a study countdown)
							// requires a custom CORRUPTION_SPEED that depends on the amount of time you want to spend studying
							// you start with full corruption in this mode
	}

	internal class CorruptionSystem {

	}
}
