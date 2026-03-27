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
				var t = m.MI;
				m.Rb.AddForce(t.IntentDirection * t.DefaultForce);
				
				t.Clear();
			}
		}
		
		public MovementSystem(MovRegistry MR_)
		{
			MR = MR_;
		}
	}
}
