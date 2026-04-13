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
    enum DialogSpritePosition { Left, Center, Right}

    class DialogSprite : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Texture2D sprite;

        DialogSpritePosition Position = DialogSpritePosition.Left;
        Vector2 Pos = new Vector2(0, 200);
        public bool flip = false;
        bool entering;
        int enterDelay = 100;
        SpriteEffects spriteFlip = SpriteEffects.None;

        public DialogSprite(Game game, SpriteBatch spriteBatch, Texture2D sprite)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.sprite = sprite;
            this.DrawOrder = 2;
            this.Visible = false;
            this.Pos.Y = 480 - sprite.Height;
        }
        public void enter(DialogSpritePosition Position)
        {
            this.Position = Position;
            switch (Position)
            {
                case DialogSpritePosition.Left:
                    {
                        Pos.X = 0;
                        Pos.X -= enterDelay;
                        break;
                    }
                case DialogSpritePosition.Center:
                    {
                        Pos.X = 210;
                        Pos.Y += enterDelay;
                        break;
                    }
                case DialogSpritePosition.Right:
                    {
                        Pos.X = 420;
                        Pos.X += enterDelay;
                        break;
                    }
                default:
                    break;
            }
            entering = true;
            this.Visible = true;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            if (entering)
            {
                switch (Position)
                {
                    case DialogSpritePosition.Left:
                        {
                            Pos.X += 10;
                            break;
                        }
                    case DialogSpritePosition.Center:
                        {
                            Pos.Y -= 10;
                            break;
                        }
                    case DialogSpritePosition.Right:
                        {
                            Pos.X -= 10;
                            break;
                        }
                    default:
                        break;
                }
                if (enterDelay > 10)
                {
                    enterDelay -= 10;
                }
                else
                {
                    enterDelay = 100;
                    entering = false;
                }
            }

            if (flip)
            {
                spriteFlip = SpriteEffects.FlipHorizontally;
            }
            else
            {
                spriteFlip = SpriteEffects.None;
            }


            spriteBatch.Draw(sprite, Pos, null, Color.White, 0, new Vector2(0, 0), 1, spriteFlip, 1);
            spriteBatch.End();
        }
    }
}
