using UnityEngine;
using Game.Registries;
<<<<<<< Updated upstream
=======
using System.Collections.Generic;
using System;
>>>>>>> Stashed changes

namespace Game.Systems
{
	public class PlayerInputSystem
	{
		private PlayersRegistry PR;
		private int bindedController;
		private Vector2 dir = new();
		
		public void Tick()
		{
			PR.Get(bindedController).ControlledMovable.SetIntent(GetInput());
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
<<<<<<< Updated upstream
=======
	
	
	/////////////////////////////////////////////////////////////////////
	
	
	public class ArtificialInputSystem : InputBase
{
	private float timer = 0;
	private float endTimer;
	private int ChoosenPlayer;
	private delegate float tempFunction(float t, Vector2 r, Vector2 w, float a);
	
	public override void Tick(float dt)
	{
		timer += dt;
		if(timer >= endTimer)
		{
			timer = 0;
			endTimer = (float)(UnityEngine.Random.Range(0, 10000)) / 100f;
			ChoosenPlayer = ChoosePlayer();
		}
		PR.Get(bindedController).ControlledMovable.SetIntent(GetInput());
	}
	
	public int ChoosePlayer()
	{
		var players = PR.All();
		List<int> ids = new(players.Keys);
		ids.Remove(bindedController);
		
		int randomId = UnityEngine.Random.Range(0, ids.Count - 1);
		
		return ids[randomId];
	}
	
	public ArtificialInputSystem(PlayersRegistry PR_)
	{
		PR = PR_;
		endTimer = (float)UnityEngine.Random.Range(1000, 5000) / 100f;
		ChoosenPlayer = ChoosePlayer();
	}
	
	public override Vector2 GetInput()
	{
		Movable Self = PR.Get(bindedController).ControlledMovable;
		Movable Enemy = PR.Get(ChoosenPlayer).ControlledMovable;
		
		Vector2 SelfPosition = Self.position;
		Vector2 EnemyPosition = Enemy.position;
		
		Vector2 SelfVelocity = Self.linearVelocity;
		Vector2 EnemyVelocity = Enemy.linearVelocity;
		
		float SelfAcceleration = Self.MI.DefaultForce * Self.InvMass;
		
		PlayerSmartTargetStrategy(SelfPosition, EnemyPosition, SelfVelocity, EnemyVelocity, SelfAcceleration);
		//PlayerTargetStrategy(SelfPosition, EnemyPosition);
		
		return dir;
	}
	
	public void PlayerSmartTargetStrategy(Vector2 SelfPosition, Vector2 EnemyPosition, Vector2 SelfVelocity, Vector2 EnemyVelocity, float SelfAcceleration) //Я клянусь - лучше у нейронки спроси, что это за функция
	{
		Vector2 r = EnemyPosition - SelfPosition;
		Vector2 w = EnemyVelocity - SelfVelocity;
		float a = SelfAcceleration;
		
		Func<float, float> Equation = t => (r + w * t).magnitude - 1f / 2f * a * t * t;
		Func<float, float> EquationDerivative = t => Vector2.Dot(r + w * t, w) / (r + w * t).magnitude - a * t;
		
		float t0 = FindBestStartT(Equation, 0);
		
		float Tmin = SolveNewtonMethod(Equation, EquationDerivative, t0);
		
		Vector2 q = r + w * Tmin;
		Vector2 n = q.normalized;
		
		dir = n;
	}
	
	public void PlayerTargetStrategy(Vector2 SelfPosition, Vector2 EnemyPosition)
	{
		dir = (EnemyPosition - SelfPosition).normalized;
	}
	
	private float FindBestStartT(Func<float, float> f, float t0, float step = 0.5f)
	{
		float BestTime;
		
		for(BestTime = t0; f(BestTime) > 0; BestTime += step);
		
		return BestTime;
	}
	
	private float SolveNewtonMethod(Func<float, float> f, Func<float, float> Df, float t0, int stepnum = 3) //Решает уравнение итерационным методом Ньютона
	{
		float tOld = t0;
		float tNew = 0;
		
		for(int i = 0; i < stepnum; i++)
		{
			tNew = tOld - f(tOld) / Df(tOld);
			tOld = tNew;
		}
		
		return tNew;
	}
}
>>>>>>> Stashed changes
}
