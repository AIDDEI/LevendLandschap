using UnityEngine;
using System.Collections.Generic;

// Stores ecological weights that define how each marker type affects each animal species.
// Positive values indicate attraction, negative values indicate avoidance.
public static class AnimalWeightDatabase
{
    private static Dictionary<AnimalType, Dictionary<MarkerType, float>> weights = new Dictionary<AnimalType, Dictionary<MarkerType, float>>()
    {
        {
            AnimalType.DaubentonsBat, new Dictionary<MarkerType, float>()
            {
                { MarkerType.Pond, 3f },
                { MarkerType.MudArea, 3f },
                { MarkerType.Fountain, 3f },

                { MarkerType.InsectHotel, 2f },

                { MarkerType.Tree, 1f },
                { MarkerType.Bush, 1f },

                { MarkerType.HangoutSpot, -1f },
                { MarkerType.Bench, -1f },
                { MarkerType.Restaurant, -1f },
                { MarkerType.Playground, -1f },

                { MarkerType.BasketballCourt, -2f },
                { MarkerType.FootballField, -2f },

                { MarkerType.LampPost, -3f }
            }
        },

        {
            AnimalType.SmallTortoiseshell, new Dictionary<MarkerType, float>()
            {
                { MarkerType.FlowerBed, 3f },
                { MarkerType.Bush, 3f },

                { MarkerType.Tree, 2f },
                { MarkerType.InsectHotel, 2f },

                { MarkerType.Pond, 1f },
                { MarkerType.Log, 1f },

                { MarkerType.Bench, -1f },
                { MarkerType.LampPost, -1f },

                { MarkerType.Playground, -2f },
                { MarkerType.Restaurant, -2f },
                { MarkerType.BasketballCourt, -2f },
                { MarkerType.FootballField, -2f }
            }
        },

        {
            AnimalType.HouseSparrow, new Dictionary<MarkerType, float>()
            {
                { MarkerType.Bench, 2f },
                { MarkerType.PicnicTable, 2f },
                { MarkerType.Restaurant, 2f },
                { MarkerType.TrashBin, 2f },
                { MarkerType.Tree, 2f },
                { MarkerType.Bush, 2f },
                { MarkerType.BirdHouse, 2f },
                { MarkerType.SandArea, 2f },

                { MarkerType.LampPost, 1f },
                { MarkerType.Playground, 1f },

                { MarkerType.Pond, -1f },

                { MarkerType.BasketballCourt, -2f },
                { MarkerType.FootballField, -2f }
            }
        },

        {
            AnimalType.LongTailedTit, new Dictionary<MarkerType, float>()
            {
                { MarkerType.Tree, 3f },
                { MarkerType.Bush, 3f },
                { MarkerType.Log, 3f },
                { MarkerType.InsectHotel, 3f },

                { MarkerType.FlowerBed, 2f },

                { MarkerType.Pond, 1f },

                { MarkerType.LampPost, -1f },

                { MarkerType.Bench, -2f },
                { MarkerType.Playground, -2f },
                { MarkerType.Restaurant, -2f },
                { MarkerType.BasketballCourt, -2f },
                { MarkerType.FootballField, -2f }
            }
        },

        {
            AnimalType.Hedgehog, new Dictionary<MarkerType, float>()
            {
                { MarkerType.Bush, 3f },
                { MarkerType.Log, 3f },

                { MarkerType.Tree, 2f },
                { MarkerType.InsectHotel, 2f },
                { MarkerType.MudArea, 2f },
                { MarkerType.Pond, 2f },

                { MarkerType.FlowerBed, 1f },
                { MarkerType.SandArea, 1f },

                { MarkerType.BikeRack, -1f },
                { MarkerType.Fountain, -1f },

                { MarkerType.Bench, -3f },
                { MarkerType.PicnicTable, -3f },
                { MarkerType.Playground, -3f },
                { MarkerType.PublicToilet, -3f },
                { MarkerType.Restaurant, -3f },
                { MarkerType.BasketballCourt, -3f },
                { MarkerType.FootballField, -3f },
                { MarkerType.WatchTower, -3f },
                { MarkerType.HangoutSpot, -3f },
            }
        }
    };

    // Return the ecological weight of the given marker type for the given animal species,
    // or 0 if no weight is defined
    public static float GetWeight(AnimalType animal, MarkerType marker)
    {
        if (weights.TryGetValue(animal, out var dict))
        {
            if (dict.TryGetValue(marker, out float value))
            {
                return value;
            }
        }

        return 0f;
    }
}
