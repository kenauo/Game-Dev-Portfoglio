using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Arcana.Engine;
using Arcana.Enemies;
using Arcana.Shots;
using Arcana.Interactable;
using Arcana.Dialogue;
using Arcana.Plans;
using Arcana.Obstacles;
using Arcana.Prompts;
namespace Arcana.Levels
{
    class ArcadeLevel3 : ArcadeLevel
    {
        public ArcadeLevel3(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, List<bool[]> powerUps, int currentFloor)
            : base(game, spriteBatch, startX, startY, stage, currentFloor)
        {
        }


        protected override void setStage()
        {
            //BG
            for (int i = 0; i < 43; i++)
            {
                for (int a = 0; a < 37; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            //Block 1
            for (int i = 0; i < 43; i++)
            {
                levelStage.setTile(2, 0, i);
                levelStage.setTile(2, 36, i);
            }
            for (int i = 6; i < 31; i++)
            {
                levelStage.setTile(0, i, 0);
            }

            for (int i = 6; i < 31; i++)
            {
                levelStage.setTile(0, i, 4);
            }
            for (int i = 13; i < 21; i++)
            {
                levelStage.setTile(2, i, 5);
            }

            for (int i = 14; i < 20; i++)
            {
                levelStage.setTile(2, i, 6);
            }

            for (int i = 15; i < 19; i++)
            {
                levelStage.setTile(2, i, 7);
            }
            for (int i = 5; i < 14; i++)
            {
                levelStage.setTile(2, 30, i);
            }
            levelStage.setTile(0, 29, 9);
            levelStage.setTile(0, 28, 9);
            levelStage.setTile(2, 27, 9);
            levelStage.setTile(2, 27, 10);
            for (int i = 21; i < 27; i++)
            {
                levelStage.setTile(0, i, 10);
            }
            levelStage.setTile(2, 25, 11);
            levelStage.setTile(2, 25, 12);
            levelStage.setTile(2, 25, 13);
            for (int i = 26; i < 30; i++)
            {
                levelStage.setTile(0, i, 13);
            }

            //Block 3
            for (int i = 8; i <26; i++)
            {
                levelStage.setTile(2, 6, i);
            }
            levelStage.setTile(0, 7, 8);
            levelStage.setTile(2, 8, 8);
            levelStage.setTile(2, 8, 9);
            for (int i = 7; i < 13; i++)
            {
                levelStage.setTile(0, i, 10);
            }
            levelStage.setTile(2, 10, 13);
            levelStage.setTile(2, 11, 13);
            levelStage.setTile(2, 11, 14);
            levelStage.setTile(2, 12, 14);

            levelStage.setTile(0, 15, 17);
            levelStage.setTile(0, 16, 17);
            levelStage.setTile(0, 17, 17);

            levelStage.setTile(0, 21, 20);
            levelStage.setTile(0, 22, 20);
            levelStage.setTile(0, 23, 20);
            levelStage.setTile(2, 22, 19);

            for (int i = 7; i < 36; i++)
            {
                levelStage.setTile(0, i, 25);
            }
            for (int i = 19; i < 21; i++)
            {
                levelStage.setTile(2, 7, i);
                levelStage.setTile(2, 8, i + 1);
                levelStage.setTile(2, 9, i + 2);
                levelStage.setTile(2, 10, i + 3);
                levelStage.setTile(2, 11, i + 4);
            }
            levelStage.setTile(2, 12, 24);

            for (int i = 17; i < 19; i++)
            {
                levelStage.setTile(2, 35, i + 1);
                levelStage.setTile(2, 34, i + 2);
                levelStage.setTile(2, 33, i + 3);
            }
            for (int i = 28; i < 33; i++)
            {
                levelStage.setTile(0, i, 21);
            }
            for (int i = 18; i < 21; i++)
            {
                levelStage.setTile(2, 28, i);
            }
            for (int i = 29; i < 35; i++)
            {
                levelStage.setTile(0, i, 18);
            }

            //Block 4
            for (int i = 29; i < 37; i++)
            {
                levelStage.setTile(2, 6, i);
            }
            levelStage.setTile(0, 7, 29);
            levelStage.setTile(2, 8, 29);
            levelStage.setTile(2, 8, 30);
            for (int i = 7; i < 26; i++)
            {
                levelStage.setTile(0, i, 31);
            }
            for (int i = 26; i < 28; i++)
            {
                levelStage.setTile(2, 29, i);
                levelStage.setTile(2, 30, i + 1);
                levelStage.setTile(2, 31, i + 2);
                levelStage.setTile(2, 32, i + 3);
                levelStage.setTile(2, 33, i + 4);
            }
            levelStage.setTile(2, 28, 26);
            levelStage.setTile(0, 35, 31);
            levelStage.setTile(0, 34, 31);
            for (int i = 16; i < 23; i++)
            {
                levelStage.setTile(0, i, 34);
            }
            levelStage.setTile(2, 15, 34);
            levelStage.setTile(2, 15, 35);
            for (int i = 7; i < 23; i++)
            {
                levelStage.setTile(0, i, 36);
            }
            levelStage.setTile(2, 23, 36);
            levelStage.setTile(2, 23, 35);
            levelStage.setTile(2, 23, 34);
            for (int i = 24; i < 36; i++)
            {
                levelStage.setTile(0, i, 35);
            }

            //Block 5
            for (int i = 1; i < 31; i++)
            {
                levelStage.setTile(0, i, 42);
            }
            levelStage.setTile(2, 6, 41);
            levelStage.setTile(2, 6, 40);
            for (int i = 24; i < 36; i++)
            {
                levelStage.setTile(0, i, 39);
            }

            base.setStage();
        }
        protected override void setEnemies()
        {
            Knife[] knife = new Knife[5];
            Bat[] bat = new Bat[6];

            //knife[0] = new Knife(game, spriteBatch, levelStage, 12, 38, stage);
            //knife[1] = new Knife(game, spriteBatch, levelStage, 16, 32, stage);
            //knife[2] = new Knife(game, spriteBatch, levelStage, 12, 27, stage);
            //knife[3] = new Knife(game, spriteBatch, levelStage, 12, 20, stage);
            //knife[4] = new Knife(game, spriteBatch, levelStage, 25, 6, stage);

            //bat[0] = new Bat(game, spriteBatch, levelStage, 35, 38, stage);
            //bat[1] = new Bat(game, spriteBatch, levelStage, 12, 35, stage);
            //bat[2] = new Bat(game, spriteBatch, levelStage, 24, 30, stage);
            //bat[3] = new Bat(game, spriteBatch, levelStage, 17, 24, stage);
            //bat[4] = new Bat(game, spriteBatch, levelStage, 30, 24, stage);
            //bat[5] = new Bat(game, spriteBatch, levelStage, 12, 9, stage);

            for (int i = 0; i < 5; i++)
            {
                enemies.Add(knife[i]);
            }
            for (int i = 0; i < 6; i++)
            {
                enemies.Add(bat[i]);
            }

            base.setEnemies();
        }
        protected override void setObstacles()
        {
            Switch[] switches = new Switch[3];
            SlideDoor[] doors = new SlideDoor[3];

            doors[0] = new SlideDoor(game, spriteBatch, levelStage, 7, 1, 3, false, true, false, Color.Gray, false);
            doors[1] = new SlideDoor(game, spriteBatch, levelStage, 8, 1, 3, false, true, false, Color.Gray, false);
            doors[2] = new SlideDoor(game, spriteBatch, levelStage, 9, 1, 3, false, true, false, Color.Gray, false);

            switches[0] = new Switch(game, spriteBatch, levelStage, 7, 35, Direction.up, SwitchType.full, 0, false);
            switches[1] = new Switch(game, spriteBatch, levelStage, 35, 20, Direction.down, SwitchType.full, 0, false);
            switches[2] = new Switch(game, spriteBatch, levelStage, 28, 5, Direction.down, SwitchType.full, 0, false);

            for (int i = 0; i < 3; i++)
            {
                switches[i].addObstacle(doors[i]);
                switches[i].OnePress = true;
                Obstacles.Add(switches[i]);
                Obstacles.Add(doors[i]);
            }

            Elevator elevator1 = new Elevator(game, spriteBatch, levelStage, new Vector2(1, 36), new Vector2(5, 5), this, false, new int[] { 36, 25, 4 }, false);
            Switch elevatorSwitch = new Switch(game, spriteBatch, levelStage, 35, 37, Direction.right, SwitchType.elevator, 0, false);
            elevatorSwitch.addObstacle(elevator1);
            elevatorSwitch.OnePress = true;
            Elevator elevator2 = new Elevator(game, spriteBatch, levelStage, new Vector2(31, 13), new Vector2(5, 5), this, true, new int[] { 13, 0 }, true);


            Obstacles.Add(elevator1);
            Obstacles.Add(elevatorSwitch);
            Obstacles.Add(elevator2);

            base.setObstacles();
        }
        protected override void setPrompts()
        {
            Entrance = new ArcadeDoor(game, spriteBatch, 31, 42, 5, this);
            Exit.Add(new ArcadeDoor(game, spriteBatch, 1, 0, 5, this));

            base.setPrompts();
        }
    }
}