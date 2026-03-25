using UnityEngine;
using Game.Primitives;

namespace Game.Factories
{
	public static class Factory2D
	{	
		public static Rectangle CreateRectangle(Vector2 pos, Vector2 scale, Sprite spr)
		{
			var tSquare = new Rectangle(spr);
			tSquare.transform.position = pos;
			tSquare.SpriteResize(scale);
			
			return tSquare;
		}
		
		public static Circle CreateCircle(Vector2 pos, float scale, Sprite spr)
		{
			var tCircle = new Circle(spr);
			tCircle.transform.position = pos;
			tCircle.SpriteResize(scale);
			
			return tCircle;
		}
		
	}
	
}

namespace Game.Primitives
{
	public class Shape
	{
		private GameObject shape;
		private SpriteRenderer sprRenderer;
		
		public Transform transform
		{
			get => shape.transform;
		}
		
		public Vector2 position
		{
			get => transform.position;
			set => transform.position = value;
		}
		
		public T AddComponent<T>() where T : Component => shape.AddComponent<T>();
		
		protected virtual void ShapeResize(Vector2 scale) => transform.localScale = scale;
		
		public Shape(string shape_, Sprite spr)
		{
			shape = new GameObject(shape_);
			sprRenderer = shape.AddComponent<SpriteRenderer>();
			sprRenderer.sprite = spr;
		}
	}
	
	public class Circle : Shape
	{
		public Circle(Sprite spr) : base("Circle", spr) {}
		
		public void SpriteResize(float scale) => ShapeResize(new Vector2(scale, scale));
	}
	
	public class Rectangle : Shape
	{
		public Rectangle(Sprite spr) : base("Rectangle", spr) {}
		
		public void SpriteResize(Vector2 scale) => ShapeResize(scale);
	}
}