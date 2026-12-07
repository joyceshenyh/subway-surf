DEVLOG - subway\_surf (Kate \& Joyce)



12/04 Preproduction - Kate

**Aesthetic Goal 1 - Submission**

Players feel absorbed as they get into a rhythm of spotting obstacles, switching lanes, and timing jumps.

**Success:** 

Players make several moves in a row and describe the stretch as smooth/satisfying

Players say one obstacle naturally sets them up for the next move

**Failure:**

Players lose focus during long stretches with little to do

Players feel that obstacles arrive too close together to respond smoothly



**Aesthetic Goal 2 - Challenge**

Players feel rewarded when they pull off a move they chose to risk for extra coins.

**Success:** 

Players deliberately go for a coin trial that takes a well-timed jump or lane change

Players react positively when they collect coins.

**Failure:**

Players barely notice when they pick up coins.

Players consistently avoid harder coin trails because the reward feels too small. 



**GamePlay Design**

Core Loop: look ahead for trains, crates, and coins → choose a lane or time to jump → avoid the obstacle and collect coins along the way → look ahead for next obstacle

The player automatically runs forward and uses A/D to switch between three lanes and space to jump. 

Trains block a lane, while crates can be jumped over. Well-designed placements of obstacles create a rhythm for players to enjoy. 

Coin trails near obstacles create satisfaction by tempting players to take a risk for higher score

The player wins by reaching the finish line and collecting enough coins. 



**Plan:**

* 3D game (25 pt)
* 1 level (1 pt)
* Start menu with controls and End menu for restart (10pt)
* Player object (4pt) Appears on screen, Moves, Controllable by user, Responds to collisions
* Control (3 pt) A/D (switch lane),Space (jump)
* Coin object (3 pt) Appears on screen, Responds to collisions (destroy), Make sound in response to collision with player object
* Wood Crate object  (1 pt) Appears on screen
* Subway (1 pt) Appears on screen
* Score Display (2 pt) Appears on screen, Changes appearance based on score



12/04 Modeling - Joyce

Modeled and textured the subway train, crates, and coins—all game models except the cow character.

Set up materials and textures for the models in Unity.



12/05 Basic Features Implemented - Kate

Built a three-lane track and added player controls: automatic forward movement, switching lanes, and jumping.

Set the camera to follow the player forward while staying centered

Built a basic map with the subway model and crate model. Scaled the objects so that the subway blocks the whole lane while the crate can be jumped over.

Added coins and the scoring UI. Tested with a jumping collection trail around the crate. 

Added player model and running animation. 



12/05 Bug Fix - Joyce

Fixed missing references for the coin counter UI and camera’s player target.

Updated startup initialization in the coin collection and player movement scripts so the main gameplay logic runs correctly.



12/06 Added Win/Lose Panels - Kate

Added collision detection for winning and losing

Added panels for each game outcome

Changed Restart from pressing “R” to a button with a reset function

Removed the winning condition for collecting enough coins

Changed ground appearance



12/06 Scene Construction \& Additional Features - Joyce

Finished building and arranged the full scene, including object placement, spacing, and overall level design.

Added code to achieve spinning animation on the coins.

Added code to load and play background music.

Removed unused material texture maps while keeping base color and normal maps, reducing project size.



