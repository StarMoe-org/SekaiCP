using TMPro;
using UnityEngine;

namespace Sekai.CustomProfile
{
	public interface ITextAccesable
	{
		global::TMPro.TextMeshProUGUI Text { get; set; }

		float MainThickness { get; set; }

		global::UnityEngine.Color MainColor { get; set; }

		float OutlineThickness { get; set; }

		global::UnityEngine.Color OutlineColor { get; set; }
	}
}
