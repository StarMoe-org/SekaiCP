namespace Sekai.CustomProfile
{
	public class TextScaleCommand : EditCommandBase
	{
		private readonly TextContentView text;

		private readonly float prevFontSize;

		private readonly float newFontSize;

		public TextScaleCommand(TextContentView text, float prevFontSize)
		{
			this.text = text;
			this.prevFontSize = prevFontSize;
			newFontSize = text.FontSize;
		}

		public override void Execute()
		{
			text.FontSize = newFontSize;
		}

		public override void Undo()
		{
			text.FontSize = prevFontSize;
		}

		public override void Redo()
		{
			text.FontSize = newFontSize;
		}

		public override void Dispose()
		{
		}
	}
}
