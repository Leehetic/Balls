using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
	public class PlayerInputSystem
	{
		private PlayersRegistry PR;
		private int bindedController;
		private Vector2 dir = new();
		
		public void Tick()
		{
			PR.Get(bindedController).SetIntent(GetInput());
		}
		
		public Vector2 GetInput()
		{
			float x = Input.GetAxisRaw("Horizontal");
			float y = Input.GetAxisRaw("Vertical");
			
			dir.x = x;
			dir.y = y;
			
			if (dir.sqrMagnitude > 1f) dir.Normalize();
			
			return dir;
		}
		
		public void Bind(int num) => bindedController = num;
		
		public PlayerInputSystem(PlayersRegistry PR_)
		{
			PR = PR_;
		}
	}
}
