using Godot;

public partial class Menu : PanelContainer
{
	PackedScene GAME_SCENE = (PackedScene) ResourceLoader.Load("res://scenes/game.tscn");

	void OnSinglePlayerButtonPressed()
	{
		Global.Instance.isSinglePlayer = true;
		GetTree().ChangeSceneToPacked(GAME_SCENE);
	}

	void OnMultiPlayerButtonPressed()
	{
		Global.Instance.isSinglePlayer = false;
		GetTree().ChangeSceneToPacked(GAME_SCENE);
	}

	void OnExitButtonPressed()
	{
		GetTree().Quit();
	}
}
