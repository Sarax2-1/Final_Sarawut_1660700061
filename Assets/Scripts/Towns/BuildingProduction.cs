// Processing recipes for the town buildings (building index = number in the building's name - 1)
public class BuildingRecipe
{
    public int building;
    public int input;
    public int output;
    public LandUnitType expert;

    public BuildingRecipe(int building, int input, int output, LandUnitType expert)
    {
        this.building = building;
        this.input = input;
        this.output = output;
        this.expert = expert;
    }
}

public static class BuildingProduction
{
    public const int MaxWorkers = 3;
    public const int BaseRate = 3; // goods one worker processes per turn; experts do double

    // Order matters: Blacksmith makes Tools before the Armory turns Tools into Muskets
    public static readonly BuildingRecipe[] Recipes =
    {
        new BuildingRecipe(7, 1, 9, LandUnitType.RumDistillers),   // Distillery: Sugar -> Rum
        new BuildingRecipe(10, 2, 10, LandUnitType.Tobacconists),  // Tobacconist: Tobacco -> Cigar
        new BuildingRecipe(13, 3, 11, LandUnitType.CottonWeavers), // Weaver: Cotton -> Cloth
        new BuildingRecipe(5, 4, 12, LandUnitType.FurTraders),     // Fur Trader: Furs -> Coat
        new BuildingRecipe(1, 6, 14, LandUnitType.Blacksmiths),    // Blacksmith: Iron Ores -> Tools
        new BuildingRecipe(0, 14, 15, LandUnitType.Gunsmiths),     // Armory: Tools -> Muskets
    };

    public static BuildingRecipe ForBuilding(int building)
    {
        foreach (BuildingRecipe r in Recipes)
        {
            if (r.building == building)
                return r;
        }
        return null;
    }

    public static int WorkerRate(LandUnit unit, BuildingRecipe recipe)
    {
        if (unit == null || recipe == null)
            return 0;
        return unit.LandUnitType == recipe.expert ? BaseRate * 2 : BaseRate;
    }
}
