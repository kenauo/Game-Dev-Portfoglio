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
    class ArcadeChallenge : ArcadeLevel
    {
        public ArcadeChallenge(Game game, SpriteBatch spriteBatch, int startX, int startY, int stage, List<bool[]> powerUps, int currentFloor)
            : base(game, spriteBatch, startX, startY, stage, currentFloor)
        {
        }

        protected override void setStage()
        {
            levelStage.setTile(0, 0, 0);
            levelStage.setTile(0, 0, -1);


            base.setStage();
        }
        protected override void setPrompts()
        {
            Entrance = new ArcadeDoor(game, spriteBatch, 4, 34, 5, this);
            Exit.Add(new ArcadeDoor(game, spriteBatch, 4, 0, 5, this));

            base.setPrompts();
        }
    }
}
