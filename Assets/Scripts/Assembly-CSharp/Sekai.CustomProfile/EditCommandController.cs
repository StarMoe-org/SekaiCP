using System.Collections.Generic;
using Beebyte.Obfuscator;

namespace Sekai.CustomProfile
{
	public class EditCommandController
	{
		private const int INITIAL_COMMAND_LIST_CAPACITY = 256;

		private int currentCommandSeek = -1;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> commandHistory = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase>(256);

		public bool CanUndo => (uint)currentCommandSeek >> 31 == 0;

		public bool CanRedo
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> list = commandHistory;
				return currentCommandSeek + 1 < list.Count;
			}
		}

		public int HistoryCount => commandHistory.Count;

		public int Seek => currentCommandSeek;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> list = commandHistory;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].Dispose();
				list = commandHistory;
			}
			currentCommandSeek = -1;
			list.Clear();
		}

		public void Execute(EditCommandBase command)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> list = commandHistory;
			int count = list.Count;
			int num = currentCommandSeek;
			if (num < count + -1)
			{
				for (int num2 = num + 1; num2 < count; num2++)
				{
					list[num2].Dispose();
					list = commandHistory;
					count = list.Count;
				}
				int num3 = currentCommandSeek;
				list.RemoveRange(num3 + 1, count + ~num3);
				list = commandHistory;
			}
			list.Add(command);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> list2 = commandHistory;
			int count2 = list2.Count;
			currentCommandSeek = count2 + -1;
			list2[count2 + -1].Execute();
		}

		public void Undo()
		{
			int num = currentCommandSeek;
			if ((uint)num >> 31 << 31 == 0)
			{
				commandHistory[num].Undo();
				currentCommandSeek += -1;
			}
		}

		public void Redo()
		{
			if (CanRedo)
			{
				int num = currentCommandSeek;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> list = commandHistory;
				currentCommandSeek = num + 1;
				list[num + 1].Redo();
			}
		}

		public void AllUndo()
		{
			int num = currentCommandSeek;
			if ((uint)num >> 31 << 31 == 0)
			{
				while (true)
				{
					commandHistory[num].Undo();
					if (num <= 0)
					{
						break;
					}
					num += -1;
				}
				currentCommandSeek = -1;
			}
			else
			{
				currentCommandSeek = -1;
			}
		}
	}
}
