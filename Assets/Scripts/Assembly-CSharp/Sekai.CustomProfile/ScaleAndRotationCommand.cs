namespace Sekai.CustomProfile
{
	public class ScaleAndRotationCommand : EditCommandBase
	{
		private readonly RotationCommand rotationCommand;

		private readonly ScaleCommand scaleCommand;

		public ScaleAndRotationCommand(IContentAccesable accesable)
		{
			rotationCommand = new RotationCommand(accesable);
			scaleCommand = new ScaleCommand(accesable);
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
