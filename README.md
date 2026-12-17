# Get Out

## Team Members

Elise Li: eliseli0926

Sophia Cho: scho324

## Game Summary

An eerie third-person horror puzzle game where the player wakes up alone in a decaying manor with no memory of how they got there. To escape alive, they must explore room by room, collect items, and use them to unlock the house's mechanisms. Along the way, they piece together notes left behind by previous "guests" and avoid the house's caretaker, who wanders the halls.

## Genres

- puzzle
- horror

## Story

The manor's owner "collects" visitors: people who come to the house are drugged and locked in a room, and none have ever left. The owner enjoys watching people attempt to escape. The player is the newest guest. Each previous captive tried to escape and left behind notes, scratched symbols, and half-finished attempts.

## Inspiration

### Where Winds Meet

Where Winds Meet is a wuxia open-world game, played in the third person POV. The main inspirations from this game are the puzzles in the dungeons, as well as puzzles that some chests/treasures are locked behind. Screenshots of a dungeon layout (for how the atmosphere of
our game may look) and a puzzle lock (as an example of the kinds of puzzles we were originally interested in) are provided. As the kinds of puzzles in this game are currently out-of-scope, we mainly focus on the third person POV and darker atmosphere/lighting as our inspirations.
<img width="2360" height="1538" alt="WWM_dungeon" src="https://github.com/user-attachments/assets/c2982cfa-ed27-476a-803f-c2079d7380e4" />
<img width="1338" height="1459" alt="WWM_puzzle" src="https://github.com/user-attachments/assets/7cc2eda4-e35e-4682-a28b-2ddabf801f8d" />

### Little Nightmares

Little Nightmares is a horror puzzle game played in a 2.5D fixed camera side scroll perspective. We plan to take inspirations from its player movement and interactions with items/the environment, simple puzzles, and successful artistic choice for creating an immersive horror gameplay experience.
<img width="750" height="420" alt="image" src="https://github.com/user-attachments/assets/864fb21f-ce06-4ccb-a804-61c6a4ebc866" />
<img width="1000" height="563" alt="image" src="https://github.com/user-attachments/assets/ad0451f0-823f-40b0-95f5-ec7a571791b0" />

## Gameplay

- **Camera:** Third person, dynamic. The camera follows behind the player and the player rotates it around the character with the mouse.
- **Movement:** Simple directional movement (WASD) and jumping (Space). We might also add crouching and climbing.
- **Core puzzle mechanic** The player picks up an item and uses it on a matching object in the world:
  - key → locked door
  - fuse → fuse box (turns on the lights / powers an elevator)
  - torn page → diary (reveals a code or symbol needed elsewhere)
- **Story progression:** The player finds notes from previous guests that explain the house and hint at puzzle solutions.
- **Enemy:** The caretaker uses simple AI for now. It walks a predetermined path between waypoints, and if the player gets close enough it chases them in a straight line. Being caught sends the player back to the last checkpoint.
- **Checkpoints:** The game saves a checkpoint each time the player enters a new room, so getting caught does not restart the whole game.

## Development Plan

### Project Checkpoint 1-2: Basic Mechanics and Scripting (Ch 5-9)

- ~~Implement player view and movement~~
- ~~Item pickup and interaction~~
- ~~Puzzle prototype and mechanics for at least one puzzle, depending on how many puzzle types we choose to implement~~
- ~~Basic setting of the initial room the player wakes up in (e.g. furniture, decorations etc.)~~
- _Changes from feedback:_ We decided on "collect and use" to be our basic puzzle mechanic, chose a third-person dynamic camera, and decided on room-based checkpoints instead of a one-shot run.

#### Additions

- We added a basic UI for checking the player's inventory so that the player can see what they have. We also added a basic popup that shows when the player tries to interact with something that requires an item they don't currently have.

### Project Part 2: 3D Scenes and Models (Ch 3+4, 10)

- ~~Replace placeholder primitives with 3D models and textured materials for furniture, doors, and puzzle objects.~~
- Set up dim lighting, shadows, and fog to create the horror atmosphere.
  - _Partially completed:_ we added candle models with flame particles and placed them around the first room, but we have not yet done a full lighting pass or added fog. Since lighting and post-processing are covered in textbook Chapters 12 and 13, we moved the full atmosphere pass to Project Part 3 so we can do it properly with those techniques (baked lighting, fog, post-processing).
- ~~Add the caretaker enemy: a model that patrols waypoints and chases the player in a straight line when close.~~
  - _Note:_ instead of a straight line, the caretaker chases the player along the NavMesh, so it can follow the player around corners and through doorways without getting stuck on walls.
- Implement 1–2 more re-skins of the collect-and-use puzzle (e.g. fuse box, crank and gate).
  - _Not completed:_ this submission focused on building out the enemy AI, the lose/respawn system, and the textured environment, since the hallway and caretaker needed to exist before we could place new puzzles outside the first room. The cabinet-key-door chain in the first room still demonstrates the collect-and-use mechanic. We moved the new puzzle re-skins to Project Part 3, where they will also benefit from the visual effects (e.g. sparks on the fuse box).
