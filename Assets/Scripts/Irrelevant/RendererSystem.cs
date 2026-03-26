using UnityEngine;
using Game.Registries;

//Box2D C-Style API. Неактуально.

namespace Game.Systems
{
public class RendererSystem
{
	private MovRegistry MR;
	private ObjectsRegistry OR;
	
    public RendererSystem(MovRegistry MR_, ObjectsRegistry OR_)
	{
		MR = MR_;
		OR = OR_;
	}
	
	public void Tick()
	{
		foreach(var t in OR.All())
		{
			t.Value.position = MR.Get(t.Key).position;
		}
	}
}
}