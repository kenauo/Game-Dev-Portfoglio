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
    class ArcadeLevel1 : ArcadeLevel
    {
        public ArcadeLevel1(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, List<bool[]> powerUps, int currentFloor)
            : base(game, spriteBatch, startX, startY, stage, currentFloor)
        {
        }

        protected override void setStage()
        {
            //BG
            for (int i = 23; i < 31; i++)
            {
                for (int a = 0; a < 27; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }
            for (int i = 23; i < 26; i++)
            {
                for (int a = 27; a < 29; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 16; i < 23; i++)
            {
                for (int a = 5; a < 39; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 4; i < 17; i++)
            {
                for (int a = 1; a < 24; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }
            levelStage.setBGTile(0,24, 14);
            levelStage.setBGTile(0, 24, 15);
            levelStage.setBGTile(0, 24, 13);

            for (int i = 1; i < 4; i++)
            {
                for (int a = 5; a < 26; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            for (int i = 2; i < 7; i++)
            {
                for (int a = 24; a < 37; a++)
                {
                    levelStage.setBGTile(0, a, i);
                }
            }

            levelStage.setBGTile(0, 24, 7);
            levelStage.setBGTile(0, 36, 1);
            levelStage.setBGTile(0, 35, 1);
            levelStage.setBGTile(0, 34, 1);
            levelStage.setBGTile(0, 33, 1);
            levelStage.setBGTile(0, 32, 1);

            //Block1
            for (int i = 1; i < 5; i++)
            {
                levelStage.setTile(0, i, 3);
            }
            for (int i = 0; i < 4; i++)
            {
                levelStage.setTile(2, 5, i);
            }
            levelStage.setTile(0, 6, 0);
            levelStage.setTile(0, 7, 0);
            levelStage.setTile(2, 8, 0);
            levelStage.setTile(2, 8, 1);
            for (int i = 9; i < 16; i++)
            {
                levelStage.setTile(0,i, 1);
            }
            levelStage.setTile(2, 12, 2);
            levelStage.setTile(2, 16, 0);
            levelStage.setTile(2, 16, 1);

            for (int i = 17; i < 24; i++)
            {
                levelStage.setTile(0, i, 0);
            }
            for (int i = 26; i < 30; i++)
            {
                levelStage.setTile(0, i, 2);
            }
            levelStage.setTile(2, 24, 0);
            levelStage.setTile(2, 24, 1);
            levelStage.setTile(2, 25, 1);
            levelStage.setTile(2, 25, 2);
            levelStage.setTile(2, 30, 1);
            levelStage.setTile(2, 30, 2);
            levelStage.setTile(0, 31, 1);
            levelStage.setTile(0, 32, 1);

            //Block 2
            for (int i = 3; i < 13; i++)
            {
                levelStage.setTile(2, 0, i);
            }
            levelStage.setTile(0, 1, 7);
            levelStage.setTile(0, 2, 7);
            for (int i = 6; i < 10; i++)
            {
                levelStage.setTile(0, i, 7);
            }
            levelStage.setTile(2, 10, 7);
            levelStage.setTile(2, 10, 6);
            for (int i = 11; i < 22; i++)
            {
                levelStage.setTile(0, i, 6);
            }
            levelStage.setTile(2, 22, 7);
            levelStage.setTile(2, 22, 6);
            levelStage.setTile(2, 23, 7);
            levelStage.setTile(2, 23, 8);
            levelStage.setTile(0, 24, 8);
            levelStage.setTile(0, 26, 7);
            levelStage.setTile(2, 27, 7);
            levelStage.setTile(2, 27, 6);
            levelStage.setTile(2, 25, 7);
            levelStage.setTile(2, 25, 8);
            levelStage.setTile(2, 23, 9);

            levelStage.setTile(0, 28, 6);
            levelStage.setTile(0, 29, 6);
            levelStage.setTile(2, 30, 7);
            levelStage.setTile(2, 30, 6);
            levelStage.setTile(0, 31, 7);
            levelStage.setTile(2, 32, 7);
            levelStage.setTile(2, 32, 6);
            levelStage.setTile(2, 32, 5);

            for (int i = 33; i < 37; i++)
            {
                levelStage.setTile(0, i, 6);
            }
            for (int i = 1; i < 7; i++)
            {
                 levelStage.setTile(2, 37, i);
            }

            //Block 3
            for (int i = 2; i < 9; i++)
            {
                levelStage.setTile(0, i, 12);
            }
            levelStage.setTile(2, 9, 12);
            levelStage.setTile(2, 9, 11);
            levelStage.setTile(0, 10, 11);
            levelStage.setTile(0, 11, 11);

            levelStage.setTile(0, 13, 11);
            levelStage.setTile(0, 14, 11);
            levelStage.setTile(2, 15, 11);
            levelStage.setTile(2, 15, 10);

            for (int i = 16; i < 24; i++)
            {
                levelStage.setTile(0, i, 10);
            }
            levelStage.setTile(2, 17, 9);
            levelStage.setTile(2, 17, 8);
            levelStage.setTile(2, 17, 7);
            levelStage.setTile(2, 24, 10);
            levelStage.setTile(2, 24, 11);
            levelStage.setTile(2, 24, 12);
            for (int i = 12; i < 16; i++)
            {
                levelStage.setTile(2, 25, i);
            }

            //Block 4
            for (int i = 12; i < 18; i++)
            {
                levelStage.setTile(2, 1, i);
            }
            for (int i = 2; i < 6; i++)
            {
                levelStage.setTile(0, i, 17);
            }
            for (int i = 9; i < 13; i++)
            {
                levelStage.setTile(0, i, 17);
            }
            levelStage.setTile(2, 13, 17);
            levelStage.setTile(2, 13, 16);
            levelStage.setTile(2, 13, 15);
            levelStage.setTile(2, 13, 14);
            levelStage.setTile(2, 13, 13);
            levelStage.setTile(2, 13, 12);
            levelStage.setTile(2, 14, 14);
            levelStage.setTile(2, 14, 13);
            levelStage.setTile(2, 14, 12);

            //Block 5
            levelStage.setTile(2, 5, 18);
            levelStage.setTile(2, 5, 19);
            levelStage.setTile(2, 5, 20);
            levelStage.setTile(2, 5, 21);
            for (int i = 1; i < 28; i++)
            {
                levelStage.setTile(0, i, 22);
            }
            for (int i = 29; i < 39; i++)
            {
                levelStage.setTile(0, i, 22);
            }
            for (int i = 26; i < 39; i++)
            {
                levelStage.setTile(0, i, 15);
            }
            for (int i = 15; i < 23; i++)
            {
                levelStage.setTile(2, 39, i);
            }
            levelStage.setTile(2, 16, 17);
            for (int i = 17; i < 23; i++)
            {
                levelStage.setTile(0, i, 17);
            }
            levelStage.setTile(2, 22, 18);
            levelStage.setTile(2, 22, 19);
            levelStage.setTile(2, 22, 20);
            levelStage.setTile(2, 22, 21);


            //Block 6
            for (int i = 1; i < 4; i++)
            {
                levelStage.setTile(0, i, 26);
            }
            for (int i = 7; i < 30; i++)
            {
                levelStage.setTile(0, i, 26);
            }
            for (int i = 22; i < 31; i++)
            {
                levelStage.setTile(2, 0, i);
            }
            for (int i = 23; i < 26; i++)
            {
                levelStage.setTile(2, 29, i);
            }
            for (int i = 5; i < 26; i++)
            {
                levelStage.setTile(0, i, 30);
            }
            for (int i = 27; i < 31; i++)
            {
                levelStage.setTile(2, 26, i);
            }

            base.setStage();
        }
        protected override void setEnemies()
        {
            Knife[] knife = new Knife[5];
            Bat[] bat = new Bat[6];

            //knife[0] = new Knife(game, spriteBatch, levelStage,24,28,stage);
            //knife[1] = new Knife(game, spriteBatch, levelStage, 1, 24, stage);
            //knife[2] = new Knife(game, spriteBatch, levelStage, 30, 18, stage);
            //knife[3] = new Knife(game, spriteBatch, levelStage, 20, 20, stage);
            //knife[4] = new Knife(game, spriteBatch, levelStage, 2, 14, stage);

            //bat[0] = new Bat(game, spriteBatch, levelStage, 18, 29, stage);
            //bat[1] = new Bat(game, spriteBatch, levelStage, 30, 21, stage);
            //bat[2] = new Bat(game, spriteBatch, levelStage, 17, 16, stage);
            //bat[3] = new Bat(game, spriteBatch, levelStage, 6, 21, stage);
            //bat[4] = new Bat(game, spriteBatch, levelStage, 3, 11, stage);
            //bat[5] = new Bat(game, spriteBatch, levelStage, 13, 5, stage);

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
            Switch[] switches = new Switch[7];
            SlideDoor[] doors = new SlideDoor[7];

            doors[0] = new SlideDoor(game, spriteBatch, levelStage, 32, 2, 3, false, true, false, Color.Gray, false);
            doors[1] = new SlideDoor(game, spriteBatch, levelStage, 3, 7, 3, false, false, false, Color.Gray, false);
            doors[2] = new SlideDoor(game, spriteBatch, levelStage, 6, 17, 3, false, false, false, Color.Gray, false);
            doors[3] = new SlideDoor(game, spriteBatch, levelStage, 16, 18, 4, false, true, false, Color.Gray, false);
            doors[4] = new SlideDoor(game, spriteBatch, levelStage, 27, 16, 6, false, true, false, Color.Gray, false);
            doors[5] = new SlideDoor(game, spriteBatch, levelStage, 4, 26, 3, false, false, false, Color.Gray, false);
            doors[6] = new SlideDoor(game, spriteBatch, levelStage, 19, 27, 3, false, true, false, Color.Gray, false);

            switches[0] = new Switch(game, spriteBatch, levelStage, 21, 1, Direction.down, SwitchType.full, 0, false);
            switches[1] = new Switch(game, spriteBatch, levelStage, 2, 8, Direction.down, SwitchType.full, 0, false);
            switches[2] = new Switch(game, spriteBatch, levelStage, 18, 18, Direction.down, SwitchType.full, 0, false);
            switches[3] = new Switch(game, spriteBatch, levelStage, 13, 18, Direction.down, SwitchType.full, 0, false);
            switches[4] = new Switch(game, spriteBatch, levelStage, 35, 16, Direction.down, SwitchType.full, 0, false);
            switches[5] = new Switch(game, spriteBatch, levelStage, 22, 27, Direction.down, SwitchType.full, 0, false);
            switches[6] = new Switch(game, spriteBatch, levelStage, 16, 27, Direction.down, SwitchType.full, 0, false);

            for (int i = 0; i < 7; i++)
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
            Entrance = new ArcadeDoor(game, spriteBatch, 1, 30, 4, this);
            Exit.Add(new ArcadeDoor(game, spriteBatch, 33, 1, 4, this));

            base.setPrompts();
        }
    }
}