- ~~Add room-based checkpoints and respawning when the player is caught.~~

Based on project Part 1-2 Feedback, adding:

- ~~Adjust the trigger colliders for interactable objects so the user can interact with them in a less strict manner~~
- ~~Adjust the jumping gravity to be more realistic~~

#### Additions

- **Sight-based enemy detection:** the caretaker has a view distance and view angle, and walls/obstacles block its line of sight. It only chases the player when it can actually see them, and only catches the player when it can see them while touching them, so the player can hide behind obstacles or slip past it from behind.
- **Lose screen with two options:** when caught, the game freezes and shows a lose screen where the player can either restart the whole game or respawn at the last checkpoint with their progress kept.
- **Door opening mechanism adjustment:** player can click on the door to open/close it. It opens/closes by rotating around the vertical axis where its hinges are supposed to be.
- **Expanded environment:** textured walls, floor, and ceiling, extra furniture, a hallway outside the first room, and candles with particle-system flames.

### Project Part 3: Visual Effects

\*\*Instructor feedback

- ~~Story is going to drive the gameplay → keep adding notes and story elements (notes, clues about the story, etc)~~
- Try different combinations to make new levels (Levels in hallways, hiding in cabinets, etc.)
  - _Note_: We will probably try to implement this in the next checkpoint.
- ~~Clues from NPCs can be simpler → Notes~~
- ~~Have a keybind for the inventory system (Ex: pressing “i” should pop up the inventory window)~~
- ~~On player death, freeze the controller~~
- ~~Give player feedback to note they've been spotted by enemy and are being chased (e.g. enemy or UI screen flash.)~~

**Particle Systems and VFX Graph (Ch 11)**

- ~~Add ambient dust particles floating in the rooms and a low ground-fog particle effect in the hallway.~~
- Add spark particles to the fuse box puzzle and a small burst effect when a locked object is unlocked, so the player gets visual feedback.
  - _Note:_ Not done, as we decided not to implement a fuse box.

**Lighting with URP (Ch 12)**

- ~~Do the full horror lighting pass carried over from Part 2: dim ambient light, warm point lights on the candles, and darker hallways so the caretaker is harder to spot.~~
- ~~Bake lighting for static furniture and walls (with light probes for the player and caretaker) to get softer shadows with better performance.~~
- ~~Add scene fog through the Lighting settings.~~

**Fullscreen Post-processing (Ch 13)**

- ~~Add a Global Volume with bloom (so candle flames glow), a vignette, film grain, and color adjustments for a cold, desaturated look.~~
- ~~Make the vignette tighten and/or add a red tint while the caretaker is chasing the player, to build tension.~~

**Carried over from Part 2**

- 1–2 re-skins of the collect-and-use puzzle (e.g. fuse box, crank and gate) placed outside the first room.
  - _Note:_ We are currently working on a keypad, which will be more complex, so it wasn't completed yet.
- ~~More checkpoints as new rooms are added.~~
- ~~Replace the player model and non-hostile NPCs with assets~~

#### Additions

- We decided to replace the fuse box with a keypad, since an old manor lit with candles isn't likely to have a full electrical system built in.
- Adjust the inventory to be accessed with the I key instead of making the player esc + click on the inventory button.
- Basic caretaker/player movement animations
- When the player's pointer is on an interactable NPC, there's a prompt to interact with it; this reveals whatever objects the NPC had on their person.
- A main menu UI and scene for the start of the game with basic movement instructions. We plan on adding to this later to refine the UI, update instructions, and possibly add more gamemodes if time allows.

### Project Checkpoint 3-4: Sound, UI, and Animation

- Carried over from previous checkpoints:
  - ~~Implement the keypad interactions~~

**Audio and Music (Ch 14)**

- Add sound effects for certain interactions (ex: for picking up an item, opening/closing a door, walking, caretaker catching the player, etc.)
  - _Mostly completed:_ we added sounds for picking up items, opening/closing/unlocking doors, trying a locked door, UI button clicks, player footsteps, and jumping. The caretaker also laughs while it can see the player. The only sound we haven't added is one for the caretaker catching the player. We spent that time on the caretaker's hearing instead (see Additions), since it changes how the game plays. The catch sound is moved to Project Part 4.
- Add background audio/music which changes when the caretaker starts to chase you
  - _Partially completed:_ ambient background audio now plays throughout the game. It doesn't switch to a different track during a chase yet. For now, the caretaker's laughter and the red vignette tell the player they've been spotted. Switching the track on chase is moved to Project Part 4.

**User-Friendly UI (Ch 15)**

- ~~Update our existing basic UI for inventory, popup boxes, death screen, and main menu~~
- Add dialogue boxes for NPC interactions and note-reading
  - _Not completed as planned:_ based on the Part 3 feedback that clues from NPCs can be simpler and given through notes, we decided not to add NPC dialogue. NPCs instead hold pages that the player finds by searching them.

