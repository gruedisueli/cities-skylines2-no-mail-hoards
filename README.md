# No-Mail-Hoards!

![logo](./Logo/no-mail-hoards.png)

Cities Skylines 2 has a number of longstanding bugs associated with the postal delivery system, as noted in forums, including on [Steam Community](https://steamcommunity.com/app/949230/discussions/0/634541622122523694/), and [Reddit](https://www.reddit.com/r/CitiesSkylines2/comments/17l78lw/what_happened_with_this_postsorting_facility_it/). There also are some mods that exist to help fix these issues, including [Magic Mail](https://mods.paradoxplaza.com/mods/125343/Windows). 

This mod is not intended as a replacement for Magic Mail. I have not tested the two together and cannot speak to their compatibility, but I have no reason to think they would not be compatible.

This mod targets a slightly different mechanic of the game than Magic Mail: storage facilities that hoard mail without doing anything with it. This mod prevents any building besides postal buildings from storing local mail, unsorted mail, and outgoing mail. It does not affect postal buildings. When you load a saved game, the mod examines all the prefabs in the game and for any building that stores mail and is not a postal facility, it removes these resources from the list of storable materials. 

Note: for existing saved games, after installing the mod, you will need to delete any existing storage buildings in the city and rebuild them to make their current mail hoards go away. You should only need to do this once. 

The action of this mod on saved games is reversible: once you remove the mod, any prefab that originally stored mail will revert to its default behavior. 
