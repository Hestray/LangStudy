using Avalonia.Controls;
using System;
using System.Collections.Generic;

namespace LangStudy {
	static class Helper {
		/// <summary>
		/// Dumps the variable in the current window
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="target">The textblock target that you want to dump the value in</param>
		/// <param name="entity">The value to be dumped</param>
		public static void VarDump<T>(TextBlock target, IEnumerable<T> entity) => target.Text = string.Join(Environment.NewLine, entity);
	}
}
