using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace DistortionProject.Layers
{
    class Background : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Texture2D background;

        bool flip = false;
        SpriteEffects spriteFlip = SpriteEffects.None;

        public Background(Game game, SpriteBatch spriteBatch, Texture2D background)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.background = background;
            this.DrawOrder = 1;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            if (flip)
            {
                spriteFlip = SpriteEffects.FlipHorizontally;
            }
            else
            {
                spriteFlip = SpriteEffects.None;
            }

            spriteBatch.Draw(background, new Vector2(0, 0), null, Color.CornflowerBlue, 0, new Vector2(0, 0), 1, spriteFlip, 1);

            spriteBatch.End();
        }
    }
}
