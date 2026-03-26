using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Primitives;
using Game.Systems;

namespace Game.Factories
{
	public class ObjectsFactory
	{
		private SpritesRegistry regSpr;
		
		private MovRegistry regMov;
		private ObjectsRegistry regObj;
		private CollidersRegistry regCol;
		
		private CollisionBuffer bufCol;
	
		public int AddCircle(Vector2 pos, float scale, float bounciness = 1f)
		{
			var tCircle = Factory2D.CreateCircle(pos, scale, regSpr.Get("Circle"));
			int id = regObj.Register(tCircle);
			regMov.Register(tCircle.AddComponent<Rigidbody2D>(), id);
			regCol.Register(tCircle.AddComponent<CircleCollider2D>(), id, 1f);
			tCircle.AddComponent<CollisionBridge2D>().Init(id, bufCol, regCol);

			return id;
		}
		
		public void SetV(int num, Vector2 V) => regMov.SetV(num, V); //test function
	
		public int AddRectangle(Vector2 pos, Vector2 scale, float bounciness = 0f)
		{
			var tRect = Factory2D.CreateRectangle(pos, scale, regSpr.Get("Rectangle"));
			int id = regObj.Register(tRect);
			var rb = tRect.AddComponent<Rigidbody2D>();
			rb.bodyType = RigidbodyType2D.Static;
			regMov.Register(rb, id);
			regCol.Register(tRect.AddComponent<BoxCollider2D>(), id, 0f);
			tRect.AddComponent<CollisionBridge2D>().Init(id, bufCol, regCol);
		
			return id;
		}
		
		public ObjectsFactory(MovRegistry regMov_, SpritesRegistry regSpr_, ObjectsRegistry regObj_, CollidersRegistry regCol_, CollisionBuffer bufCol_)
		{
			regSpr = regSpr_;
			
			regMov = regMov_;
			regObj = regObj_;
			regCol = regCol_;
			
			bufCol = bufCol_;
		}
	}
}