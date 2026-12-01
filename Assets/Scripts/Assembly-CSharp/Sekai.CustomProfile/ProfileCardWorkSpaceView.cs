using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ProfileCardWorkSpaceView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform verticalLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform horizontalLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rotationLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject noPlaceText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage lockImagePrefab;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.IEnumerator> lockAlphaAnimationTable;

		private global::System.Collections.Generic.Queue<global::Sekai.UI.CustomImage> lockImageQueue;

		private bool stopLockAnimation;

		public bool IsActiveSnapVerticalLine => verticalLine.gameObject.activeSelf;

		public bool IsActiveSnapHorizontalLine => horizontalLine.gameObject.activeSelf;

		public bool IsActiveSnapRotationLine => rotationLine.gameObject.activeSelf;

		public void SetActiveNoPlaceText(bool active)
		{
			if (noPlaceText.activeSelf != active)
			{
				noPlaceText.SetActive(active);
			}
		}

		public void SetActiveVerticalLine(bool active)
		{
			if (verticalLine.gameObject.activeSelf != active)
			{
				verticalLine.gameObject.SetActive(active);
			}
		}

		public void UpdateVericalLine(global::UnityEngine.Vector3 centerPosition)
		{
			verticalLine.localPosition = centerPosition;
		}

		public void SetActiveHorizontalLine(bool active)
		{
			if (horizontalLine.gameObject.activeSelf != active)
			{
				horizontalLine.gameObject.SetActive(active);
			}
		}

		public void UpdateHorizontalLine(global::UnityEngine.Vector3 centerPosition)
		{
			horizontalLine.localPosition = centerPosition;
		}

		public void EnableRotationLine(global::UnityEngine.Vector3 centerPosition, global::UnityEngine.Quaternion rotation)
		{
			if (!rotationLine.gameObject.activeSelf)
			{
				rotationLine.gameObject.SetActive(value: true);
			}
			rotationLine.localPosition = centerPosition;
			rotationLine.rotation = rotation;
		}

		public void DisableRotationLine()
		{
			if (rotationLine.gameObject.activeSelf)
			{
				rotationLine.gameObject.SetActive(value: false);
			}
		}

		public void SafePlayLockAlphaAnimation(ProfileContentViewBase content)
		{
			global::System.Collections.Generic.Queue<global::Sekai.UI.CustomImage> queue = lockImageQueue;
			stopLockAnimation = false;
			if (queue.Count <= 0)
			{
				queue.Enqueue(UnityEngine.Object.Instantiate(lockImagePrefab, transform));
			}
			int instanceId;
			int key = (instanceId = content.GetInstanceID());
			if (!lockAlphaAnimationTable.ContainsKey(key))
			{
				lockAlphaAnimationTable.Add(instanceId, null);
			}
			if (lockAlphaAnimationTable[instanceId] == null)
			{
				global::System.Collections.Generic.Queue<global::Sekai.UI.CustomImage> queue2 = lockImageQueue;
				lockAlphaAnimationTable[instanceId] = PlayLockAlphaCoroutine(content, queue2.Dequeue(), () =>
				{
					lockAlphaAnimationTable[instanceId] = null;
				});
				StartCoroutine(lockAlphaAnimationTable[instanceId]);
			}
		}

		public void StopLockAlphaAnimation()
		{
			stopLockAnimation = true;
		}

		private global::System.Collections.IEnumerator PlayLockAlphaCoroutine(ProfileContentViewBase content, global::Sekai.UI.CustomImage lockImage, global::System.Action onFinished)
		{
			lockImage.gameObject.SetActive(value: true);
			lockImage.transform.position = content.RectTransform.position;
			global::UnityEngine.Color color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			global::UnityEngine.Color color2 = lockImage.color;
			color.a = color2.a;
			float a = color2.a;
			while (a < 1f && gameObject.activeInHierarchy && gameObject.activeSelf && !stopLockAnimation)
			{
				float a2 = color.a;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				color.a = a2 + deltaTime / 0.1f;
				float g = color.g;
				float b = color.b;
				float r = color.r;
				lockImage.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a2 + deltaTime / 0.1f
				};
				yield return null;
				a = color.a;
			}
			color.a = 1f;
			float g2 = color.g;
			float b2 = color.b;
			float r2 = color.r;
			lockImage.color = new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = 1f
			};
			float waitTime = 1f;
			while (gameObject.activeInHierarchy && gameObject.activeSelf && !stopLockAnimation)
			{
				waitTime -= global::UnityEngine.Time.deltaTime;
				yield return null;
				if (waitTime > 0f)
				{
					continue;
				}
				break;
			}
			while (color.a > 0f && gameObject.activeInHierarchy && gameObject.activeSelf)
			{
				float a3 = color.a;
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				color.a = a3 + deltaTime2 / -0.1f;
				float g3 = color.g;
				float b3 = color.b;
				float r3 = color.r;
				lockImage.color = new global::UnityEngine.Color
				{
					r = r3,
					g = g3,
					b = b3,
					a = a3 + deltaTime2 / -0.1f
				};
				yield return null;
			}
			color.a = 0f;
			float g4 = color.g;
			float b4 = color.b;
			float r4 = color.r;
			lockImage.color = new global::UnityEngine.Color
			{
				r = r4,
				g = g4,
				b = b4
			};
			lockImage.gameObject.SetActive(value: false);
			lockImageQueue.Enqueue(lockImage);
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		private void Awake()
		{
			lockImagePrefab.gameObject.SetActive(value: false);
			lockAlphaAnimationTable = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.IEnumerator>(8);
			lockImageQueue = new global::System.Collections.Generic.Queue<global::Sekai.UI.CustomImage>(8);
			int num = 8;
			while (true)
			{
				global::Sekai.UI.CustomImage customImage = lockImagePrefab;
				lockImageQueue.Enqueue(UnityEngine.Object.Instantiate(customImage, customImage.transform.parent));
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}
	}
}
