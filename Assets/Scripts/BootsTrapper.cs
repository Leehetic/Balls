using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Factories;
using Game.Systems;

public class BootsTrapper : MonoBehaviour
{
	[SerializeField] private SpritesRegistry regSpr;
	
	private MovRegistry regMov;
	private PlayersRegistry regPl;
	private ObjectsRegistry regObj;
	private CollidersRegistry regCol;
	
	private CollisionBuffer bufCol;
	
	private ObjectsFactory facObj;
	
	private MovementSystem sysMov;
	private PlayerInputSystem sysInp;
	private BounceSystem sysBounce;
    
	// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
		regSpr.Init();
		
		regCol = new();
		regMov = new();
		regObj = new();
		regPl = new(regMov);
		
		bufCol = new();
		
		facObj = new(regMov, regSpr, regObj, regCol, bufCol);
		
		sysMov = new(regMov);
		sysInp = new(regPl);
		sysBounce = new(regCol, regMov, bufCol);
		
		CreateCamera();
		
		Controller tPlayer = regPl.Register();
		sysInp.Bind(0);
        tPlayer.Bind(facObj.AddCircle(new Vector2(0, 0), 1.5f));		
		
		facObj.AddCircle(new Vector2(-5, 0), 1.5f);
        //facObj.AddCircle(new Vector2(-5, 3), 1.5f);
		facObj.AddRectangle(new Vector2(-9, 0), new Vector2(1, 10));
		facObj.AddRectangle(new Vector2(9, 0), new Vector2(1, 10));
		facObj.AddRectangle(new Vector2(0, -5), new Vector2(17, 1));
		facObj.AddRectangle(new Vector2(0, 5), new Vector2(17, 1));
		
		facObj.SetV(1, new Vector2(6f, 8f));
		
		
		Physics2D.simulationMode = SimulationMode2D.Script;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
		float dt = Time.fixedDeltaTime;
		for(int i = 0; i < 8; i++)
		{
			sysInp.Tick();
			sysMov.Tick();
			Physics2D.Simulate(dt / 8f);
			sysBounce.Tick();
		}
		
    }
	
	void CreateCamera()
	{
		GameObject cam = new GameObject("Main Camera");
		Camera camera = cam.AddComponent<Camera>();
		camera.orthographic = true;
		cam.transform.position = new Vector3(0, 0, -10);
	}
}
