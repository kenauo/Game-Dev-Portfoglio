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
    class ArcadeLevel2 : ArcadeLevel
    {
        public ArcadeLevel2(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, List<bool[]> powerUps, int currentFloor)
            : base(game, spriteBatch, startX, startY, stage, currentFloor)
        {
        }

        protected override void setStage()
        {
            //BG
            for (int i = 7; i < 29; i++)
            {
                for (int a = 5; a < 37; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 25; i < 35; i++)
            {
                for (int a = 0; a < 22; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 16; i < 22; i++)
            {
                for (int a = 2; a < 5; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 3; i < 7; i++)
            {
                for (int a = 3; a < 33; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }
            levelStage.setBGTile(0, 33, 6);
            for (int i = 0; i < 3; i++)
            {
                for (int a = 26; a < 32; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            //Block 1
            for (int i = 3; i < 8; i++)
            {
                levelStage.setTile(2, 3, i);
            }
            for (int i = 4; i < 12; i++)
            {
                levelStage.setTile(0, i, 3);
            }
            levelStage.setTile(2, 12, 3);
            levelStage.setTile(2, 12, 2);
            levelStage.setTile(0, 13, 2);
            levelStage.setTile(0, 14, 2);
            levelStage.setTile(2, 15, 3);
            levelStage.setTile(2, 15, 2);
            levelStage.setTile(2, 16, 3);
            levelStage.setTile(2, 16, 2);
            levelStage.setTile(0, 17, 2);
            levelStage.setTile(0, 18, 2);
            levelStage.setTile(2, 19, 3);
            levelStage.setTile(2, 19, 2);
            for (int i = 20; i < 25; i++)
            {
                levelStage.setTile(0, i, 3);
            }
            for (int i = 0; i < 4; i++)
            {
                levelStage.setTile(2, 25, i);
                levelStage.setTile(2, 31, i);
            }
            for (int i = 3; i < 5; i++)
            {
                levelStage.setTile(2, 32, i);
                levelStage.setTile(2, 33, i+1);
                levelStage.setTile(2, 34, i + 2);
                levelStage.setTile(2, 35, i + 3);
            }
            levelStage.setTile(0, 36, 7);
            for (int i = 7; i < 30; i++)
            {
                levelStage.setTile(2, 37, i);
            }

            //Block 2
            levelStage.setTile(0, 4, 7);
            for (int i = 7; i < 15; i++)
            {
                levelStage.setTile(2, 5, i);
                levelStage.setTile(2, 9, i);
            }
            for (int i = 10; i < 25; i++)
            {
                levelStage.setTile(0, i, 7);
                levelStage.setTile(0, i, 14);
            }
            levelStage.setTile(2, 25, 7);
            levelStage.setTile(2, 25, 8);
            for (int i = 26; i < 31; i++)
            {
                levelStage.setTile(0, i, 8);
            }
            levelStage.setTile(2, 18, 8);
            for (int i = 8; i < 14; i++)
            {
                levelStage.setTile(2, 11, i);
            }
            levelStage.setTile(2, 25, 14);
            levelStage.setTile(2, 25, 15);
            levelStage.setTile(0, 26, 15);
            levelStage.setTile(2, 27, 15);
            levelStage.setTile(2, 27, 16);
            for (int i = 28; i < 34; i++)
            {
                levelStage.setTile(0, i, 16);
            }
            levelStage.setTile(2, 34, 15);
            levelStage.setTile(2, 34, 16);
            levelStage.setTile(2, 35, 15);
            levelStage.setTile(2, 35, 14);
            levelStage.setTile(2, 36, 14);
            levelStage.setTile(2, 36, 13);

            //Block 3
            for (int i = 14; i < 16; i++)
            {
                levelStage.setTile(2, 4, i);
                levelStage.setTile(2, 3, i + 1);
                levelStage.setTile(2, 2, i + 2);
            }
            for (int i = 17; i < 22; i++)
            {
                levelStage.setTile(2, 1, i);
            }
            levelStage.setTile(0, 2, 21);
            levelStage.setTile(0, 3, 21);
            levelStage.setTile(2, 4, 21);
            levelStage.setTile(2, 4, 22);
            levelStage.setTile(2, 4, 23);

            levelStage.setTile(0, 7, 17);
            levelStage.setTile(0, 8, 17);
            levelStage.setTile(2, 9, 17);
            levelStage.setTile(2, 9, 18);
            for (int i = 10; i < 16; i++)
            {
                levelStage.setTile(0, i, 18);
            }
            levelStage.setTile(2, 16, 18);
            levelStage.setTile(2, 16, 19);
            for (int i = 17; i < 23; i++)
            {
                levelStage.setTile(0, i, 19);
            }
            for (int i = 19; i < 24; i++)
            {
                levelStage.setTile(2, 23, i);
            }
            levelStage.setTile(0, 24, 21);
            levelStage.setTile(0, 25, 21);
            levelStage.setTile(2, 26, 21);
            levelStage.setTile(2, 26, 22);
            levelStage.setTile(2, 26, 23);

            //Block 4
            for (int i = 1; i < 33; i++)
            {
                levelStage.setTile(0, i, 24);
            }
            levelStage.setTile(2, 24, 25);
            levelStage.setTile(2, 25, 25);

            levelStage.setTile(2, 16, 25);
            for (int i = 24; i < 35; i++)
            {
                levelStage.setTile(2, 0, i);
            }
            levelStage.setTile(0, 1, 29);
            levelStage.setTile(0, 2, 29);
            for (int i = 6; i < 37; i++)
            {
                levelStage.setTile(0, i, 29);
            }
            levelStage.setTile(2, 20, 28);

            //Block 5
            for (int i = 6; i < 22; i++)
            {
                levelStage.setTile(0, i, 34);
            }
            for (int i = 30; i < 35; i++)
            {
                levelStage.setTile(2, 22, i);
            }




            base.setStage();
        }
        protected override void setEnemies()
        {
            Knife[] knife = new Knife[5];
            Bat[] bat = new Bat[6];

            //knife[0] = new Knife(game, spriteBatch, levelStage, 18, 31, stage);
            //knife[1] = new Knife(game, spriteBatch, levelStage, 10, 26, stage);
            //knife[2] = new Knife(game, spriteBatch, levelStage, 24, 18, stage);
            //knife[3] = new Knife(game, spriteBatch, levelStage, 5, 5, stage);
            //knife[4] = new Knife(game, spriteBatch, levelStage, 24, 5, stage);

            //bat[0] = new Bat(game, spriteBatch, levelStage, 1, 28, stage);
            //bat[1] = new Bat(game, spriteBatch, levelStage, 22, 28, stage);
            //bat[2] = new Bat(game, spriteBatch, levelStage, 30, 23, stage);
            //bat[3] = new Bat(game, spriteBatch, levelStage, 2, 20, stage);
            //bat[4] = new Bat(game, spriteBatch, levelStage, 12, 23, stage);
            //bat[5] = new Bat(game, spriteBatch, levelStage, 16, 13, stage);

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

            doors[0] = new SlideDoor(game, spriteBatch, levelStage, 3, 29, 3, false, false, false, Color.Gray, false);
            doors[1] = new SlideDoor(game, spriteBatch, levelStage, 6, 14, 3, false, false, false, Color.Gray, false);
            doors[2] = new SlideDoor(game, spriteBatch, levelStage, 26, 3, 5, false, false, false, Color.Gray, false);

            switches[0] = new Switch(game, spriteBatch, levelStage, 18, 30, Direction.down, SwitchType.full, 0, false);
            switches[1] = new Switch(game, spriteBatch, levelStage, 20, 20, Direction.down, SwitchType.full, 0, false);
            switches[2] = new Switch(game, spriteBatch, levelStage, 14, 8, Direction.down, SwitchType.full, 0, false);

            for (int i = 0; i < 3; i++)
            {
                switches[i].addObstacle(doors[i]);
                switches[i].OnePress = true;
                Obstacles.Add(switches[i]);
                Obstacles.Add(doors[i]);
            }

            base.setObstacles();
        }
        protected override void setPrompts()
        {
            Entrance = new ArcadeDoor(game, spriteBatch, 1, 34, 5, this);
            Exit.Add(new ArcadeDoor(game, spriteBatch, 26, 0, 5, this));

            base.setPrompts();
        }
    }
}