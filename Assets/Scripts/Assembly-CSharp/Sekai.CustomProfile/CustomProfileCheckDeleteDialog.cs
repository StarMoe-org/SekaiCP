using Sekai.UI;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public class CustomProfileCheckDeleteDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage previewImage;

		public void Setup(global::UnityEngine.Texture texture)
		{
			previewImage.texture = texture;
		}
	}
}
