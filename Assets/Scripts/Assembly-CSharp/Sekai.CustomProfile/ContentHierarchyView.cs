using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class ContentHierarchyView : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		public enum StateType
		{
			ReorderContent,
			DeleteContent
		}

		[global::System.SerializableAttribute]
		public class OnSelectElementCallback : global::UnityEngine.Events.UnityEvent<global::Sekai.CustomProfile.ContentHierarchyView.StateType, int>
		{
		}

		[global::System.SerializableAttribute]
		public class OnDestroyElementsCallback : global::UnityEngine.Events.UnityEvent<global::System.Collections.Generic.List<int>>
		{
		}

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.ReorderableList reorderableList;

		[global::UnityEngine.SerializeField]
		private ContentHierarchyElementView elementPrefab;

		[global::UnityEngine.SerializeField]
		private ContentHierarchySizeHandle sizeHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh countText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh hideLayerCountText;

		[global::UnityEngine.SerializeField]
		private float minimumHeightSize = 838f;

		[global::UnityEngine.SerializeField]
		private float maximumHeightSize = 838f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform sizeHandlerIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton deleteButton;

		[global::UnityEngine.SerializeField]
		private OnSelectElementCallback onSelectElement;

		[global::UnityEngine.SerializeField]
		private OnDestroyElementsCallback onDestroyElements;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.RectTransform parentRectTransform;

		private global::UnityEngine.Vector2 prevInputLocalPosition = global::UnityEngine.Vector2.zero;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileContentViewBase> previewInsntaceTable;

		private bool isMaximumSize;

		private int beginOrderIndex;

		private global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.ContentHierarchyView.StateType> stateMachine;

		public OnSelectElementCallback OnSelectedContent => onSelectElement;

		public global::Sekai.UI.ReorderableList.OnReorderCallback OnBeginOrder => reorderableList.OnBeginOrder;

		public global::Sekai.UI.ReorderableList.OnReorderCallback OnUpdateOrder => reorderableList.OnUpdateOrder;

		public global::Sekai.UI.ReorderableList.OnReorderCallback OnEndOrder => reorderableList.OnEndOrder;

		public OnDestroyElementsCallback OnDestroyElements => onDestroyElements;

		public global::System.Action<global::Sekai.CustomProfile.ContentHierarchyView.StateType, int, bool> OnSelectedContentVisible { get; set; }

		public global::System.Action<global::Sekai.CustomProfile.ContentHierarchyView.StateType, int, bool> OnSelectedContentLock { get; set; }

		public global::System.Action<global::Sekai.CustomProfile.ContentHierarchyView.StateType> OnChangeState { get; set; }

		public global::System.Action OnBeginDragWindow { get; set; }

		public global::System.Action OnEndDragWindow { get; set; }

		public bool IsActivate => gameObject.activeSelf;

		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> Elements { get; private set; }

		public global::System.Collections.Generic.HashSet<int> PlanToDeleteSet { get; private set; }

		public int ElementCount => Elements?.Count ?? 0;

		public bool IsMaximumSize
		{
			get
			{
				return isMaximumSize;
			}
			set
			{
				if (isMaximumSize != value)
				{
					OnChangeSize(value);
				}
			}
		}

		public global::UnityEngine.RectTransform RectTransform
		{
			get
			{
				if (this.rectTransform == null)
				{
					global::UnityEngine.Transform transform = base.transform;
					if (transform is not null)
					{
						this.rectTransform = transform as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
					}
					else
					{
						this.rectTransform = null;
					}
				}
				return this.rectTransform;
			}
		}

		public global::UnityEngine.RectTransform ParentRectTransform
		{
			get
			{
				if (parentRectTransform == null)
				{
					global::UnityEngine.Transform parent = transform.parent;
					if (parent is not null)
					{
						parentRectTransform = parent as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = parent as global::UnityEngine.RectTransform;
					}
					else
					{
						parentRectTransform = null;
					}
				}
				return parentRectTransform;
			}
		}

		public void RefreshParams()
		{
			reorderableList.ScrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		public void Activate(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents)
		{
			gameObject.SetActive(value: true);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			Elements = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView>(CustomProfileUtility.MaxPlaceContentCount);
			PlanToDeleteSet = new global::System.Collections.Generic.HashSet<int>();
			previewInsntaceTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileContentViewBase>(CustomProfileUtility.MaxPlaceContentCount);
			int count = contents.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					ContentHierarchyElementView contentHierarchyElementView = UnityEngine.Object.Instantiate(elementPrefab, reorderableList.ScrollRect.content);
					contentHierarchyElementView.gameObject.SetActive(value: true);
					global::Cysharp.Threading.Tasks.UniTaskVoid uniTaskVoid = contentHierarchyElementView.Refresh(contents[num].name, contents[num].Alpha >= 1f, contents[num].Lock);
					contentHierarchyElementView.OnSelectedVisible = OnSelectedVisibleButton;
					contentHierarchyElementView.OnSelectedLock = OnSelectedLockButton;
					AddContent(contentHierarchyElementView);
					UpdateElementPreviewAt(Elements.Count + -1, contents[num]);
					if (num + -1 < 0)
					{
						break;
					}
					num += -1;
				}
			}
			stateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.CustomProfile.ContentHierarchyView.StateType>(2);
			stateMachine.Add(StateType.ReorderContent, new HierarchyReorderContentState(this, reorderableList));
			stateMachine.Add(StateType.DeleteContent, new HierarchyDeleteContentState(this, reorderableList));
			stateMachine.ChangeTo(StateType.ReorderContent);
			deleteButton.onClick.AddListener(() =>
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(Elements.Count);
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list2 = Elements;
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					if (list2[num2].IsSelected)
					{
						list.Add(Elements[num2].AccessIndex);
					}
					list2 = Elements;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				list.Sort((int a, int b) => b - a);
				if (list.Count >= 1)
				{
					int num3 = 0;
					while (true)
					{
						RemoveContentAt(list[num3]);
						if (num3 + 1 >= list.Count)
						{
							break;
						}
						num3++;
					}
				}
				onDestroyElements.Invoke(list);
				UpdateContentCountText(Elements.Count);
				UpdateHideCount();
				deleteButton.enabled = false;
			});
			deleteButton.enabled = false;
			UpdateContentCountText(contents.Count);
			UpdateHideCount();
		}

		public void Inactivate()
		{
			StopAllCoroutines();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.ProfileContentViewBase> item in previewInsntaceTable)
			{
				if (!(item.Value == null))
				{
					UnityEngine.Object.Destroy(item.Value.gameObject);
				}
			}
			deleteButton.onClick.RemoveAllListeners();
			stateMachine.Exit();
			previewInsntaceTable.Clear();
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			int count = list.Count;
			list.Clear();
			reorderableList.ClearElement();
			stateMachine.Clear();
			gameObject.SetActive(value: false);
		}

		public void ChangeStateTo(StateType to)
		{
			stateMachine.ChangeTo(to);
			global::CP.SystemUtility.SafeCallback(OnChangeState, to);
		}

		public void AddContent(ContentHierarchyElementView view)
		{
			Elements.Add(view);
			reorderableList.AddElement(view.gameObject);
		}

		public void RemoveContentAt(int index)
		{
			reorderableList.RemoveElementAt(index);
			int num = Elements.Count;
			while (true)
			{
				if (num + -1 < 0)
				{
					return;
				}
				if (Elements[num + -1].AccessIndex == index)
				{
					break;
				}
				num += -1;
			}
			Elements.RemoveAt(num + -1);
		}

		public void SelectTo(int targetIndex, bool autoScrollSelectContent)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			int count = list.Count;
			if (count == 0)
			{
				return;
			}
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					int accessIndex = list[num].AccessIndex;
					ContentHierarchyElementView contentHierarchyElementView = Elements[num];
					if (accessIndex == targetIndex)
					{
						contentHierarchyElementView.Select();
					}
					else if (contentHierarchyElementView.IsSelected)
					{
						Elements[num].Deselect();
					}
					list = Elements;
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			if (autoScrollSelectContent)
			{
				global::UnityEngine.UI.ScrollRect scrollRect = reorderableList.ScrollRect;
				float verticalNormalizedPosition;
				if (!((float)targetIndex / (float)(count + -1) < 0f))
				{
					float num2 = (float)targetIndex / (float)(count + -1);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					verticalNormalizedPosition = 1f - ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					verticalNormalizedPosition = 1f;
				}
				scrollRect.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			deleteButton.enabled = true;
		}

		public void RenameTo(int targetIndex, string newName)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (list[num].AccessIndex == targetIndex)
				{
					global::Cysharp.Threading.Tasks.UniTaskVoid uniTaskVoid = Elements[num].SetText(newName);
				}
				list = Elements;
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		public void DeselectAll()
		{
			deleteButton.enabled = false;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].IsSelected)
				{
					Elements[num].Deselect();
				}
				list = Elements;
			}
		}

		public void UpdateView(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			int count = contents.Count;
			if (count + -1 >= 0)
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
				int num = 0;
				int num2 = count + -1;
				while (true)
				{
					if (list.Count <= num)
					{
						ContentHierarchyElementView contentHierarchyElementView = UnityEngine.Object.Instantiate(elementPrefab, reorderableList.ScrollRect.content);
						contentHierarchyElementView.gameObject.SetActive(value: true);
						contentHierarchyElementView.OnSelectedVisible = OnSelectedVisibleButton;
						contentHierarchyElementView.OnSelectedLock = OnSelectedLockButton;
						AddContent(contentHierarchyElementView);
						list = Elements;
					}
					list[num].transform.SetSiblingIndex(num);
					global::Cysharp.Threading.Tasks.UniTaskVoid uniTaskVoid = Elements[num].Refresh(contents[num2].name, contents[num2].Alpha >= 1f, contents[num2].Lock);
					UpdateElementPreviewAt(num, contents[num2]);
					bool flag = hashSet.Add(contents[num2].GetInstanceID());
					if (num2 + -1 < 0)
					{
						break;
					}
					int count2 = contents.Count;
					list = Elements;
					num = count2 - num2;
					num2 += -1;
				}
			}
			int count3 = Elements.Count;
			if (count3 + -1 >= contents.Count)
			{
				int num3 = count3 + -1;
				while (true)
				{
					RemoveContentAt(num3);
					if (num3 + -1 < contents.Count)
					{
						break;
					}
					num3 += -1;
				}
			}
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>(previewInsntaceTable.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.CustomProfile.ProfileContentViewBase> item in previewInsntaceTable)
			{
				if (!hashSet.Contains(item.Key))
				{
					if (item.Value != null)
					{
						UnityEngine.Object.Destroy(item.Value.gameObject);
					}
					list2.Add(item.Key);
				}
			}
			if (list2.Count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					bool flag2 = previewInsntaceTable.Remove(list2[num4]);
					if (num4 + 1 >= list2.Count)
					{
						break;
					}
					num4++;
				}
				UpdateContentCountText(contents.Count);
				UpdateHideCount();
			}
			else
			{
				UpdateContentCountText(contents.Count);
				UpdateHideCount();
			}
		}

		public void AddContentToFront(ProfileContentViewBase content)
		{
			ContentHierarchyElementView contentHierarchyElementView = UnityEngine.Object.Instantiate(elementPrefab, reorderableList.ScrollRect.content);
			contentHierarchyElementView.gameObject.SetActive(value: true);
			contentHierarchyElementView.OnSelectedVisible = OnSelectedVisibleButton;
			contentHierarchyElementView.OnSelectedLock = OnSelectedLockButton;
			AddContent(contentHierarchyElementView);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			int count = list.Count;
			list[count + -1].transform.SetSiblingIndex(0);
			global::Cysharp.Threading.Tasks.UniTaskVoid uniTaskVoid = Elements[count + -1].Refresh(content.name, content.Alpha >= 1f, content.Lock);
			UpdateElementPreviewAt(count + -1, content);
			UpdateContentCountText(Elements.Count);
		}

		public void UpdateElementPreviewAt(int index, ProfileContentViewBase content)
		{
			if (content.Type == ContentType.Text)
			{
				Elements[index].ActivatePreviewText();
			}
			else
			{
				StartCoroutine(ApplyPreviewInstanceCoroutine(index, content));
			}
		}

		public void UpdateContentCountText(int count)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::Sekai.UI.CustomTextMesh customTextMesh = countText;
			int maxPlaceContentCount = CustomProfileUtility.MaxPlaceContentCount;
			object[] array = new object[2] { count, null };
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			object obj = CustomProfileUtility.MaxPlaceContentCount;
			if (obj != null)
			{
				array[1] = obj;
				customTextMesh.SetWordingText((maxPlaceContentCount <= count) ? "WORD_CUSTOM_PROFILE_LAYER_MAX_FORMAT" : "WORD_CUSTOM_PROFILE_LAYER_NUM_FORMAT", array);
			}
			else
			{
				array[1] = obj;
				customTextMesh.SetWordingText((maxPlaceContentCount <= count) ? "WORD_CUSTOM_PROFILE_LAYER_MAX_FORMAT" : "WORD_CUSTOM_PROFILE_LAYER_NUM_FORMAT", array);
			}
		}

		void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			ScreenPointToLocalPointInContent(eventData.position, out prevInputLocalPosition);
			global::CP.SystemUtility.SafeCallback(OnBeginDragWindow);
		}

		void global::UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::CP.SystemUtility.SafeCallback(OnEndDragWindow);
		}

		void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::UnityEngine.Vector2 anchoredPosition = RectTransform.anchoredPosition;
			ScreenPointToLocalPointInContent(eventData.position, out var localPoint);
			float x = prevInputLocalPosition.x;
			float y = prevInputLocalPosition.y;
			global::UnityEngine.Rect rect = ParentRectTransform.rect;
			global::UnityEngine.Rect rect2 = RectTransform.rect;
			RectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x + ((anchoredPosition.x + ((!(anchoredPosition.x + (localPoint.x - x) < 0f)) ? (localPoint.x - x) : 0f) + rect2.width > rect.width) ? 0f : ((!(anchoredPosition.x + (localPoint.x - x) < 0f)) ? (localPoint.x - x) : 0f)),
				y = anchoredPosition.y + ((anchoredPosition.y + ((!(anchoredPosition.y + (localPoint.y - y) - rect2.height < -rect.height)) ? (localPoint.y - y) : 0f) > 0f) ? 0f : ((!(anchoredPosition.y + (localPoint.y - y) - rect2.height < -rect.height)) ? (localPoint.y - y) : 0f))
			};
			prevInputLocalPosition = localPoint;
		}

		internal void OnChangeSize(bool maximum)
		{
			global::UnityEngine.Vector2 sizeDelta = RectTransform.sizeDelta;
			float num = maximumHeightSize;
			float num2 = minimumHeightSize;
			RectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = ((!maximum) ? num2 : num)
			};
			UpdateSizeHandlIconRotation(maximum);
			global::UnityEngine.Rect rect = RectTransform.rect;
			global::UnityEngine.Rect rect2 = ParentRectTransform.rect;
			global::UnityEngine.Vector2 anchoredPosition = RectTransform.anchoredPosition;
			float y2;
			float x2;
			if (rect.height + global::System.Math.Abs(anchoredPosition.y) > rect2.height)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = RectTransform.anchoredPosition;
				float x = global::UnityEngine.Vector2.up.x;
				float y = global::UnityEngine.Vector2.up.y;
				float num3 = anchoredPosition2.x - (rect2.height - (rect.height + global::System.Math.Abs(anchoredPosition.y))) * x;
				y2 = anchoredPosition2.y - (rect2.height - (rect.height + global::System.Math.Abs(anchoredPosition.y))) * y;
				x2 = num3;
			}
			else
			{
				float x3 = anchoredPosition.x;
				y2 = anchoredPosition.y;
				x2 = x3;
			}
			RectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
			isMaximumSize = maximum;
		}

		private void UpdateSizeHandlIconRotation(bool maximum)
		{
			global::UnityEngine.RectTransform rectTransform = sizeHandlerIcon;
			float z;
			float w;
			float x;
			float y;
			if (maximum)
			{
				z = global::UnityEngine.Quaternion.identity.z;
				w = global::UnityEngine.Quaternion.identity.w;
				x = global::UnityEngine.Quaternion.identity.x;
				y = global::UnityEngine.Quaternion.identity.y;
			}
			else
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, 180f);
				float x2 = quaternion.x;
				float y2 = quaternion.y;
				float z2 = quaternion.z;
				w = quaternion.w;
				z = z2;
				y = y2;
				x = x2;
			}
			rectTransform.rotation = new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		private global::System.Collections.IEnumerator ApplyPreviewInstanceCoroutine(int elementIndex, ProfileContentViewBase content)
		{
			global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
			if (content.IsLoadResource)
			{
				Elements[elementIndex].SetActiveLoadPreviewIcon(active: true);
				while (content.IsLoadResource)
				{
					yield return waitForEndOfFrame;
				}
				Elements[elementIndex].SetActiveLoadPreviewIcon(active: false);
			}
			if (!content.IsValid)
			{
				yield break;
			}
			int instanceID = content.GetInstanceID();
			if (!previewInsntaceTable.TryGetValue(instanceID, out var value) || value == null)
			{
				ProfileContentViewBase profileContentViewBase = UnityEngine.Object.Instantiate(content);
				if (profileContentViewBase is not null && profileContentViewBase is ImageContentView)
				{
					(profileContentViewBase as ImageContentView).GetComponent<ImageContentView>().Image.material = null;
				}
				bool flag = previewInsntaceTable.ContainsKey(instanceID);
				global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.ProfileContentViewBase> dictionary = previewInsntaceTable;
				if (flag)
				{
					dictionary[instanceID] = profileContentViewBase;
				}
				else
				{
					dictionary.Add(instanceID, profileContentViewBase);
				}
				if (profileContentViewBase.Type == ContentType.Shape)
				{
					ShapeContentView shapeContentView = profileContentViewBase as ShapeContentView;
					shapeContentView.Alpha = 1f;
					shapeContentView.OutlineAlpha = 1f;
					shapeContentView.OutlineSize = 0f;
					shapeContentView.MainColorId = 1;
				}
			}
			Elements[elementIndex].SetPreviewInstance(previewInsntaceTable[instanceID]);
		}

		private void Awake()
		{
			elementPrefab.gameObject.SetActive(value: false);
			global::UnityEngine.Rect rect = ParentRectTransform.rect;
			RectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 sizeDelta = RectTransform.sizeDelta;
			RectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = rect.height
			};
		}

		private void OnEnable()
		{
			sizeHandler.OnChangeSize.AddListener(() =>
			{
				OnChangeSize(!isMaximumSize);
			});
			global::Sekai.UI.ReorderableList reorderableList = this.reorderableList;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomProfileUtility).TypeHandle);
			if (reorderableList is null)
			{
				throw new global::System.NullReferenceException();
			}
			reorderableList.LongPressTimeSec = CustomProfileUtility.DragModeLongPressTimeSec;
			UpdateSizeHandlIconRotation(isMaximumSize);
		}

		private void OnDisable()
		{
			sizeHandler.OnChangeSize.RemoveAllListeners();
		}

		private void ScreenPointToLocalPointInContent(global::UnityEngine.Vector2 inputScreenPoint, out global::UnityEngine.Vector2 localPoint)
		{
			global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.RenderCamera, rect: ParentRectTransform, screenPoint: inputScreenPoint, localPoint: out localPoint);
		}

		private void OnSelectedVisibleButton(int index, bool visible)
		{
			global::CP.SystemUtility.SafeCallback(action: OnSelectedContentVisible, param1: stateMachine.CurrentKey, param2: index, param3: visible);
			UpdateHideCount();
		}

		private void OnSelectedLockButton(int index, bool isLock)
		{
			global::CP.SystemUtility.SafeCallback(action: OnSelectedContentLock, param1: stateMachine.CurrentKey, param2: index, param3: isLock);
			UpdateHideCount();
		}

		private void UpdateHideCount()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ContentHierarchyElementView> list = Elements;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (num < list.Count)
			{
				if (!list[num].Visible)
				{
					num2 = num3 + 1;
					num3++;
				}
				list = Elements;
				num++;
			}
			hideLayerCountText.SetText(num2.ToString());
		}
	}
}
