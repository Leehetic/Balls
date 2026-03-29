using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
public class CameraSystem
{
	private ObjectsRegistry OR;
	private int BindedObject = -1;
	private Camera camera;
	
    public CameraSystem(ObjectsRegistry OR_)
	{
		GameObject cam = new GameObject("Main Camera");
		camera = cam.AddComponent<Camera>();
		camera.orthographic = true;
		camera.transform.position = new Vector3(0, 0, -200);
		
		OR = OR_;
	}
	
	public void BindCameraTo(int num)
	{
		BindedObject = num;
	}
	
	public void Tick()
	{
		Vector2 BindedPosition = OR.Get(BindedObject).position;
		if (BindedObject >= 0) camera.transform.position = new Vector3(BindedPosition.x, BindedPosition.y, -10);
		//Debug.Log(BindedPosition);
	}
}
}