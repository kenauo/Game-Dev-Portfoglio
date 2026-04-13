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
    class ArcadeLevel : LevelBase
    {
        private ArcadeDoor entrance;
        private List<ArcadeDoor> exit = new List<ArcadeDoor>();
        protected int stage, currentFloor;

        public ArcadeLevel(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, int currentFloor)
            : base(game, spriteBatch, startX, startY)
        {
            this.stage = stage;

            //if (powerUps != null)
            //{
            //    this.HPpowerUp1 = powerUps[0];
            //    this.DefPowerUp = powerUps[1];
            //    this.AttPowerUp = powerUps[2];
            //}
            this.currentFloor = currentFloor;
        }

        protected override void setPrompts()
        {
            prompts.Add(entrance);
            for (int i = 0; i < exit.Count; i++)
            {
                prompts.Add(exit[i]);
            }
            base.setPrompts();
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            spriteBatch.Begin();

            //spriteBatch.DrawString(baseFont, "Current Floor: " + currentFloor.ToString(), new Vector2(650, 10), Color.White);

            spriteBatch.End();
        }

        public ArcadeDoor Entrance
        {
            get { return entrance; }
            set { entrance = value; }
        }
        public List<ArcadeDoor> Exit
        {
            get { return exit; }
            set { exit = value; }
        }
    }
}
