using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Factories;
using Game.Systems;
using Box2D.Adapter;

public class BootsTrapper : MonoBehaviour
{
	private Box2DAdapter adapter;
	
	
	[SerializeField] private SpritesRegistry regSpr;
	
	private MovRegistry regMov;
	private PlayersRegistry regPl;
	private ObjectsRegistry regObj;
	
	private ObjectsFactory facObj;
	
	private MovementSystem sysMov;
	private PlayerInputSystem sysInp;
	private BounceSystem sysBounce;
	private RendererSystem sysRenderer;
    
	// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
		adapter = new();
		
		regSpr.Init();
		
		
		regMov = new();
		regObj = new();
		regPl = new(regMov);
		
		facObj = new(regMov, regSpr, regObj, adapter);
		
		sysMov = new(regMov, adapter);
		sysInp = new(regPl);
		sysRenderer = new(regMov, regObj);
		//sysBounce = new(regCol, regMov, bufCol);
		
		
		
		CreateCamera();
		
		Controller tPlayer = regPl.Register();
		sysInp.Bind(0);
        tPlayer.Bind(facObj.AddCircle(new Vector2(0, 0), 1.5f));
        
		//facObj.SetV(0, new Vector2(3f, 4f));
		
		
		facObj.AddCircle(new Vector2(-5, 0), 1.5f);
        //facObj.AddCircle(new Vector2(-5, 3), 1.5f);
		facObj.AddRectangle(new Vector2(-9, 0), new Vector2(1, 10));
		facObj.AddRectangle(new Vector2(9, 0), new Vector2(1, 10));
		facObj.AddRectangle(new Vector2(0, -5), new Vector2(17, 1));
		facObj.AddRectangle(new Vector2(0, 5), new Vector2(17, 1));
		
		//facObj.SetV(0, new Vector2(3f, 4f));
		facObj.SetV(1, new Vector2(6f, 8f));
		//facObj.SetV(2, new Vector2(5f, 4f));
		
		
		
    }
	
	void CreateCamera()
	{
		GameObject cam = new GameObject("Main Camera");
		Camera camera = cam.AddComponent<Camera>();
		camera.orthographic = true;
		cam.transform.position = new Vector3(0, 0, -10);
	}

    // Update is called once per frame
    void FixedUpdate()
    {
		float dt = Time.fixedDeltaTime;
		sysMov.Tick(dt);
		sysRenderer.Tick();
		
		sysInp.Tick();
		//sysBounce.Tick();
		
    }
}
