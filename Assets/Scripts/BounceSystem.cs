using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
	public class BounceSystem
	{
		CollidersRegistry CR;
		MovRegistry MR;
		CollisionBuffer CB;
		
		public void Tick()
		{
			
			foreach(var t in CB.All())
			{
				float SelfBounciness = CR.Get(t.Self).bounciness;
				float OtherBounciness = CR.Get(t.Other).bounciness;
				
				if (SelfBounciness * OtherBounciness != 0) continue;
				
				Movable FirstBody;
				Movable SecondBody;
				
				if(SelfBounciness >= OtherBounciness)
				{
					FirstBody = MR.Get(t.Self);
					SecondBody = MR.Get(t.Other);
				}
				else
				{
					FirstBody = MR.Get(t.Other);
					SecondBody = MR.Get(t.Self);
				}
				
				Vector2 Normal = t.Normal;
				Vector2 RelativeVelocity = t.RelativeVelocity;
				
				float NormalVelocity = Vector2.Dot(RelativeVelocity, Normal);
				
				float VMax = FirstBody.InelasticSpeed;
				
				if (NormalVelocity >= VMax) FirstBody.linearVelocity -= (FirstBody.linearVelocity * Normal) * Normal;
			}
			
			CB.Clear();
		}
		
		public BounceSystem(CollidersRegistry CR_, MovRegistry MR_, CollisionBuffer CB_)
		{
			CR = CR_;
			MR = MR_;
			CB = CB_;
		}
	}
}
