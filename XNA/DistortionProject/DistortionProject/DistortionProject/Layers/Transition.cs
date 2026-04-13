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
    class Transition : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Texture2D background;
        int tranceparency = 0;
        public bool fade = true;
        public bool finished = false;
        float timer = 0f;
        float interval = 50f;

        DrawableGameComponent remove;
        DrawableGameComponent add;

        public Transition(Game game, SpriteBatch spriteBatch,DrawableGameComponent remove, DrawableGameComponent add)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.DrawOrder = 6;
            this.remove = remove;
            this.add = add;
            game.Components.Add(this);
            FadeOut();
            background = game.Content.Load<Texture2D>("Transition");
        }

        public void FadeOut()
        {
            tranceparency = 10;
            fade = true;
        }
        public void FadeIn()
        {
            tranceparency = 0;
            fade = false;
        }

        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (timer > interval)
            {
                if (fade)
                {
                    if (tranceparency > 0)
                    {
                        tranceparency--;
                    }
                    else
                    {
                        game.Components.Remove(remove);
                        game.Components.Add(add);
                        this.DrawOrder = 6;
                        FadeIn();
                    }
                }
                else
                {
                    if (tranceparency < 10)
                    {
                        tranceparency++;
                    }
                    else
                    {
                        game.Components.Remove(this);
                        finished = true;
                    }
                }
                timer = 0;
            }
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            spriteBatch.Draw(background,new Rectangle(0,0,640,480),new Rectangle(tranceparency,0,1,1),Color.Red);
            spriteBatch.End();
        }

    }
}
