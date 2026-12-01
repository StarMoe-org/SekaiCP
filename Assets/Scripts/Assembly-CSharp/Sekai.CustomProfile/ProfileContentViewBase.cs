using UnityEngine;

namespace Sekai.CustomProfile
{
	public abstract class ProfileContentViewBase : global::UnityEngine.MonoBehaviour, IContentAccesable
	{
		private global::UnityEngine.RectTransform cachedRectTransform;

		public int Layer
		{
			get
			{
				return transform.GetSiblingIndex();
			}
			set
			{
				transform.SetSiblingIndex(value);
			}
		}

		global::UnityEngine.Vector2 IContentAccesable.CachedLocalPosition { get; set; } = global::UnityEngine.Vector2.zero;

		global::UnityEngine.Vector3 IContentAccesable.CachedLocalScale { get; set; } = global::UnityEngine.Vector3.zero;

		global::UnityEngine.Quaternion IContentAccesable.CachedRotation { get; set; } = global::UnityEngine.Quaternion.identity;

		public bool Lock { get; set; }

		public bool Visible
		{
			get
			{
				return Alpha >= 1f;
			}
			set
			{
				Alpha = ((!value) ? 0f : 1f);
			}
		}

		public virtual bool LongPressableOnViewer
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSelectable
		{
			get
			{
				if (Lock)
				{
					return false;
				}
				return IsValid;
			}
		}

		public abstract ContentType Type { get; }

		public virtual bool Scalable => true;

		public virtual bool Rotatable => true;

		public virtual bool Duplicatable => false;

		public virtual bool IsLoadResource => false;

		public global::UnityEngine.RectTransform RectTransform
		{
			get
			{
				if (cachedRectTransform == null)
				{
					global::UnityEngine.Transform transform = base.transform;
					if (transform is not null)
					{
						cachedRectTransform = transform as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
					}
					else
					{
						cachedRectTransform = null;
					}
				}
				return cachedRectTransform;
			}
		}

		public global::UnityEngine.Vector3 IgnoreInverseScale
		{
			get
			{
				global::UnityEngine.Vector3 localScale = RectTransform.localScale;
				return new global::UnityEngine.Vector3
				{
					x = ((!(localScale.x < 0f)) ? localScale.x : (-localScale.x)),
					y = localScale.y,
					z = localScale.z
				};
			}
		}

		public bool IsInversed => RectTransform.localScale.x < 0f;

		public bool IsValid
		{
			get
			{
				if (gameObject != null)
				{
					return gameObject.activeSelf;
				}
				return false;
			}
		}

		public abstract float Alpha { get; set; }

		public abstract bool Editable { get; set; }
	}
}
