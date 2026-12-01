using System.Collections.Generic;
using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class ProfileCardView : global::UnityEngine.MonoBehaviour, global::Sekai.UI.ICreateTextureTarget
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask mask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage backgroundFrame;

		private global::UnityEngine.RectTransform rectTransform;

		private global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase>(256);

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

		public int ContentCount => contents.Count;

		public int ValidateContentCount
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = contents;
				int num = 0;
				int num2 = 0;
				while (num < list.Count)
				{
					if (!(list[num] == null))
					{
						num2 += (contents[num].IsValid ? 1 : 0);
					}
					list = contents;
					num++;
				}
				return num2;
			}
		}

		public bool EnableAutoOrganize { get; set; } = true;

		public bool EnableMask
		{
			get
			{
				return mask.enabled;
			}
			set
			{
				mask.enabled = value;
			}
		}

		global::UnityEngine.Transform global::Sekai.UI.ICreateTextureTarget.Transform => transform;

		void global::Sekai.UI.ICreateTextureTarget.OnPreCreateTexture()
		{
			backgroundFrame.sprite = null;
			global::UnityEngine.Object.Destroy(mask);
			gameObject.AddComponent<global::UnityEngine.UI.RectMask2D>();
		}

		public void AddContent(ProfileContentViewBase content)
		{
			contents.Add(content);
		}

		public void AddContentRange(global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> contents)
		{
			if (contents.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					contents[num].RectTransform.SetParent(RectTransform, worldPositionStays: false);
					if (num + 1 >= contents.Count)
					{
						break;
					}
					num++;
				}
				contents.AddRange(contents);
			}
			else
			{
				contents.AddRange(contents);
			}
		}

		public ProfileContentViewBase GetContentOf(int index)
		{
			return contents[index];
		}

		public ProfileContentViewBase GetContentFromLayer(int layer)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = contents;
			int num = 0;
			while (num < list.Count)
			{
				if (list[num].Layer != layer)
				{
					list = contents;
					num++;
					continue;
				}
				return contents[num];
			}
			return null;
		}

		public void SortContents()
		{
			contents.Sort((ProfileContentViewBase a, ProfileContentViewBase b) => a.Layer - b.Layer);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = contents;
			int count = list.Count;
			list.Clear();
			int childCount = RectTransform.childCount;
			if (childCount + -1 < 0)
			{
				return;
			}
			int num = childCount + -1;
			while (true)
			{
				global::UnityEngine.Object.Destroy(RectTransform.GetChild(num).gameObject);
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void RebuildContentData()
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileContentViewBase> list = contents;
			int count = list.Count;
			list.Clear();
			global::UnityEngine.RectTransform rectTransform = RectTransform;
			for (int num = 0; num < rectTransform.childCount; num++)
			{
				ProfileContentViewBase component = RectTransform.GetChild(num).gameObject.GetComponent<ProfileContentViewBase>();
				if (component.IsValid)
				{
					contents.Add(component);
				}
				rectTransform = RectTransform;
			}
		}

		private void OnTransformChildrenChanged()
		{
			if (!EnableAutoOrganize)
			{
				return;
			}
			int count = contents.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform = RectTransform;
				bool flag = false;
				int num2 = 0;
				while (true)
				{
					int childCount = rectTransform.childCount;
					if (flag || num2 >= childCount)
					{
						break;
					}
					flag = RectTransform.GetChild(num2) == contents[num].transform;
					rectTransform = RectTransform;
					num2++;
				}
				if (!flag)
				{
					contents.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}
	}
}
