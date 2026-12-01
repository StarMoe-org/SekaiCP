using System.Collections.Generic;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class DuplicateCommand : EditCommandBase
	{
		private readonly IContentAccesable accesable;

		private readonly global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase> subCommands;

		public DuplicateCommand(IContentAccesable accesable)
		{
			this.accesable = accesable;
			subCommands = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.EditCommandBase>();
			subCommands.Add(new MoveCommand(accesable));
			subCommands.Add(new RotationCommand(accesable));
			subCommands.Add(new ScaleCommand(accesable));
		}

		public override void Execute()
		{
			foreach (EditCommandBase subCommand in subCommands)
			{
				subCommand.Execute();
			}
		}

		public override void Undo()
		{
			foreach (EditCommandBase subCommand in subCommands)
			{
				subCommand.Undo();
			}
			accesable.RectTransform.gameObject.SetActive(value: false);
		}

		public override void Redo()
		{
			foreach (EditCommandBase subCommand in subCommands)
			{
				subCommand.Redo();
			}
			accesable.RectTransform.gameObject.SetActive(value: true);
		}

		public override void Dispose()
		{
			if (accesable.RectTransform == null || accesable.RectTransform.gameObject == null)
			{
				return;
			}
			foreach (EditCommandBase subCommand in subCommands)
			{
				subCommand.Dispose();
			}
			global::UnityEngine.Object.Destroy(accesable.RectTransform.gameObject);
		}
	}
}
