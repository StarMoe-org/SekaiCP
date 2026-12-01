using System;

namespace Sekai.CustomProfile
{
	public abstract class EditCommandBase : global::System.IDisposable
	{
		public abstract void Execute();

		public abstract void Undo();

		public abstract void Redo();

		public abstract void Dispose();
	}
}
