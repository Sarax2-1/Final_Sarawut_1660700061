using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// A building image in the Town Panel. Colonists dropped here work in the building and,
// each new turn, turn raw goods from the warehouse into finished goods (see BuildingProduction).
// Slots are added at runtime to the 16 building images, so nothing needs to be set up in the scene.
public class BuildingSlot : MonoBehaviour, IDropHandler
{
    private static readonly List<BuildingSlot> allSlots = new List<BuildingSlot>();

    private int index;
    public int Index { get { return index; } }

    private BuildingRecipe recipe;
    public BuildingRecipe Recipe { get { return recipe; } }

    private Transform laborParent;
    public Transform LaborParent { get { return laborParent; } }

    private TMP_Text label;

    public static List<BuildingSlot> Setup(Transform buildingPanel, TMP_FontAsset font)
    {
        allSlots.RemoveAll(s => s == null);
        if (allSlots.Count > 0 || buildingPanel == null)
            return allSlots;

        foreach (Transform child in buildingPanel)
        {
            // building objects are named "01_Armory" ... "16_CustomHouse"
            if (child.name.Length < 3 || !int.TryParse(child.name.Substring(0, 2), out int number))
                continue;

            BuildingRecipe recipe = BuildingProduction.ForBuilding(number - 1);
            if (recipe == null)
                continue;

            BuildingSlot slot = child.gameObject.AddComponent<BuildingSlot>();
            slot.Init(number - 1, recipe, font);
            allSlots.Add(slot);
        }
        return allSlots;
    }

    private void Init(int index, BuildingRecipe recipe, TMP_FontAsset font)
    {
        this.index = index;
        this.recipe = recipe;

        Image image = GetComponent<Image>();
        if (image != null)
            image.raycastTarget = true; // needed to receive drops

        // Workers line up along the bottom of the building
        GameObject laborObj = new GameObject("Workers", typeof(RectTransform));
        RectTransform laborRt = laborObj.GetComponent<RectTransform>();
        laborRt.SetParent(transform, false);
        laborRt.anchorMin = new Vector2(0f, 0f);
        laborRt.anchorMax = new Vector2(1f, 0f);
        laborRt.pivot = new Vector2(0.5f, 0f);
        laborRt.anchoredPosition = Vector2.zero;
        laborRt.sizeDelta = new Vector2(0f, 64f);
        HorizontalLayoutGroup layout = laborObj.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.LowerCenter;
        layout.spacing = -10f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        laborParent = laborRt;

        // "Sugar > Rum +6" along the top
        GameObject labelObj = new GameObject("ProcessLabel", typeof(RectTransform));
        RectTransform labelRt = labelObj.GetComponent<RectTransform>();
        labelRt.SetParent(transform, false);
        labelRt.anchorMin = new Vector2(0f, 1f);
        labelRt.anchorMax = new Vector2(1f, 1f);
        labelRt.pivot = new Vector2(0.5f, 1f);
        labelRt.anchoredPosition = Vector2.zero;
        labelRt.sizeDelta = new Vector2(0f, 26f);
        TextMeshProUGUI text = labelObj.AddComponent<TextMeshProUGUI>();
        if (font != null)
            text.font = font;
        text.fontSize = 18f;
        text.enableAutoSizing = true;
        text.fontSizeMin = 10f;
        text.fontSizeMax = 18f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.9f, 0.62f);
        text.outlineWidth = 0.25f;
        text.outlineColor = new Color32(40, 22, 10, 255);
        text.raycastTarget = false;
        label = text;
    }

    public void OnDrop(PointerEventData eventData)
    {
        Town town = GameManager.instance.CurTown;
        if (town == null || eventData.pointerDrag == null)
            return;

        UnitDrag unitDrag = eventData.pointerDrag.GetComponent<UnitDrag>();
        if (unitDrag == null || unitDrag.LandUnit == null)
            return;

        LandUnit unit = unitDrag.LandUnit;
        if (!town.HasBuildingWorker(unit, index) && town.GetBuildingWorkers(index).Count >= BuildingProduction.MaxWorkers)
            return; // building is full

        unitDrag.QuitOldTerrainSlot(); // leaves the field or the old building
        town.AddBuildingWorker(unit, index);

        unitDrag.IconParent = laborParent;
        unitDrag.transform.SetParent(laborParent, false);

        // Same status as field workers, so they stay hidden on the map like the others
        unit.UnitStatus = UnitStatus.WorkInField;

        RefreshAll();
    }

    public void Refresh(Town town)
    {
        if (label == null)
            return;

        ProductData[] products = GameManager.instance.ProductData;
        string from = products[recipe.input].productName;
        string to = products[recipe.output].productName;
        int workers = town != null ? town.GetBuildingWorkers(index).Count : 0;

        if (workers == 0)
        {
            label.text = $"{from} > {to}";
            label.alpha = 0.75f;
        }
        else
        {
            int planned = town.PlannedOutput(recipe, town.Warehouse[recipe.input]);
            label.text = $"{from} > {to}  +{planned}";
            label.alpha = 1f;
        }
    }

    public static void RefreshAll()
    {
        Town town = GameManager.instance != null ? GameManager.instance.CurTown : null;
        foreach (BuildingSlot slot in allSlots)
        {
            if (slot != null)
                slot.Refresh(town);
        }
    }
}
