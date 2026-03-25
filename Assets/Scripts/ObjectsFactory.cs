using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Primitives;
using Game.Systems;
using Box2D.Adapter;

namespace Game.Factories
{
	public class ObjectsFactory
	{
		private Box2DAdapter adapter;
		private SpritesRegistry regSpr;
		
		private MovRegistry regMov;
		private CollidersRegistry regCol;
		private ObjectsRegistry regObj;
		
		private CollisionBuffer bufCol;
	
		public int AddCircle(Vector2 pos, float scale, float bounciness = 1f)
		{
			var tCircle = Factory2D.CreateCircle(pos, scale, regSpr.Get("Circle"));
			int id = regObj.Register(tCircle);
			regMov.Register(adapter.CreateCircle(pos, scale / 2f), id);

			return id;
		}
		
		public void SetV(int num, Vector2 V) => regMov.SetV(num, V); //test function
	
		public int AddRectangle(Vector2 pos, Vector2 scale, float bounciness = 0f)
		{
			var tRect = Factory2D.CreateRectangle(pos, scale, regSpr.Get("Rectangle"));
			int id = regObj.Register(tRect);
			regMov.Register(adapter.CreateRectangle(pos, scale), id);
		
			return id;
		}
		
		public ObjectsFactory(MovRegistry regMov_, SpritesRegistry regSpr_, ObjectsRegistry regObj_, Box2DAdapter Adapter)
		{
			adapter = Adapter;
			
			regSpr = regSpr_;
			
			regMov = regMov_;
			regObj = regObj_;
		}
	}
}