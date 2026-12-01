using System;
using System.Collections.Generic;
using Sekai.FSM;
using Sekai.UI;

namespace Sekai.CustomProfile
{
	public class HierarchyDeleteContentState : global::Sekai.FSM.IState
	{
		private readonly ContentHierarchyView owner;

		private readonly global::Sekai.UI.ReorderableList reorderableList;

		private readonly SwitchButton changeModeButton;

		public HierarchyDeleteContentState(ContentHierarchyView owner, global::Sekai.UI.ReorderableList reorderableList)
		{
			this.owner = owner;
			this.reorderableList = reorderableList;
		}

		public void OnEnter()
		{
			changeModeButton.OnSelected.AddListener(() =>
			{
				if (TryGetPlanToDeleteIndexes(out var result))
				{
					global::System.Comparison<int> comparison = (int a, int b) => b - a;
					result.Sort(comparison);
					int count = result.Count;
					ContentHierarchyView contentHierarchyView2 = owner;
					if (0 < count)
					{
						int num3 = 0;
						while (true)
						{
							contentHierarchyView2.RemoveContentAt(result[num3]);
							int count2 = result.Count;
							contentHierarchyView2 = owner;
							if (num3 + 1 >= count2)
							{
								break;
							}
							num3++;
						}
						contentHierarchyView2.OnDestroyElements.Invoke(result);
					}
					else
					{
						contentHierarchyView2.OnDestroyElements.Invoke(result);
					}
				}
				BackToReorderState();
				ContentHierarchyView contentHierarchyView3 = owner;
				contentHierarchyView3.UpdateContentCountText(contentHierarchyView3.Elements.Count);
			});
			global::Sekai.UI.ReorderableList reorderableList = this.reorderableList;
			for (int num = 0; num < reorderableList.ElementCount; num++)
			{
				this.reorderableList.GetElementOf(num).GetComponent<global::Sekai.UI.ReorderableElement>().Draggable = false;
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
				ContentHierarchyElementView contentHierarchyElementView = owner.Elements[_index];
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> elements2 = owner.Elements;
				bool isSelected = contentHierarchyElementView.IsSelected;
				ContentHierarchyElementView contentHierarchyElementView2 = elements2[_index];
				if (isSelected)
				{
					contentHierarchyElementView2.Deselect();
				}
				else
				{
					contentHierarchyElementView2.Select();
				}
				owner.OnSelectedContent.Invoke(ContentHierarchyView.StateType.DeleteContent, _index);
			});
		}

		public void OnExit()
		{
			reorderableList.OnSelect.RemoveAllListeners();
			changeModeButton.OnSelected.RemoveAllListeners();
		}

		public void OnUpdate()
		{
		}

		private bool TryGetPlanToDeleteIndexes(out global::System.Collections.Generic.List<int> result)
		{
			result = new global::System.Collections.Generic.List<int>(owner.Elements.Count);
			ContentHierarchyView contentHierarchyView = owner;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> elements = contentHierarchyView.Elements;
				if (num >= elements.Count)
				{
					break;
				}
				if (elements[num].IsSelected)
				{
					result.Add(num);
				}
				contentHierarchyView = owner;
				num++;
			}
			return result.Count > 0;
		}

		private void BackToReorderState()
		{
			changeModeButton.Refresh(enable: false);
			owner.ChangeStateTo(ContentHierarchyView.StateType.ReorderContent);
		}
	}
}
