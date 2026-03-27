using UnityEngine;
using Game.Factories;

namespace Testing
{
public class AdditionalFunctions
{
	private ObjectsFactory OF;
    
	public void CreateRectangleRoom(float XLength, float YLength)
	{
		OF.AddRectangle(new Vector2(-XLength / 2f, 0), new Vector2(1, YLength));
		OF.AddRectangle(new Vector2(XLength / 2f, 0), new Vector2(1, YLength));
		OF.AddRectangle(new Vector2(0, -YLength / 2f), new Vector2(XLength, 1));
		OF.AddRectangle(new Vector2(0, YLength / 2f), new Vector2(XLength, 1));
	}
	
	public AdditionalFunctions(ObjectsFactory OF_)
	{
		OF = OF_;
	}
}
}