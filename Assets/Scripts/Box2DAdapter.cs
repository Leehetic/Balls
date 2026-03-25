using UnityEngine;
using System.Collections.Generic;
using Box2D.NET;

//Box2D C-Style API. Неактуально.

namespace Box2D.Adapter
{
public class Box2DAdapter
{
	private B2WorldId worldId;
	
	public Box2DAdapter()
	{
		B2WorldDef worldDef = B2Types.b2DefaultWorldDef();
		worldDef.enableContinuous = true;
		worldDef.gravity = new B2Vec2(0, 0);
		worldDef.hitEventThreshold = 0f;
		worldDef.restitutionThreshold = 0f;
		worldId = B2Worlds.b2CreateWorld(worldDef);
	}
	
	public B2ShapeId CreateCircle(Vector2 pos, float radius, bool isDynamic = true)
	{
		B2Vec2 tPos = new B2Vec2(pos.x, pos.y);
		var bodyDef = B2Types.b2DefaultBodyDef();
		bodyDef.type = B2BodyType.b2_dynamicBody;
		bodyDef.position = tPos;
		
		B2BodyId body = B2Bodies.b2CreateBody(worldId, bodyDef);
		
		var material = B2Types.b2DefaultSurfaceMaterial();
		material.friction = 0;
		material.restitution = 1f;
		
		var shapeDef = B2Types.b2DefaultShapeDef();
		shapeDef.density = 1f;
		shapeDef.material = material;
		
		var tCircle = new B2Circle();
		tCircle.radius = radius;
		tCircle.center = new B2Vec2(0, 0);
		
		var shape = B2Shapes.b2CreateCircleShape(body, shapeDef, tCircle);
		
		return shape;
		
	}
	
	public B2ShapeId CreateRectangle(Vector2 pos, Vector2 size, bool isDynamic = true)
	{
		B2Vec2 tPos = new B2Vec2(pos.x, pos.y);
		
		var bodyDef = B2Types.b2DefaultBodyDef();
		bodyDef.type = B2BodyType.b2_staticBody;
		bodyDef.position = tPos;
		
		
		B2BodyId body = B2Bodies.b2CreateBody(worldId, bodyDef);
		
		var material = B2Types.b2DefaultSurfaceMaterial();
		material.friction = 0;
		material.restitution = 0;
		
		var shapeDef = B2Types.b2DefaultShapeDef();
		shapeDef.density = 1f;
		shapeDef.material = material;
		
		B2Polygon tRectangle = B2Geometries.b2MakeBox(size.x / 2f, size.y / 2f);
		
		var shape = B2Shapes.b2CreatePolygonShape(body, shapeDef, tRectangle);
		
		return shape;
	}
	
	public static Vector2 GetVelocity(B2ShapeId id)
	{
		var tBodyId = B2Shapes.b2Shape_GetBody(id);
		B2Vec2 tVelocity = B2Bodies.b2Body_GetLinearVelocity(tBodyId);
		
		return new Vector2(tVelocity.X, tVelocity.Y);
	}
	
	public static void SetVelocity(Vector2 velocity, B2ShapeId id)
	{
		var tBodyId = B2Shapes.b2Shape_GetBody(id);
		B2Bodies.b2Body_SetLinearVelocity(tBodyId, new B2Vec2(velocity.x, velocity.y));
	}
	
	public static Vector2 GetPosition(B2ShapeId id)
	{
		var tBodyId = B2Shapes.b2Shape_GetBody(id);
		B2Vec2 tPosition = B2Bodies.b2Body_GetPosition(tBodyId);
		
		return new Vector2(tPosition.X, tPosition.Y);
	}
	
	public static void SetPosition(Vector2 pos, B2ShapeId id)
	{
		
	}
	
	public void Step(float dt) => B2Worlds.b2World_Step(worldId, dt, 1);
}
}