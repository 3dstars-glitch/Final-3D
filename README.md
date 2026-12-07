# GDIM 31 Final: 3D
## Devlogs
### Milestone 1


A technical problem that I had encountered while building the 3D final was the colliders not being set properly on my collectible objects and having them fall through the terrain object upon starting of the game. I fixed it by having two collider objects, one handled the collidision properties, IE not falling through the floor and another that handled the katamari trigger objects as a trigger itself. This is seen within the Katamari code checking for a trigger that the collectable script now has on the attached object.


### Milestone 2

A technical problem that I had encountered while building the 3D final was the objects with npc coding on them were not finding the gamecontroller and crashing the game alltogther. I fixed it by just having all collectibles have the gamecontroller all ready set onto the correct one which fixed the crashing alltogther. And a addition from last milestone's problems, I fixed it and fixed the detection on the obstacles using a mesh collider which prevents the objects from getting stuck ontop of the obstacles.


## Playtesting Reports
### Milestone 1
#### Report 1

Playtest Results, the game runs great but the animations don't play and the player tends to spin after game end but everything else looks great.

#### Report 2

sorry for the late report as well, the game runs really great but the scoreboard doesn't show correct information if you kicked the same object over and over.


### Milestone 2
#### Report 1
It runs great, and everything seems to work flawlessly.

#### Report 2
The game runs great, but has a few problems in both how the items drop and the inputs only allowing you to go forwards and not horizontal at the same time and vice versa for the horizontal and vertical inputs as well. Another thing that occur was the item drops not working properly and the ball freaking out after losing all items and running into something again.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)