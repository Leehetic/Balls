using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Factories;
using Game.Systems;
using Testing;

public class BootsTrapper : MonoBehaviour
{
	[SerializeField] private SpritesRegistry regSpr;
	
	private MovRegistry regMov;
	private PlayersRegistry regPl;
	private ObjectsRegistry regObj;
	private CollidersRegistry regCol;
	
	private CollisionBuffer bufCol;
	
	private ObjectsFactory facObj;
	private AdditionalFunctions TestFuncs; //Функции для теста
	
	private MovementSystem sysMov;
	private PlayerInputSystem sysInp;
	private BounceSystem sysBounce;
	private CameraSystem sysCamera;
    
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
		TestFuncs = new(facObj);
		
		sysMov = new(regMov);
		sysInp = new(regPl);
		sysBounce = new(regCol, regMov, bufCol);
		sysCamera = new(regObj);
		
		Physics2D.simulationMode = SimulationMode2D.Script;
		
		int MainId = facObj.AddCircle(new Vector2(0, 0), 1.5f);
		facObj.AddCircle(new Vector2(-5, 0), 1.5f);
        //facObj.AddCircle(new Vector2(-5, 3), 1.5f);
		
<<<<<<< Updated upstream
		TestFuncs.CreateRectangleRoom(40, 40);

		
		facObj.SetV(1, new Vector2(6f, 8f));
		
		Controller tPlayer = regPl.Register();
		sysInp.Bind(0);
        tPlayer.Bind(MainId);
		sysCamera.BindCameraTo(MainId);
=======
		facPl.CreateHumanPlayer(new Vector2(-10, 0));
		facPl.CreateAIPlayer(new Vector2(10, 0));
		//facPl.CreateAIPlayer(new Vector2(0, 10));
		//facPl.CreateAIPlayer(new Vector2(0, -10));
		sysCamera.BindCameraTo(4);
>>>>>>> Stashed changes
    }

    // Update is called once per frame
    void FixedUpdate()
    {
		int Substeps = 8;
		float dt = Time.fixedDeltaTime;
		for(int i = 0; i < Substeps; i++)
		{
			sysInp.Tick();
			sysMov.Tick();
			Physics2D.Simulate(dt / (float)Substeps);
			sysBounce.Tick();
			sysCamera.Tick();
		}
		
    }
}
