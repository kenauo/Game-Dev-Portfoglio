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

namespace DistortionProject.DT
{
    class TimeTR : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Data data;

        SpriteFont font;
        Texture2D background;
        Texture2D highlight;
        int tranceparency = 0;
        public bool fade = true;
        public bool timeIn = true;
        public bool finished = false;
        bool pause = false;
        int delay = 0;
        float timer = 0f;
        float interval = 60f;
        String currentTime;
        String nextTime;
        Vector2 oldPosition = new Vector2(320, 240);
        Vector2 newPosition = new Vector2(320, 200);
        Vector2 oldOrigin = new Vector2(0,15);
        Vector2 newOrigin = new Vector2(0,15);
        Rectangle boxPos = new Rectangle(440, 220, 180, 40);
        TimeOfDay next;


        public TimeTR(Game game, SpriteBatch spriteBatch,Data data, TimeOfDay next)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.data = data;
            this.DrawOrder = 6;
            this.next = next;
            font = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");
            highlight = game.Content.Load<Texture2D>("WhiteDot");
            game.Components.Add(this);
            FadeOut();
            background = game.Content.Load<Texture2D>("Transition");

            if (data.Time == TimeOfDay.EarlyMorning)
            {
                currentTime = "Early Morning";
            }
            else if (data.Time == TimeOfDay.AfterSchool)
            {
                currentTime = "After School";
            }
            else
            {
                currentTime = data.Time.ToString();
            }

            for (int i = 0; i < currentTime.ToCharArray().Length; i++)
            {
                oldOrigin.X += 5;
            }


            if (next == TimeOfDay.EarlyMorning)
            {
                nextTime = "Early Morning";
            }
            else if (next == TimeOfDay.AfterSchool)
            {
                nextTime = "After School";
            }
            else
            {
                nextTime = next.ToString();
            }

            for (int i = 0; i < nextTime.ToCharArray().Length; i++)
            {
                newOrigin.X += 5;
            }
        }

        public void FadeOut()
        {
            tranceparency = 10;
            fade = true;
        }
        public void OldTime()
        {
            tranceparency = 0;
            timeIn = true;
        }
        public void FadeIn()
        {
            fade = false;
        }
        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;

            if (timer > interval)
            {
                if (fade && timeIn)
                {
                    if (tranceparency > 0)
                    {
                        tranceparency--;
                    }
                    else
                    {
                        this.DrawOrder = 6;
                        OldTime();
                    }
                }
                else if (!fade)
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

                if (pause && delay < 20)
                {
                    delay++;
                }

                timer = 0;
            }

            if (tranceparency == 0 && timeIn)
            {
                if (boxPos.X > 230)
                {
                    boxPos.X -= 30;
                    pause = true;
                }
                else if (delay == 20 && oldPosition.Y < 280)
                {
                    oldPosition.Y += 5;
                }
                else if(delay == 20)
                {
                    timeIn = false;
                    delay = 0;
                }
            }
            else if (tranceparency == 0)
            {
                if (newPosition.Y < 240)
                {
                    newPosition.Y += 5;
                }
                else if (delay == 20 && boxPos.X > 140)
                {
                    boxPos.X -= 30;
                }
                else if (delay == 20)
                {
                    boxPos.X -= 30;
                    FadeIn();
                    data.Time = next;
                }
            }


            base.Update(gameTime);
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            spriteBatch.Draw(background, new Rectangle(0, 0, 640, 480), new Rectangle(tranceparency, 0, 1, 1), Color.White);

            if (tranceparency == 0)
            {
                spriteBatch.Draw(highlight, boxPos, Color.Red);

                if (timeIn)
                {
                    spriteBatch.DrawString(font, currentTime, oldPosition, Color.White, 0, oldOrigin, 1, SpriteEffects.None, 0);
                }
                else
                {
                    spriteBatch.DrawString(font, nextTime, newPosition, Color.White, 0, newOrigin, 1, SpriteEffects.None, 0);
                }
            }

            

            spriteBatch.End();
        }
    }
}
