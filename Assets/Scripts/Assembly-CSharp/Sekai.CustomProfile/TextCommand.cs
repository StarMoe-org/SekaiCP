namespace Sekai.CustomProfile
{
	public class TextCommand : EditCommandBase
	{
		private readonly TextContentView textContent;

		private readonly GenerateTextData prevTextData;

		private readonly GenerateTextData newTextData;

		public TextCommand(TextContentView textContent, GenerateTextData prevTextData)
		{
			this.textContent = textContent;
			this.prevTextData = prevTextData;
			newTextData = new GenerateTextData(this.textContent);
		}

		public TextCommand(TextContentView textContent, GenerateTextData prevTextData, GenerateTextData newTextData)
		{
			this.textContent = textContent;
			this.prevTextData = prevTextData;
			this.newTextData = newTextData;
		}

		public override void Execute()
		{
		}

		public override void Undo()
		{
			textContent.Refresh(prevTextData);
		}

		public override void Redo()
		{
			textContent.Refresh(newTextData);
		}

		public override void Dispose()
		{
		}
	}
}
