using Assets.Scripts.Infrastructure.Foraging;
using Assets.Scripts.Infrastructure.StateMachine;
using Infrastructure.Interaction;
using System;
using UnityEngine;

public class FieldController : MonoBehaviour, IInteractable
{ 
    [SerializeField] private SeedSO plantedSeed;

    [SerializeField] private FieldBaseState currentState;

    [SerializeField] private float waterLevel;

    [SerializeField] private float growthProgress;

    [SerializeField] private float waterDrain = 0.02f;

    [SerializeField] private float waterAdd = 10f;

    [SerializeField] private Transform plantAnchor;

    private GameObject visual;
    private int stageIndex = -1;

    public float WaterMax = 100f;

    public bool IsWatering { get; set; } = false;

    public float WaterAdd => waterAdd;

    public SeedSO YourSeed;

    public InteractableType InteractableType => currentState.InteractionType;

    public SeedSO PlantedSeed 
    { 
        get => plantedSeed; 
        set => plantedSeed = value; 
    }

    public float WaterLevel 
    {
        get => waterLevel;
        set
        {
            waterLevel = SetWaterValue(value);
        }
    }

    public float GrowthProgress
    {
        get => growthProgress;
        set
        {
            growthProgress = SetGrowthValue(value);
        }
    }

    public string InteractionText 
    { 
        get => currentState.InteractionText; 
        set => currentState.InteractionText = value; 
    }

    public EmptyState EmptyState { get; private set; }
    public NeedsWaterState NeedsWaterState { get; private set; }
    public GrowingState GrowingState { get; private set; }
    public ReadyState ReadyState { get; private set; }

    [SerializeField] private string currentStateName;

    private void Start()
    {
        EmptyState = new(this);
        NeedsWaterState = new(this);
        GrowingState = new(this);
        ReadyState = new(this);

        currentState = EmptyState;
    }

    private void Update()
    {
        currentState?.Update();
        Drain();
        Watering();
    }

    private void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    public void ChangeState(FieldBaseState state)
    {
        currentState?.OnExit();
        
        currentState = state;

        currentState?.OnEnter();

        Debug.Log(currentState.GetType().ToString());
    }

    public void Interact(InteractionContext context)
    {
        currentState?.Interact();
    }

    public void InteractHold(InteractionContext context)
    {
        currentState?.InteractHold();
    }

    public void InteractHoldCancel()
    {
        currentState?.InteractHoldCancel();
    }

    public float GetInteractProgress()
    {
        return currentState.GetInteractProgress();
    }

    public Transform GetTransform() => transform;

    private float SetWaterValue(float moisture)
    {
        if(moisture >= WaterMax)
        {
            return WaterMax;
        }
        else if(moisture <= 0)
        {
            return 0;
        }
        else
        {
            return moisture;
        }
    }

    private float SetGrowthValue(float growth)
    {
        if (plantedSeed == null)
            return 0;

        if(growth >= plantedSeed.Plant.GrowTime)
        {
            return plantedSeed.Plant.GrowTime;
        }
        else if(growth <= 0)
        {
            return 0;
        }
        else
        {
            return growth;
        }
    }


    private void Drain()
    {
        if(!IsWatering)
        {
            WaterLevel -= Time.deltaTime * waterDrain;
        }
    }

    public void Watering()
    {
        if(IsWatering)
        {
            WaterLevel += (Time.deltaTime * waterAdd);
        }
    }

    public void UpdateVisual(float progress)
    {
        int index = PlantedSeed.Plant.GetStageIndex(progress);
        if (index == stageIndex) return;

        ClearVisual();
        stageIndex = index;
        visual = Instantiate(PlantedSeed.Plant.Stages[index].Prefab, plantAnchor);
    }

    public void ClearVisual()
    {
        if (visual != null) Destroy(visual);
        stageIndex = -1;
    }
}
