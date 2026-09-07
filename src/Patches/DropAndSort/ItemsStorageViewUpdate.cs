using MGSC;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace StorageSort.Patches.DropAndSort
{
    /// <summary>
    /// Handles the in raid "drop all" and sort of storage invnetory key presses.
    /// </summary>
    public class ItemsStorageViewUpdate : MonoBehaviour
    {
        public ItemsStorageView ItemsStorageView { get; set; }

        public void Update()
        {
            try
            {
                ItemStorage storage = ItemsStorageView?.Storage;

                if (!Input.anyKeyDown) return;

                InventoryScreen screen;

                screen = UI.GetActiveViews().OfType<InventoryScreen>().FirstOrDefault();

                //Mono doesn't like null forgiving operators
                if (screen == null || !screen.isActiveAndEnabled) return;

                if (Plugin.Config.IsRaidSortPressed())
                {
                    SortItems(storage);
                }
                else if (InputHelper.GetKeyDown(Plugin.Config.DropKey))
                {

                    DropAllItems(storage.Items);

                    //Sort the results.
                    SortItems(storage);

                    screen.Hide();
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex);
            }
        }

        /// <summary>
        /// Drops all of the items from the specified storage.
        /// </summary>
        /// <param name="storage"></param>
        public static void DropAllItems(List<BasePickupItem> items)
        {
            InventoryScreen screen = UI.Get<InventoryScreen>();

            for (int i = items.Count - 1; i >= 0; i--)
            {
                BasePickupItem item = items[i];

                screen.DragControllerDropOutsideCallback(item);
                screen.DragControllerInteractionCallback(InventoryInteractionType.DropOutside);
            }

            //Update the storage to examined since the user has already seen what was dropped.
            //  Otherwise there are "unexamined" floor piles all over the place.
            var dungeonGameMode = DungeonGameMode.Instance;

            ItemOnFloor floorStorage = dungeonGameMode.ItemsOnFloor.Get(dungeonGameMode.Creatures.Player.CreatureData.Position);
            floorStorage?.Storage.WasExamined = true;

            screen.DragControllerRefreshCallback();
        }

        private void SortItems(ItemStorage storage)
        {
            storage.SortWithExpandByTypeAndName(Bootstrap._state.Get<SpaceTime>());
            //Handles the refresh.
            ItemsStorageView.InitContent(storage);
        }
    }
}
