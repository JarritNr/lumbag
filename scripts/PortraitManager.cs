using Godot;
using Godot.Collections;

public partial class PortraitManager : Control
{
	private TextureRect portrait;
	[Export] public Texture2D current_portrait_texture;


	public override void _Ready()
	{
		portrait = GetNode<TextureRect>("PortraitTexture");
	}

	public void UpdatePortrait(string characterName, Array<string> tags)
	{
		if (current_portrait_texture != null) portrait.Texture = current_portrait_texture;
		GD.Print(characterName + ": " + tags);

		if(ArrayContainsString(tags, "entrance")){
			LoadTexture(characterName);
		}
		if(ArrayContainsString(tags, "neutral")){
			ChangeMood("neutral");
		}
		if(ArrayContainsString(tags, "hide")){
			HideTexture();
		}
		if(ArrayContainsString(tags, "show")){
			ShowTexture();
		}
	}

	private void LoadTexture(string name){
		var portraitPath = $"res://assets/ui/portraits/{name.ToLowerInvariant()}.png";
			current_portrait_texture = ResourceLoader.Load<Texture2D>(portraitPath);
			if (current_portrait_texture == null)
			{
				GD.PushError($"Portrait texture not found: {portraitPath}");
				return;
			}
			ShowTexture();
	}
	private void ShowTexture(){
		if(current_portrait_texture != null) portrait.Texture = current_portrait_texture;
	}

	private void HideTexture(){
		GD.Print("Hide wurde erkannt");
		portrait.Texture = null;
	}

	private void ChangeMood(string mood){
		if (current_portrait_texture == null){
			GD.Print("keine Textur geladen");
			return;
		}
		//todo: sets a specific area based on the mood
		GD.Print("mood has been changed to " + mood);
	}


	private bool ArrayContainsString(Array<string> a, string name)
	{
		for (int i = 0; i < a.Count; i++){
			if (a[i] == name) return true;
		}
		return false;
	}
}