**Animations (Ch 17)**

- ~~Animate the player model~~
  - The player now has idle, walking, jumping, and crouch-walking animations.
- ~~Animate caretaker enemy's movement~~
  - Since basic animations were technically partially completed, we're going to work on 'special' animations in checkpoint 3-4 like the player hiding
  - _Hiding not completed:_ the hiding animation depends on the hiding-in-cabinets mechanic, which we haven't built yet. Instead, we added crouching as the player's stealth option, so the player can sneak past the caretaker without being heard. Hiding is moved to Project Part 4.

#### Additions

- Based on instructor feedback:
  - ~~Decided not to freeze the game on opening inventory, because it could prevent the player from continuing to move away from an enemy and cause player death~~
  - ~~Animate door open/close~~
  - ~~Audio on movement + background music were already planned~~
  - Make the ramp into looking like stairs but walked on as an invisible ramp
    - _Not completed:_ the ramp is still a plain ramp. We prioritized audio and the new caretaker mechanics for this submission. This is moved to Project Part 4.
  - ~~Add UI feedback for when cursor hovers over interactable thing vs non-interactable things~~
- **Crouching:** holding Ctrl makes the player crouch-walk more slowly and silently.
- **Caretaker hearing:** the caretaker can hear the player walking within an adjustable range, in any direction (including from behind). If it hears the player, it starts chasing even without seeing them. Crouching, standing still, and being in the air make no noise.
- **Caretaker laughter:** the caretaker laughs on loop while it can see the player. The laugh is a 3D sound, so it is louder when the caretaker is closer.
- **Caretaker stops at closed doors:** the caretaker used to walk straight through closed doors while chasing the player. It now stops and waits at a closed door and only goes through once the door is open.

### Project Part 4: Finishing Touches

**Game development**

- Carried over from Checkpoint 3-4:
  - ~~Sound effect for the caretaker catching the player~~
  - ~~Background audio that changes to chase music while the caretaker is chasing the player~~
  - Hiding in cabinets/lockers, with a hiding animation (also from the Part 3 instructor feedback)
    - Not completed; this may be either implemented for the final version or scrapped if it feels like a player wouldn't need it to successfully/easily complete the game.
  - ~~Make the ramp look like stairs while still walking on an invisible ramp~~
- ~~Make closed doors block the caretaker's line of sight, so it can't see the player through a closed door~~
- ~~Add a win condition and ending: the player escapes the manor once they solve the final puzzle~~
  - Note: currently 'unwinnable', because after the final puzzle, when the player turns around, they witness the ending cutscene which ends with them being recaptured, which returns to the main menu
- ~~Add more rooms, notes, and puzzles to complete the story~~
- ~~Update the main menu instructions to include all controls (crouching, inventory, keypad)~~
- ~~Playtest the full game from start to finish and adjust the caretaker's speed, view range, and hearing range so the game is tense but fair~~

**Performance Wizardry (Ch 18)**

- ~~Use the Unity Profiler to find the most expensive parts of the game (rendering, scripts, physics)~~
- ~~Optimize graphics: occlusion culling so rooms behind walls aren't rendered, static batching for furniture and walls, and checking the cost of the candle point lights and post-processing~~
- ~~Optimize processing: reduce work done every frame where possible (e.g. the caretaker's sight check, which currently runs physics queries every frame)~~
- ~~Optimize memory: adjust audio and texture import settings (compression, streaming long ambient tracks) and remove imported asset packs that we don't use~~

**Generating and Debugging (Ch 19)**

- ~~Set up Build Settings so the MainMenu scene loads first, followed by the game scene~~
- ~~Build the project as a standalone game~~
- ~~Test the build from start to finish and fix any bugs we find~~

#### Additions

- From instructor checkpoint 3-4 feedback:
  - ~~Have a full game loop~~
- ~~Look into the caretaker's raycast for sight. It seems like it can see through walls, which makes it extremely difficult to get out of rooms.~~

### Final Project Submission

#### Additions

- From instructor project part4 feedback:
- ~~add winning screen~~
- ~~close the door upon player respawn to prevent enemy from immediately entering the room and catching the player~~
- ~~scale everything with screensize to make the game look normal on different platforms~~

**Juice**

- ~~Add more elements of juice to make the gameplay more exciting (ex: camera shaking when the player is being chased)~~ (added button shaking)

## Development

### Project Checkpoint 1-2

**Prefabs**
We created prefabs for key, player, room, and door, plus basic furniture like table, shelf, and armchair. There is a basic NPC prefab which we will later use to make variants for NPCs in various positions and write scripts for NPC interaction.

- Player: The player prefab is the character the user controls. It has a Rigidbody and a Capsule Collider. The PlayerMovement script reads WASD input from our Input Actions asset and moves the player relative to the direction the camera is facing, so W always moves away from the camera. Space makes the player jump.
- Key: our first example of an interactable object, and also of an item that can be picked up to be held in the inventory. Along with the PickupItem script, it has two different colliders; one is a trigger collider for detecting if the player is close enough to reasonably interact with it, and the other is for actual player interaction.
- Door: our first example of a 'puzzle', and is also an interactable object with a close-enough range. A door can optionally have a required item to be opened. If the user does not have an item of that particular name, it will not move. It opens/closes instantly when unlocked with a basic rotation transformation, but we plan to later add animations to its movement once we learn.

**Scripts**

- We have the IInteractable interface so that any interactable object will implement the Interact() function with their own behavior upon being clicked on.

- InventoryManager stores the items the player has picked up, as a list of item names. There is only one InventoryManager in the scene (on our GameManager object), and other scripts access it through a static Instance property instead of needing a reference dragged into each one. It provides three methods: AddItem() (called by PickupItem when the player picks something up), HasItem() (used by doors and other locks to check whether the player has the required item), and RemoveItem() (used to consume an item once it unlocks something). The item list is a serialized field, so we can watch it update in the Inspector while testing. It is also exposed as a read-only Items property, which the inventory UI uses to display item names without being able to change them. In the future, we plan to store more than just names, such as an icon and description for each item.

- InventoryUI lets the player see what they are carrying. Pressing Esc switches from play mode to menu mode: the mouse cursor becomes visible, and the camera and click interactions pause so the player can use the UI. Clicking the Inventory button in the top-right corner opens a panel that lists the names of all items currently in the InventoryManager. Other scripts check its static CursorFree property to know whether the player is in menu mode.

- PlayerInteractor handles clicking on objects in the world. It sits on the Main Camera, and when the player left-clicks, it casts a ray from the camera through the center of the screen, where a small crosshair dot is drawn. If the ray hits an object that implements IInteractable, it calls that object's Interact() function. The ray ignores the Player layer so the player's own body doesn't block it.

- PickupItem is the main script for key and any future items that can be put into the inventory, and implements the IInteractable interface. It uses the object's trigger collider to check if the player is close enough (so they can't pick something up from the other end of the room), and if so, its implemented Interact() will put its name into the inventory and delete the object so it disappears and is no longer interactable.

