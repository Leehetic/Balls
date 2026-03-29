using UnityEngine;
using Game.Registries;
using System.Collections.Generic;

namespace Game.Systems
{
	public class InputSystem
	{
		private InputSystemsRegistry ISR;
		
		public void Tick(float dt)
		{
			foreach(var t in ISR.All()) t.Value.Tick(dt);
		}
		
		public InputSystem(InputSystemsRegistry ISR_)
		{
			ISR = ISR_;
		}
	}
	
	
	////////////////////////////////////////////////////////////////
	
	public abstract class InputBase
	{
		protected PlayersRegistry PR;
		protected int bindedController;
		protected Vector2 dir;
		
		public abstract void Tick(float dt);
		public abstract Vector2 GetInput();
		public void Bind(int num) => bindedController = num;
	}
	
	
	
	
	///////////////////////////////////////////////////////////////
	
	public class PlayerInputSystem: InputBase
	{
		public override void Tick(float dt)
		{
			PR.Get(bindedController).SetIntent(GetInput());
		}
		
		public override Vector2 GetInput()
		{
			float x = Input.GetAxisRaw("Horizontal");
			float y = Input.GetAxisRaw("Vertical");
			
			dir.x = x;
			dir.y = y;
			
			if (dir.sqrMagnitude > 1f) dir.Normalize();
			
			return dir;
		}
		
		public PlayerInputSystem(PlayersRegistry PR_)
		{
			PR = PR_;
		}
	}
	
	
	/////////////////////////////////////////////////////////////////////
	
	
	public class ArtificialInputSystem : InputBase
{
	private float timer = 0;
	private float endTimer;
	
	public override void Tick(float dt)
	{
		timer += dt;
		if(timer >= endTimer)
		{
			timer = 0;
			endTimer = (float)(Random.Range(0, 10000)) / 100f;
			Debug.Log($"{bindedController} hunts for {ChoosePlayer()}");
		}
	}
	
	public int ChoosePlayer()
	{
		var players = PR.All();
		List<int> ids = new(players.Keys);
		
		int randomId = Random.Range(0, ids.Count);
		
		return ids[randomId];
	}
	
	public ArtificialInputSystem(PlayersRegistry PR_)
	{
		PR = PR_;
		endTimer = Random.Range(0, 10000) / 100f;
	}
	
	public override Vector2 GetInput()
	{
		return Vector2.zero;
	}
}
}
