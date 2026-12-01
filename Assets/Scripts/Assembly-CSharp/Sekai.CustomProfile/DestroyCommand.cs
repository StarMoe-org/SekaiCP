using System.Collections.Generic;

namespace Sekai.CustomProfile
{
	public class DestroyCommand : EditCommandBase
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> accesables;

		private readonly global::System.Collections.Generic.List<int> layers;

		public DestroyCommand(IContentAccesable accesable)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> list = (accesables = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable>());
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> list2 = accesables;
			list.Add(accesable);
			layers = new global::System.Collections.Generic.List<int>();
			layers.Add(accesable.Layer);
		}

		public DestroyCommand(global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> accesables)
		{
			this.accesables = accesables;
			layers = new global::System.Collections.Generic.List<int>(accesables.Count);
			if (accesables.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				layers.Add(accesables[num].Layer);
				if (num + 1 >= accesables.Count)
				{
					break;
				}
				num++;
			}
		}

		public override void Execute()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> list = accesables;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].RectTransform.gameObject.SetActive(value: false);
				accesables[num].Layer = int.MaxValue;
				list = accesables;
			}
		}

		public override void Undo()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IContentAccesable> list = accesables;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].RectTransform.gameObject.SetActive(value: true);
				accesables[num].Layer = layers[num];
				list = accesables;
			}
		}

		public override void Redo()
		{
			Execute();
		}

		public override void Dispose()
		{
		}
	}
}
