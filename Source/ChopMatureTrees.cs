using RimWorld;
using Verse;

namespace ChopMatureTrees
{
  [StaticConstructorOnStartup]
  public class Designator_PlantsHarvestWoodMature : Designator_PlantsHarvestWood
  {
    static Designator_PlantsHarvestWoodMature()
    {
      // Log.Message("Heyyyy whassupppp");
    }
    public Designator_PlantsHarvestWoodMature()
    {
      defaultLabel = "Chop mature";
      defaultDesc = "Marks trees that are ready to harvest (99+ % grown) to be chopped.";
    }

    public override AcceptanceReport CanDesignateThing(Thing t)
    {
      AcceptanceReport base_result = base.CanDesignateThing(t);
      if (!base_result.Accepted)
      {
        return base_result;
      }
      Plant plant = (Plant)t;
      if (plant.Growth < 0.99)
      {
        return false;
      }
      if (t.HasThingCategory(ThingCategoryDefOf.Stumps))
      {
        return false;
      }
      return true;
    }
  }

}