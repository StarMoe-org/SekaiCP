namespace Sekai.CustomProfile
{
	public class TextScaleAndRotationCommand : EditCommandBase
	{
		private readonly RotationCommand rotationCommand;

		private readonly TextScaleCommand scaleCommand;

		public TextScaleAndRotationCommand(TextContentView text, float prevFontSize)
		{
			rotationCommand = new RotationCommand(text);
			scaleCommand = new TextScaleCommand(text, prevFontSize);
		}

		public override void Execute()
		{
			rotationCommand.Execute();
			scaleCommand.Execute();
		}

		public override void Undo()
		{
			rotationCommand.Undo();
			scaleCommand.Undo();
		}

		public override void Redo()
		{
			rotationCommand.Redo();
			scaleCommand.Redo();
		}

		public override void Dispose()
		{
			rotationCommand.Dispose();
			scaleCommand.Dispose();
		}
	}
}
