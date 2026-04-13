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
    class Area : Microsoft.Xna.Framework.DrawableGameComponent
    {
        public Game game;
        public SpriteBatch spriteBatch;
        public Data data;
        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        Pause.MainMenu pause;

        Texture2D background;
        Texture2D cursor1;
        Texture2D cursor2;
        public Vector2 bgMove = new Vector2(0,0);
        public Vector2 crMove1 = new Vector2(0, 0);
        public Vector2 crMove2 = new Vector2(0, 0);
        public Rectangle cursorRec = new Rectangle(0, 0, 50, 50);

        public int Delay = 4;
        int speed = 400;
        public List<bool[]> command = new List<bool[]>();

        public List<Layers.SelectIcon> icons = new List<Layers.SelectIcon>();
        public bool intersect = false;
        public int selectDelay = 3;
        public bool selected = false;
        public int selectedIndex = 0;
        public bool allowControls = true;
        float scale = 1;
        

        public Area(Game game, SpriteBatch spriteBatch,Data data, Texture2D background)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.data = data;
            this.background = background;
            this.cursor1 = game.Content.Load<Texture2D>("Cursor1");
            this.cursor2 = game.Content.Load<Texture2D>("Cursor2");
        }
        private bool CheckKey(Keys theKey)
        {
            return //keyboardState.IsKeyUp(theKey) &&
            oldKeyboardState.IsKeyDown(theKey);
        }
        private bool CheckKeyPress(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
            oldKeyboardState.IsKeyDown(theKey);
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();

            if (pause != null && pause.done)
            {
                allowControls = true;
                pause = null;
            }

            if (allowControls)
            {
                if (CheckKeyPress(Keys.X))
                {
                    allowControls = false;
                    pause = new Pause.MainMenu(game, spriteBatch);
                    game.Components.Add(pause);
                }

                #region moving controls
                if (CheckKey(Keys.Up) || CheckKey(Keys.Down) || CheckKey(Keys.Left) || CheckKey(Keys.Right))
                {
                    bool bgMovingUp = false;
                    bool bgMovingDown = false;
                    bool bgMovingLeft = false;
                    bool bgMovingRight = false;

                    bool up = false;
                    bool down = false;
                    bool left = false;
                    bool right = false;

                    if (CheckKey(Keys.Up))
                    {
                        if (crMove2.Y < -120 && bgMove.Y < (background.Height - 490) / 2)
                        {
                            bgMove += new Vector2(0, +speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            bgMovingUp = true;
                            up = true;
                        }
                        else if (crMove2.Y > -210)
                        {
                            crMove2 += new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            up = true;
                        }
                        else
                        {
                            up = false;
                        }
                    }
                    if (CheckKey(Keys.Down))
                    {
                        if (crMove2.Y > 120 && bgMove.Y > -(background.Height - 490) / 2)
                        {
                            bgMove += new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            bgMovingDown = true;
                            down = true;
                        }
                        else if (crMove2.Y < 210)
                        {
                            crMove2 += new Vector2(0, +speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            down = true;
                        }
                        else
                        {
                            down = false;
                        }
                    }
                    if (CheckKey(Keys.Left))
                    {
                        if (crMove2.X < -200 && bgMove.X < (background.Width - 650) / 2)
                        {
                            bgMove += new Vector2(+speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            bgMovingLeft = true;
                            left = true;
                        }
                        else if (crMove2.X > -290)
                        {
                            crMove2 += new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            left = true;
                        }
                        else
                        {
                            left = false;
                        }
                    }
                    if (CheckKey(Keys.Right))
                    {
                        if (crMove2.X > 200 && bgMove.X > -(background.Width - 650) / 2)
                        {
                            bgMove += new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            bgMovingRight = true;
                            right = true;
                        }
                        else if (crMove2.X < 290)
                        {
                            crMove2 += new Vector2(+speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            right = true;
                        }
                        else
                        {
                            right = false;
                        }
                    }
                    if (Delay != 0)
                    {
                        if (bgMovingDown)
                        {
                            crMove1 += new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        }
                        if (bgMovingUp)
                        {
                            crMove1 += new Vector2(0, +speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        }
                        if (bgMovingRight)
                        {
                            crMove1 += new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        }
                        if (bgMovingLeft)
                        {
                            crMove1 += new Vector2(+speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        }

                        bool[] directions = { up, down, left, right };
                        command.Add(directions);
                        Delay--;
                    }
                    selectDelay = 1;
                }


                if ((Delay == 0 || (!CheckKey(Keys.Up) && !CheckKey(Keys.Down) && !CheckKey(Keys.Left) && !CheckKey(Keys.Right) && Delay < 4)))
                {
                    if (command[0][1])
                    {
                        crMove1 += new Vector2(0, +speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (command[0][0])
                    {
                        crMove1 += new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (command[0][3])
                    {
                        crMove1 += new Vector2(+speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (command[0][2])
                    {
                        crMove1 += new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    command.RemoveAt(0);
                    Delay++;
                }
                #endregion
                #region select
                intersect = false;
                for (int i = 0; i < icons.Count; i++)
                {
                    icons[i].bgMove = bgMove;

                    if (cursorRec.Intersects(icons[i].iconRec))
                    {
                        intersect = true;
                        if (selectDelay != 0)
                        {
                            selectDelay--;
                        }
                        else
                        {
                            crMove1 = icons[i].position - new Vector2(320, 240) + bgMove;
                            crMove2 = icons[i].position - new Vector2(320, 240) + bgMove;
                            selected = true;
                            selectedIndex = i;
                            Delay = 4;
                            command = new List<bool[]>();
                        }
                    }
                }
                if (!intersect)
                {
                    selectDelay = 3;
                    selected = false;
                }

                if (CheckKeyPress(Keys.Z) && selected)
                {
                    SelectOption();
                    allowControls = false;
                }

                #endregion
            }

            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }
        public virtual void SelectOption()
        {
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            Vector2 bgCenter = new Vector2((float)Math.Round((double)background.Width / 2), (float)Math.Round((double)background.Height / 2));
            spriteBatch.Draw(background, new Vector2(320,240) + bgMove, null, Color.White, 0,bgCenter, 1, SpriteEffects.None, 1);

            spriteBatch.Draw(cursor1, new Vector2(320, 240) + crMove1, null, Color.White, 0, new Vector2(25, 25), 1, SpriteEffects.None, 1);

            if (intersect)
            {
                scale = 2;
            }
            else
            {
                scale = 1;
            }
            spriteBatch.Draw(cursor2, new Vector2(320, 240) + crMove2, null, Color.White, 0, new Vector2(25, 25), scale, SpriteEffects.None, 1);
            cursorRec.X = 320 + (int) crMove2.X - 25;
            cursorRec.Y = 240 + (int) crMove2.Y - 25;

            spriteBatch.End();
        }
    }
}
