using UnityEngine;

namespace Sekai.CustomProfile
{
	public class ViewerPageDot : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject activeObj;

		public bool Active
		{
			get
			{
				return activeObj.activeSelf;
			}
			set
			{
				activeObj.SetActive(value);
			}
		}
	}
}
