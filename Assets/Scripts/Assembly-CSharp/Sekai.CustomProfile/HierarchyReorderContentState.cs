using System.Collections.Generic;
using Sekai.FSM;
using Sekai.UI;

namespace Sekai.CustomProfile
{
	public class HierarchyReorderContentState : global::Sekai.FSM.IState
	{
		private readonly ContentHierarchyView owner;

		private readonly global::Sekai.UI.ReorderableList reorderableList;

		public HierarchyReorderContentState(ContentHierarchyView owner, global::Sekai.UI.ReorderableList reorderableList)
		{
			this.owner = owner;
			this.reorderableList = reorderableList;
		}

		public void OnEnter()
		{
			global::Sekai.UI.ReorderableList reorderableList = this.reorderableList;
			for (int num = 0; num < reorderableList.ElementCount; num++)
			{
				this.reorderableList.GetElementOf(num).GetComponent<global::Sekai.UI.ReorderableElement>().Draggable = true;
				reorderableList = this.reorderableList;
			}
			ContentHierarchyView contentHierarchyView = owner;
			int num2 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> elements = contentHierarchyView.Elements;
				if (num2 >= elements.Count)
				{
					break;
				}
				elements[num2].Deselect();
				contentHierarchyView = owner;
				num2++;
			}
			this.reorderableList.OnSelect.AddListener((int _index) =>
			{
				owner.OnSelectedContent.Invoke(ContentHierarchyView.StateType.ReorderContent, _index);
			});
		}

		public void OnExit()
		{
			reorderableList.OnSelect.RemoveAllListeners();
		}

		public void OnUpdate()
		{
		}
	}
}
