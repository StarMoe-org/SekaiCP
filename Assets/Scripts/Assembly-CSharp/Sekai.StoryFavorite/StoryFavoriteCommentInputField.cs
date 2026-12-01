using Sekai.UI;

namespace Sekai.StoryFavorite
{
	public sealed class StoryFavoriteCommentInputField : global::Sekai.UI.CustomInputFieldTextMesh
	{
		public const int MAX_NEWLINE_COUNT = 50;

		private const float MAX_TEXT_AREA_HEIGHT = 1997f;

		public bool IsValidTextAreaHeight()
		{
			return m_TextComponent.preferredHeight <= 1997f;
		}
	}
}
