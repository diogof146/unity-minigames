# Unity MiniGames

**[Play them on itch.io](https://diogof146.itch.io/minigames)**

https://github.com/user-attachments/assets/1c112044-c93a-4f60-828c-f2bdf0f6db12

Eleven small games made in Unity over five days in July 2026. I gave myself 90 minutes for each one, as a challenge, and tried to pick games that had little in common so that each one would teach me something else. I also made every 3D model in Blender: the plane, the karts, the robots, the guns, down to the doors and keys.

With that little time everything goes into making the game work, so they look rough and the code is rushed in places. A menu ties them together: it plays a clip of each game and shows its controls, and Esc takes you back to it.

## The games

- Fruits: catch the falling apples in a basket and jump over the tires. Bigger apples are worth more, and touching a tire ends the game.
- Saboteur: a dark building in first person with a torch. Find two keys while robots come down the corridor, plant the bomb, and you have 10 seconds to reach the exit.
- Robots: cross the room and reach the door while a red robot runs around it.
- Air Combat: fly over the mountains and shoot down the UFOs. A new one appears every second, and it's over when one reaches the ground.
- Mob House: a 2D platformer with 3D models. The guards shoot when a raycast finds you in front of them, so you have to get the gun and the bullets while they look the other way.
- Karts: three laps against three karts that drive themselves with Unity's NavMesh. Positions are worked out live from each kart's lap, its last checkpoint and the distance to the next one.
- Turn Battle: three pieces against three on a chessboard, in a random turn order. Pieces move up to 8 units per turn and shoot when they get close enough.
- Table Tennis: first to five points, against a computer opponent.
- Assault: click to move. Get the bullets on the roof, shoot the door down and get inside the warehouse. Every guard you shoot is replaced by another one.
- Far West Bank: there are doors on every side of you, and every three seconds someone comes through one of them. Shoot the burglars and let the clients deposit their money until you have $1000. A burglar takes everything you have so far, and shooting a client ends the game.
- Stealth: a building full of guards, seen from above. Find the key, steal the document and reach the red exit. The guards patrol, chase you when they see you and shoot when they get close, and one hit sends you back to the start.

## Running it

The builds for Windows, macOS and Linux are on [itch.io](https://diogof146.itch.io/minigames). To open the project, clone it, add the folder in Unity Hub with Unity 6 (6000.3.7f1) and start from `Assets/Scenes/MainMenu.unity`.

Each game has its own folder in `Assets/Assets`, with its scripts, models and prefabs, and its own scene in `Assets/Scenes`.

## Author

[Diogo Ferreira](https://diogof146.com)
