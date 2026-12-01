using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.CustomProfile
{
	public class TemplateLayoutButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject nonTemplateImageObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage templateImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		public global::UnityEngine.UI.Button.ButtonClickedEvent OnSelected => button.onClick;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(string nameMessage, global::UnityEngine.Texture texture, bool isTemplateButton)
		{
			nonTemplateImageObj.SetActive(!isTemplateButton);
			templateImage.gameObject.SetActive(isTemplateButton);
			nameText.SetText(nameMessage);
			if (isTemplateButton && texture != null)
			{
				templateImage.texture = texture;
			}
		}
	}
}