- DoorInteractable is the main script for any doors, and implements the IInteractable interface. If the player is close enough, we can open/close any unlocked doors. If the door requires an item, the player must have the matching one in their inventory to unlock and open it.

- PopupMessage is the script for popup messages that show when the user tries to interact with an object and can't do anything yet. The attempted interacted object controls the message that will be shown in the popup, so we can have custom messages.

- PlayerMovement is the script used for player movement (WASD/jump) based on the camera's 3rd-person POV.

- ThirdPersonCamera handles camera movement, orbiting around the player based on where the user's mouse moves.

**Demonstration**

- Player movement and 3rd-person camera with crosshair
  https://github.com/user-attachments/assets/e00beb14-d44a-4ae1-a6a7-ebd8236761f8
- Picking up items and checking the inventory
  https://github.com/user-attachments/assets/4009a711-2ff2-4369-b73f-bb322651e58e
- Locked door message popup when the user does not have the right item
  https://github.com/user-attachments/assets/30d4fe0a-7936-45c8-8ab3-eb7130a2e018
- Locked door unlocking when the user does have the right item, consuming the related item from the inventory. It is then permanently unlocked.
  https://github.com/user-attachments/assets/66790141-174f-4cde-8b48-3b888313a12d
- Current basic appearance of the first room. There is a door to leave the room which is locked; the key is in a locked shelf/cabinet, and that key can be found on the floor next to the NPC.
  <img width="506" height="284" alt="image" src="https://github.com/user-attachments/assets/f4d643cf-49ef-4747-bc95-45b0f01cf2f3" />

### Project Part 2: 3D Scenes and Models

- Replaced the placeholder primitives in the first room with 3D models and textured materials from the Dark Fantasy Kit [Lite]. The walls, floor, and ceiling now use the kit's textures, and we added more furniture to make the room feel lived-in.
- Replaced the placeholder primitive model for the caretaker with an imported asset (the Priest).
- Replaced the placeholder primitive model for the NPC with an imported asset (Distant Lands Free Characters).
- Built a hallway outside the first room for the caretaker to patrol.
- Added candles with particle-system flames around the room for a dim, candlelit look.
- All materials use the URP Lit shader.

**Caretaker Enemy**

The caretaker is a NavMesh-based enemy with two states: **Patrol** and **Chase Player**.

- While patrolling, it walks between waypoints placed along the hallway (currently two), pausing for a few seconds at each one before moving on.
- It has a sight sensor with a view distance and view angle. Walls and other obstacles block its line of sight, so it can't see the player through walls.
- When it sees the player, it switches to chasing and speeds up, following the player along the NavMesh. If it loses sight of the player, it returns to its patrol route.
- If the caretaker touches the player while it can see them, the player is caught.

**Lose Screen and Checkpoints**

