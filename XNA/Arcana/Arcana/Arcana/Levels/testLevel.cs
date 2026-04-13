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
using Arcana.Prompts;
using Arcana.Obstacles;

namespace Arcana.Levels
{
    class testLevel : LevelBase
    {
        public testLevel(Game game, SpriteBatch spriteBatch, int startX, int startY)
            : base(game, spriteBatch, startX, startY)
        {
            loadhud = false;
            //empty constructor
        }

        protected override void setStage()
        {
            levelStage.setTile(0, -7, 1);
            levelStage.setTile(0, -6, 1);
            levelStage.setTile(0, -5, 1);
            levelStage.setTile(0, -4, 1);
            levelStage.setTile(0, -3, 1);
            levelStage.setTile(0, -2, 1);
            levelStage.setTile(0, -1, 1);
            levelStage.setTile(0, 0, 1);
            levelStage.setTile(0, 1, 1);
            levelStage.setTile(0, 2, 1);
            levelStage.setTile(0, 3, 1);
            levelStage.setTile(0, 4, 1);
            levelStage.setTile(0, 5, 1);
            levelStage.setTile(1, -7, 2);
            levelStage.setTile(1, -7, 3);
            levelStage.setTile(1, -7, 4);
            levelStage.setTile(1, -7, 5);
            levelStage.setTile(1, -7, 6);
            levelStage.setTile(1, -7, 7);
            levelStage.setTile(1, -7, 8);
            levelStage.setTile(1, -7, 9);
            levelStage.setTile(1, -7, 10);
            levelStage.setTile(2, 5, 2);
            levelStage.setTile(2, 5, 3);
            levelStage.setTile(2, 5, 4);
            levelStage.setTile(2, 5, 5);
            levelStage.setTile(2, 5, 6);
            levelStage.setTile(2, 5, 7);
            levelStage.setTile(2, 5, 8);
            levelStage.setTile(2, 5, 9);
            levelStage.setTile(2, 5, 10);
            levelStage.setTile(0, -7, 11);
            levelStage.setTile(0, -6, 11);
            levelStage.setTile(0, -5, 11);
            levelStage.setTile(0, -4, 11);
            levelStage.setTile(0, -3, 11);
            levelStage.setTile(0, -2, 11);
            levelStage.setTile(0, -1, 11);
            levelStage.setTile(0, 0, 11);
            levelStage.setTile(0, 1, 11);
            levelStage.setTile(0, 2, 11);
            levelStage.setTile(0, 3, 11);
            levelStage.setTile(0, 4, 11);
            levelStage.setTile(0, 5, 11);
            base.setStage();
        }
        protected override void setInteractables()
        {
            base.setInteractables();
        }
        protected override void setObstacles()
        {
            base.setObstacles();
        }
        protected override void setEnemies()
        {
            Knife enemy0 = new Knife(game, spriteBatch, levelStage,obstacles, -6, 9, 3, 1, 1, 1);
            enemy0.setStats(new Object[] { 3, 6, true, ShotType.Normal, 4, false, true, 400 });
            enemies.Add(enemy0);
            Knife enemy1 = new Knife(game, spriteBatch, levelStage, obstacles, 4, 9, 3, 1, 1, 1);
            enemy1.setStats(new Object[] { 3, 6, false, ShotType.Normal, 4, true, true, 400 });
            enemies.Add(enemy1);
            Bat enemy2 = new Bat(game, spriteBatch, levelStage, obstacles, -6, 10, 1, 1, 1, 1);
            enemy2.setStats(new Object[] { 5, AttackType.Swoop, SplitType.None });
            enemies.Add(enemy2);
            Bat enemy3 = new Bat(game, spriteBatch, levelStage, obstacles, 4, 10, 1, 1, 1, 1);
            enemy3.setStats(new Object[] { 5, AttackType.Home, SplitType.None });
            enemies.Add(enemy3);
            base.setEnemies();
        }



    }
}
