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

namespace Arcana.Prompts
{
    enum PowerUpType { HP, ATT, DEF };

    class PowerUp : PromptBase
    {
        private SpriteBatch spriteBatch;
        private LevelBase level;
        private PowerUpType powerType;
        private int stage;
        private Texture2D powerUpPic;


        public PowerUp(Game game, int xGrid, int yGrid, SpriteBatch spriteBatch,int stage, LevelBase level, PowerUpType powerType)
            : base(game, xGrid, yGrid, true)
        {
            this.spriteBatch = spriteBatch;
            this.level = level;
            this.powerType = powerType;
            this.stage = stage;

            switch (powerType)
            {
                case PowerUpType.HP:
                    this.powerUpPic = game.Content.Load<Texture2D>("Level\\HPup");
                    break;
                case PowerUpType.ATT:
                    this.powerUpPic = game.Content.Load<Texture2D>("Level\\Att");
                    break;
                case PowerUpType.DEF:
                    this.powerUpPic = game.Content.Load<Texture2D>("Level\\Def");
                    break;
                default:
                    break;
            }
            
            this.Activated = true;
        }

        private void prompt()
        {
            switch (powerType)
            {
                //case PowerUpType.HP:
                //    level.HPpowerUp1[stage - 1] = true;
                //    level.refreshHP(true);
                //    break;
                //case PowerUpType.ATT:
                //    level.AttPowerUp[stage - 1] = true;
                //    break;
                //case PowerUpType.DEF:
                //    level.DefPowerUp[stage - 1] = true;
                //    break;
                //default:
                //    break;
            }
            if (disable)
            {
                this.Activated = false;
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (Activated && level.Player.HitBox.Intersects(promptRec))
            {
                prompt();
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            if (Activated)
            {
                spriteBatch.Draw(powerUpPic, new Vector2(promptRec.X, promptRec.Y) + level.Player.StageOffset, Color.White);
            }

            spriteBatch.End();
        }
    }
}
