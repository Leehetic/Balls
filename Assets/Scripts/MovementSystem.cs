using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
	public class MovementSystem
	{
		private MovRegistry MR;
		
		public void Tick()
		{
			foreach (Movable m in MR.All())
			{
				Vector2 IntentForce = m.DrainForce();
				
				m.AddForce(IntentForce);
			}
		}
		
		public MovementSystem(MovRegistry MR_)
		{
			MR = MR_;
		}
	}
}