- When the player is caught, the game freezes and a lose screen appears with two buttons:
  - **Restart:** reloads the whole scene, so all progress is lost (keys are back in their original spots and the first room's door is locked again).
  - **Back to Checkpoint:** keeps all progress (inventory, unlocked doors and cabinets) and only respawns the player at the checkpoint in the last room they were in. The caretaker is also sent back to its starting point so the player isn't caught again immediately.
- Right now there are two checkpoints, one per room. More will be added as we add rooms.

**Door Interaction**

- In Checkpoint 1-2, a door's "close enough" range was a trigger collider on the door. Once the door opened, that trigger rotated with it, so the player often couldn't close the door again. Doors now measure the player's distance to the door's pivot (its hinge), which doesn't move when the door swings. The range is adjustable per door and shown as a yellow sphere in the Scene view.
- Doors still open and close instantly with a rotation. We plan to add a proper opening animation later.

**Scripts**

- **EnemyFSM** is the caretaker's finite state machine, with Patrol and ChasePlayer states. In Patrol, it moves the NavMeshAgent through an array of patrol point Transforms in order and loops back to the first, waiting a set time at each point. In ChasePlayer, it sets the agent's destination to the player's position every frame. Patrol and chase speeds are set separately in the Inspector.

- **Sight** is the caretaker's vision sensor. Every frame, it finds colliders on the target layers within its view distance, checks whether each one is inside its view angle, and then does a linecast to make sure no obstacle is in the way. The first object that passes all three checks is stored as the detected object, which EnemyFSM uses to decide whether to chase.

- **EnemyTouchPlayer** sits on the caretaker's root object, which has a trigger collider and a kinematic Rigidbody. While the player is inside the trigger and the caretaker's Sight sensor can see them, it tells the GameManager that the player lost. It also stores the caretaker's starting position and rotation so the caretaker can be warped back there when the player respawns.

- **GameManager** handles the loss condition and both ways of continuing. It is a single scene-wide manager accessed through a static Instance property, and it logs a warning if a duplicate is found.
  - Lose() shows the lose panel, pauses the game by setting the time scale to 0, and frees the mouse cursor. A flag makes sure it only runs once per loss, so the player can't be caught multiple times.
  - Respawn() (the Restart button) reloads the whole scene, which resets all progress.
  - RespawnFromCheckpoint() (the Back to Checkpoint button) gets the active checkpoint's respawn point from the CheckpointManager, teleports the player there, sends every caretaker back to its start, hides the lose panel, and unpauses the game. The inventory and anything already unlocked stay as they are.

- **Checkpoint** goes on a trigger collider in each room. When the player enters it, it registers itself as the active checkpoint with the CheckpointManager. Each checkpoint can optionally use a child object as a custom respawn point. Otherwise, the player respawns at the checkpoint's own position.

**Demonstration**

<img width="520" height="324" alt="room 1 replaced primitives" src="https://github.com/user-attachments/assets/6cb54bee-c7c2-4d8d-b6c2-f9d29fdedd60" />
<img width="614" height="392" alt="fetch key" src="https://github.com/user-attachments/assets/be42bbc5-c5ff-44e1-b651-a0f5fdeb06dd" />
<img width="614" height="386" alt="view of enemy" src="https://github.com/user-attachments/assets/9ca41468-0418-4c5a-bc2b-54268d99da56" />
<img width="615" height="389" alt="loss screen" src="https://github.com/user-attachments/assets/d72f7794-0d19-4cd0-ae05-e8c8a4afdced" />

### Project Part 3: Visual Effects

- Added point lights to the Dark Fantasy Kit [Lite] candle prefabs and added ambient effects (ex: bloom, vignette, dust particles).
- Added vignette, etc. effects when the enemy spots the player and starts chasing.
- Replaced the player primitive model with imported asset.
- Implemented player walking and jumping animation by importing animations from Mixamo.
- Implemented enemy walking animation, also importing animations from Mixamo.
- Added a new room on a lower level accessible by a hallway ramp.
- Adjusted sizes so that the caretaker enemy can now enter rooms, so that we no longer need some lore-related explanation for why they can't.
- Started to add a keypad puzzle for unlocking chests, doors, etc.
- Added a basic main menu for game start.
- Added readable notes, which appear on a parchment paper-type background when clicked.

**Scripts**

- **DeadNPC** is used for all dead NPCs (non-hostile) which implements IInteractable. If the NPC has a page on them, there will be a prompt to search the NPC whenever the cursor points at the NPC. When the NPC is clicked on, their page will appear nearby and the prompt will no longer be shown.
- **InteractPrompt** is used for displaying the prompt text (white, no background) for interactable objects. Currently it's only attached to the NPCs, but we plan on adding it to all interactables.
- **ReadablePage** is attached to any page and makes it interactable as well as stores the page's text.
- **PageContents** is attached to a PagePanel object (child of the Canvas) to show/hide the contents of a page when the page is clicked on.
- **MainMenu** is attached to an object child of a Canvas in the MainMenu scene, displaying the menu and starting the game/switching to the room0 scene when the user clicks the start button.
- **NPCAnimator** is attached to the caretaker enemy NPC to make the animation's movement matches with its actual displacement movement.
- **SpottedVignette** is used for adding the screen effects when the caretaker enemy has spotted the player and started to chase them.

**Demonstration**
Basic main menu appearance
<img width="557" height="325" alt="image" src="https://github.com/user-attachments/assets/37bbb88f-765f-43be-b0b7-da4a6aaa0edd" />
[Video of NPC interaction, page appearance, and using the I key for inventory instead of Esc + button click](https://github.com/user-attachments/assets/4fccc92e-55e0-4360-9f6d-c2759f262b06)
Ambient environment
<img width="562" height="326" alt="image" src="https://github.com/user-attachments/assets/f7129a17-9f2b-47a9-a12d-6c1cc09da460" />
[Video of player and caretaker enemy movement animation, red vignette on chase, and death screen](https://github.com/user-attachments/assets/56c71f55-b451-4029-969a-0d00e18705c3)

### Project Checkpoint 3-4: Sound, UI, and Animation

**UI**

- Updated the UI (inventory, popups, lose screen, main menu, and page display) to use assets from the Bloodlines - Dark UI package.
- The crosshair now changes appearance when pointing at any IInteractable (red circle filled in with black → red circle filled in with red), so the player can tell what they can interact with.

**Sound**

- Ambient background audio from Free Horror Ambience 2 plays throughout the game.
- Doors play sounds when opening, closing, being unlocked with a key, and when the player tries a locked door. Door sounds are 3D and play with a slight random pitch change, so repeated sounds don't feel robotic.
- Picking up an item and clicking UI buttons play sound effects.
- **Footsteps and jumping are tied to the player's animations** using Animation Events. Each walking step plays at the frame where a foot touches the ground, picking randomly between several footstep clips. The jump sound plays when the player takes off. The crouch-walk animation has no events, so crouching is silent.
- The caretaker laughs on loop while it can see the player, and stops when it loses sight of them. The laugh is a 3D sound with an adjustable range, so it gets louder as the caretaker gets closer.

**Animation**

- Doors now swing open and closed smoothly instead of rotating instantly.
- Added a crouch-walk animation from Mixamo. The player's Animator switches between idle, walking, jumping, and crouching.

**Keypad and Chest**

- The keypad puzzle from Part 3 is now complete. Clicking the keypad moves the camera in close so the player can click its buttons. Entering the correct code unlocks the chest it is attached to, and pressing E leaves the keypad. Searching the unlocked chest reveals what is inside.

**Caretaker Enemy**

- **Hearing:** the caretaker now hears the player walking within an adjustable range in any direction, and starts chasing them even if it can't see them. It goes back to patrolling once it can neither see nor hear the player. Crouching lets the player sneak past it. The hearing range is shown as a yellow circle in the Scene view.
- **Doors:** since a NavMeshAgent ignores physics colliders, the caretaker used to walk straight through closed doors. While chasing, it now checks for a closed door just ahead on its path. If there is one, it stops and waits, and it only continues once the door is opened.

**Scripts**

- **PlayerAnimationSounds** is attached to the player's Animator object. It has Footstep() and JumpSound() functions, which are called by Animation Events on the walking and jumping clips.
- **PlayerMovement** now handles crouching (hold Ctrl): it slows the player down and sets the Animator's Crouch parameter. It also exposes an IsMakingNoise property, which is true only while the player is walking on the ground without crouching.
- **EnemyFSM** now switches to chasing when the caretaker sees **or** hears the player. While chasing, it casts a short ray toward the next corner of its path and stops if it hits a closed door.
- **Sight** now loops the caretaker's laughter while the player is visible.
- **DoorInteractable** now swings the door with a coroutine, plays the door sounds, and exposes whether the door is open (IsOpen) so the caretaker can check it.
- **KeypadFocus** is attached to the keypad. Clicking it moves the camera to a focus point in front of the keypad and frees the cursor to press its buttons, and pressing E returns to normal play. When the correct code is entered, the keypad unlocks the object it is attached to.
- **ChestInteractable** is a chest that can be searched once unlocked. If it is still locked, it shows a popup message. Once unlocked, searching it reveals its contents.
- **PlayerInteractor** now changes the crosshair's appearance while it is pointing at an interactable object.

**Demonstration**

[Ambient sound, movement sound, interaction sounds, crosshair fills in on pointing at an interactable](https://github.com/user-attachments/assets/e131ca64-bb22-4fdf-ae24-7e7f23351c91)

[Door sound effects, no movement sound when crouching, enemy detection on hearing uncrouched movement, caretaker laughter](https://github.com/user-attachments/assets/56e83878-e794-43d0-bef7-02245f936e11)

[Using the keypad and clicking on the unlocked chest to get a key](https://github.com/user-attachments/assets/3e05f00f-ca1d-4a83-b2e9-c93d0c2f8b8b)

### Project Part 4: Finishing Touches

**Development**

- Added additional audio for chase and loss
- A riddle-type puzzle (view a paper and enter a word to answer) in the second room

**Optimization**

- Added occlusion culling, static batching for stationary objects, and LOR
- Altered caretaker's sight script to be more efficient and run less frequently (every frame --> every 0.1s)
- Things like candlelight seemed to not significantly affect performance
- Removed parts of certain imported asset packs that would not be used

**Juice**

- Button responsiveness (color change, scaling, trembling on hover)

**Game Loop**

- Added a 'Main Menu' button to the lose screen
- Added checkpoint 1 and 2 to Main Menu in case player wants to skip certain rooms
- There are three rooms in total:
  - In the first room, the key to the door lies next to the dead npc.
  - Sneak past the caretaker in the hallway by crouching the entire time. Normal walking or letting the caretaker see you would alert it.
  - In the second room, the code to the keypad is based on how the candles and books are placed on each shelf in the wardrobe. (hint: binary->decimal)
  - After obtaining the special key from the locked chest, walk down the staircases into the third room located on the level below. Unlock the chest with the special key. A parchment with a riddle on it is revealed. Solve the riddle.
  - game ends

**Demonstration**

<img width="525" height="294" alt="Screenshot 2026-12-17 090804" src="https://github.com/user-attachments/assets/b43f6098-5b15-403a-b566-c330f018d61a" />Main menu

<img width="526" height="293" alt="Screenshot 2026-12-17 100011" src="https://github.com/user-attachments/assets/abc75728-8db3-4414-a59c-e2bf4d25771e" />Loss screen

<img width="522" height="295" alt="Screenshot 2026-12-17 100153" src="https://github.com/user-attachments/assets/f3a768ab-6549-44ba-a773-0ab9fbd0a282" />Binary puzzle code

[Final puzzle, special loss](https://github.com/user-attachments/assets/ee6308f4-3dd9-458d-83a8-fa57c07459e7)

[UI button shaking](https://github.com/user-attachments/assets/ade31f4d-f04a-41b5-90b9-ceeec6c6844d)

### Final Project Submission

- Added a winning state
- Closed doors on checkpoint restart, so the caretaker does not immediately enter the room the player starts in after respawn
- Fixed the sizing of readable pages

**Demonstration**

[Win if you use the key without turning too far](https://github.com/user-attachments/assets/9a586ba6-76d6-42e5-8781-32393b12a324)

- **Assets Used**

- [Dark Fantasy Kit [Lite]](https://assetstore.unity.com/packages/3d/environments/fantasy/dark-fantasy-kit-lite-127925): building and furniture models and textures
- [Cursed Priest - Horror Character](https://assetstore.unity.com/packages/3d/characters/creatures/cursed-priest-horror-character-167606#reviews): used for the caretaker to replace its original primitive model
- [Distant Lands Free Characters](https://assetstore.unity.com/packages/3d/characters/distant-lands-free-characters-178123): replaces NPC models
- [AllSky Free - 10 Sky / Skybox Set](https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014) Added a skybox/cubemap, which may be visible if we decide to add windows to rooms/hallways or if we want an ending cutscene of the player's escape
- [Books Essentials](https://assetstore.unity.com/packages/3d/props/books-essentials-362582) Added page assets for notes
- [Mixamo](https://www.mixamo.com/) - character movement animations
- [Urban Man - Polymate - Low Poly Modular Character](https://assetstore.unity.com/packages/3d/characters/urban-man-polymate-low-poly-modular-character-357826) - player asset to replace the primitive model
- [Keypad FREE](https://assetstore.unity.com/packages/3d/props/electronics/keypad-free-262151) - added keypad asset to a locked Dark Fantasy Kit chest
- [Aged parchment texture a vintage brown paper background](https://www.magnific.com/free-psd/aged-parchment-texture-vintage-brown-paper-background_406617979.htm#fromView=keyword&page=1&position=0&uuid=bcf107b2-8f2e-450f-b6ab-8b61a9cf0750&track=ais_hybrid&query=Old+paper+png) - for display of pages
- Imported a [Demon Horror Creature with Weapon](https://assetstore.unity.com/packages/3d/characters/creatures/demon-horror-creature-with-weapon-247792) assets package but it's currently unclear if we will use it in the game.
- [Bloodlines - Dark UI](https://assetstore.unity.com/packages/2d/gui/bloodlines-dark-ui-328721) - for UI
- [Free Horror Ambience 2](https://assetstore.unity.com/packages/audio/music/free-horror-ambience-2-215651) - for ambient background audio
- [Door, Cabinets, & Lockers (Free)](https://assetstore.unity.com/packages/audio/sound-fx/foley/door-cabinets-lockers-free-257610) - for door sfx
- [Footsteps - Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879) - for player footsteps sfx
- ["voc_male_land_03" by pekena_larva on Freesound](https://freesound.org/people/pekena_larva/sounds/667299/) - for the player's jump sfx.
- [Mixamo](https://www.mixamo.com/) - crouch walk animation for the player

## Instructions for Testing the Project

- **Game start:**
  - Switch to the MainMenu scene before pressing the play-game button.
- **Player controls:**
  - WASD for horizontal movement
  - Space to jump
  - Hold Ctrl to crouch (slower, but silent)
  - Move the mouse to orbit the camera around the player
  - Align the crosshair dot with an interactable object and left-click to interact. The crosshair fills in red when it is on something interactable.
  - Press I to open/close the inventory
- **Current interactables:**
  - Keys (picked up into the inventory)
  - Cabinets/lockers (may be locked and require a key)
  - Doors (may be locked and require a key)
  - Pages (click on a non-hostile NPC and then click on the page that appears nearby)
  - Keypads (click on it to focus, enter the correct code, and E to exit focus)
- **Walkthrough of the first room:**
  1. Pick up the key on the floor next to the dummy sitting in the corner.
  2. Of the two lockers (cabinets with shelves), open the **left** one with that key. Clicking it without the key shows a "locked" popup.
  3. Pick up the second key inside the locker.
  4. Use the second key to open the room's door.
- **Testing the caretaker:**
  - Step into the hallway. The caretaker patrols between two points, pausing at each.
  - Walk into its view. It speeds up and chases you. Break line of sight behind a wall and it returns to its route.
  - When walking into its view, a reddish vignette should appear on the screen and the caretaker starts laughing. The laughing stops once it loses sight of you.
  - **Hearing:** walk up behind the caretaker (out of its view). Once you are close, it hears your footsteps, turns around, and chases you. Repeat this while holding Ctrl to crouch, and it shouldn't hear you.
  - It also has a memory of 3 seconds, so even after you go out of his sight or start crouching after it hears you, it still walks in your direction for 3 seconds.
  - **Doors:** The caretaker stops at the closed door and only follows once the door is opened again.
- **Testing sound:**
  - Walk and jump to hear the footstep and jump sounds. Crouch-walking should make no footstep sounds.
  - Open, close, and unlock doors, try a locked door, pick up a key, and click UI buttons to hear their sound effects.
- **Testing the keypad and chest:**
  - In the second room, there is a keypad attached to a locked chest. The chest will have a PopupMessage if you try to interact before it is unlocked.
  - Click on the keypad to zoom in and view its buttons. The keypad's 4 digit code is a binary->decimal conversion based on the pattern of how candles and books are placed on each shelf in the wardrobe.
  - Press E or esc to leave the keypad, and click on the chest again to search. A 'special key' should appear.
- **Testing the lose screen:**
  - **Back to Checkpoint:** you respawn in the last room you were in with your keys and unlocked doors kept, and the caretaker goes back to its starting point.
  - **Restart:** the whole game resets. Keys are back in their original spots and the doors are locked again.
- **Testing the last room:**
  - unlock the box on the table with the special key obtained from the previous room.
  - solve the riddle. answer: nothing
  - turn around and the caretaker jumpscares you -> game ends.
  - otherwise, pick up the key, and approach the final door from the hallway without turning around too far. Open the door -> game win.

## Demo

Demo[https://youtu.be/on8QAa8eDBA]

## Download

https://eliselixiao.itch.io/get-out

## Future Work

For future iterations of the game we wish to implement:

- more rooms and puzzles
- better looking UI (inventory, menu, settings page for mouse sensitivity adjustment)
- hiding, climbing, moving items
- better sound track and 3D assets

## Member Contributions:

**Elise Li**

- updating README
- adding player movement & camera rotation
- added crosshair and item pickup
- added inventory UI
- added prefab & texture
- added simple light sources and adjusted room lighting
- added EnemyTouchPlayer and lose scene
- added enemy AI patrol
- added player jumping and inventory key binding
- added player & enemy animations
- added vignette when player spotted by enemy and fog
- added a second level with ramps connecting the two levels
- added sound effects for door, item pickup, and buttons
- added player footsteps (for normal walking) and player crouching
- added enemy laughter when player spotted and added enemy hearing
- increased enemy memory of player's last location
- modified main menu and added checkpoint buttons
- replaced ramps with staircases
- added book&candle binary code puzzle in the second room
- added the riddle in the third room
- added player turn around & enemy scare after solving the riddle
- added winning mechanism
- debugged and made windows, mac, and web builds and uploaded web build to customized itch.io page

**Sophia Cho**

- updating README
- basic WASD movement
- added door interactions (open, close, unlock) with and without keys
- created the first two rooms and basic primitive prefabs that were later textured (door, key, armchair) or replaced with assets (npc, player, enemy)
- added the popup message upon interacting with something that needs another object
- basic enemy-chase-player AI on sight
- room checkpoints so player respawns in the last room they were in
- candle lighting with flicker
- added focus on keypad upon click, and keypad and locked-chest interaction
- added button-shake in the UI
- added UI appearance with Bloodlines - Dark UI package for main menu, loss screen, etc.
- animated door opening/closing
- added dust particles
- added back to main menu button
- UI crosshair change on pointing at interactable
- UI scales with screen size
- ambient audio
- handled optimization with culling and LOR
- optimized caretaker enemy's sight checking to be every 0.1s instead of every frame
