using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Town : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    private string townName;
    public string TownName { get { return townName; } set { townName = value; } }

    [SerializeField]
    private int[] warehouse = new int[16];
    public int[] Warehouse { get { return warehouse; } set { warehouse = value; } }

    [SerializeField]
    private int[] totalYieldThisTurn = new int[16]; //no. of all resource production this turn
    public int[] TotalYieldThisTurn { get { return totalYieldThisTurn; } set { totalYieldThisTurn = value; } }

    [SerializeField]
    private int crossNum; //no. of crosses produced in this turn
    public int CrossNum { get { return crossNum; } set { crossNum = value; } }

    [SerializeField]
    private int bellNum; //no. of bells produced in this turn
    public int BellNum { get { return bellNum; } set { bellNum = value; } }

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
    }

    public void AccumulateToWarehouse()
    {
        for (int i = 0; i < 16; i++)
        {
            warehouse[i] += totalYieldThisTurn[i];
        }

        ProcessInBuildings();
    }

    #region Building workers (processing)
    [Header("Building Workers")]
    [SerializeField]
    private List<LandUnit> buildingWorkers = new List<LandUnit>();

    [SerializeField]
    private List<int> buildingOfWorker = new List<int>();

    [SerializeField]
    private int[] processedLastTurn = new int[16];
    public int[] ProcessedLastTurn { get { return processedLastTurn; } }

    public List<LandUnit> GetBuildingWorkers(int building)
    {
        List<LandUnit> list = new List<LandUnit>();
        for (int i = 0; i < buildingWorkers.Count; i++)
        {
            if (buildingOfWorker[i] == building && buildingWorkers[i] != null)
                list.Add(buildingWorkers[i]);
        }
        return list;
    }

    public bool HasBuildingWorker(LandUnit unit, int building)
    {
        int i = buildingWorkers.IndexOf(unit);
        return i >= 0 && buildingOfWorker[i] == building;
    }

    public bool AddBuildingWorker(LandUnit unit, int building)
    {
        RemoveBuildingWorker(unit);
        if (GetBuildingWorkers(building).Count >= BuildingProduction.MaxWorkers)
            return false;

        buildingWorkers.Add(unit);
        buildingOfWorker.Add(building);
        return true;
    }

    public void RemoveBuildingWorker(LandUnit unit)
    {
        int i = buildingWorkers.IndexOf(unit);
        if (i < 0)
            return;
        buildingWorkers.RemoveAt(i);
        buildingOfWorker.RemoveAt(i);
    }

    // How much the building would make with the stock in the warehouse right now
    public int PlannedOutput(BuildingRecipe recipe, int stockAvailable)
    {
        int capacity = 0;
        foreach (LandUnit unit in GetBuildingWorkers(recipe.building))
            capacity += BuildingProduction.WorkerRate(unit, recipe);
        return Mathf.Min(capacity, stockAvailable);
    }

    // Raw goods in the warehouse are turned into finished goods by the workers in each building
    public void ProcessInBuildings()
    {
        processedLastTurn = new int[16];
        foreach (BuildingRecipe recipe in BuildingProduction.Recipes)
        {
            int made = PlannedOutput(recipe, warehouse[recipe.input]);
            if (made <= 0)
                continue;

            warehouse[recipe.input] -= made;
            warehouse[recipe.output] += made;
            processedLastTurn[recipe.output] += made;
        }
    }
    #endregion

    public void OnPointerClick(PointerEventData eventData)
    {
        //Debug.Log("Mouse Click");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (faction == gameManager.PlayerFaction)
                gameManager.SetupCurrentTown(this);
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (gameManager.CurUnit == null || gameManager.CurUnit.CurHex == null || !gameManager.PlayerTurn)
                return;
            //Debug.Log($"To Move Hex:{curHex.X}, {curHex.Y}");
            if (gameManager.CheckIfHexIsAdjacent(gameManager.CurUnit.CurHex, curHex))
            {
                if (faction == gameManager.PlayerFaction)//same side unit
                {
                    //Debug.Log("True");
                    gameManager.CurUnit.PrepareMoveToHex(curHex);
                }
                else//diff side unit
                {
                    //Debug.Log($"{gameMgr.CurUnit} Attacks {townName}");
                }
            }
        }
    }
}
