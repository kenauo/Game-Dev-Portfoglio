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
using Arcana.Dialogue;
using Arcana.Levels;

namespace Arcana.Plans
{
    class DemoPlan : PlanBase
    {
        public DemoPlan(Game game, SpriteBatch spritebatch, int targetIndex)
            : base(game, spritebatch, targetIndex)
        {
            //Empty
        }

        protected override void setTargets()
        {
            targets.Add(new PlanTarget(game, spriteBatch, iconRed, new Vector2(0, 0)));
            targets.Add(new PlanTarget(game, spriteBatch, iconRed, new Vector2(0, -220)));
            targets.Add(new PlanTarget(game, spriteBatch, iconRed, new Vector2(290, 0)));

            targets[0].Up = targets[1];
            targets[0].Right = targets[2];

            targets[1].Down = targets[0];
            targets[2].Left = targets[0];

            LevelBase tutorial = new tutorial(game, spriteBatch, 22, 31);
            LevelBase level = new testLevel(game, spriteBatch, 0, 0);
            //LevelBase bonus = new BonusLevel(game, spriteBatch, 6, 30,2,null,3,0);
            DialogueBlock message2 = new DialogueBlock("", "Bloop.", Color.Black);
            targets[0].setLevel(tutorial);
            targets[1].setLevel(level);
            //targets[2].setLevel(bonus);
            targets[2].startArcade();
        }
    }
}
