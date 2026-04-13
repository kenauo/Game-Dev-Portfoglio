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

namespace Arcana.Interface
{
    class LevelHUD : DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;
        private SpriteFont baseFont;

        private Color baseColor = Color.White;
        private int currentEmblem = 0;

        //HP
        private int maxHP, currentHP;

        private Texture2D clockBase, minute, hour, part,dot;
        private Vector2 mainPos = new Vector2(-70, 70);
        private int partCount = 12, currentAngle = 0, setCounter = 0;
        private const double angle = (Math.PI * 2) / 12;
        private float rotation = 0f, minuteRot = 0f, hourRot = 0f;
        private Rectangle[] hpRecs;
        private Rectangle hpRec = new Rectangle(0, 0, 0, 6), currentHPrec  = new Rectangle(0, 0, 0, 6);
        private Vector2 hpPos = new Vector2();
        private bool hpDone = false;
        private Color hpColor = new Color(0, 255, 0);

        //MP
        private int maxMP, currentMP;

        private Texture2D[] emblems = new Texture2D[3];
        private Vector2 mpPos = new Vector2(110,25);
        private Rectangle mpRec = new Rectangle(0, 0, 0, 15), currentMPrec = new Rectangle(0, 0, 0, 15);
        private bool mpDone = false;
        private Vector2[] emblemPos = { new Vector2(80, -100), new Vector2(67, -100), new Vector2(93, -100) };
        private Vector2[] emblemPos2 = { new Vector2(80, -5), new Vector2(67, 22), new Vector2(93, 22) };
        private Vector2[] emblemPos3 = { new Vector2(), new Vector2(), new Vector2() };
        private float[] emblemScale = { 1, 1, 1 };
        private bool[] emblemSet = { false, false, false,
                                       false,false,false,
                                   false,false,false};
        private Color mpColor = new Color(255, 0, 0);
        private bool switching = false, startLeft = false, startRight = false;

        //Button
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;

        public LevelHUD(Game game, SpriteBatch spriteBatch,int maxHP, int currentHP, int maxMP, int currentMP, int currentEmblem)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;

            this.maxHP = maxHP;
            this.maxMP = maxMP;
            this.currentHP = currentHP;
            this.currentMP = currentMP;
            this.currentEmblem = currentEmblem;

            this.baseFont = game.Content.Load<SpriteFont>("Fonts\\testFont");

            Initialize();
        }


        public override void Initialize()
        {
            clockBase = game.Content.Load<Texture2D>("Interface\\ClockBase");
            minute = game.Content.Load<Texture2D>("Interface\\Minute");
            hour = game.Content.Load<Texture2D>("Interface\\Hour");
            part = game.Content.Load<Texture2D>("Interface\\HPpart");
            dot = game.Content.Load<Texture2D>("Dot");

            hpRecs = new Rectangle[partCount];

            for (int i = 0; i < partCount; i++)
            {
                hpRecs[i] = new Rectangle(0, 0, part.Width, part.Height);
            }


            emblems[0] = game.Content.Load<Texture2D>("Interface\\Emblem1");
            emblems[1] = game.Content.Load<Texture2D>("Interface\\Emblem2");
            emblems[2] = game.Content.Load<Texture2D>("Interface\\Emblem3");
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            if (!hpDone)
            {
                HPupdate();
            }
            else if (!mpDone)
            {
                MPupdate();
            }
            else
            {
                minuteRot += 0.06f;
                hourRot += 0.005f;
                controls();
            }

            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(clockBase, mainPos, null, Color.White, 0, new Vector2(clockBase.Width / 2, clockBase.Height / 2), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(hour, mainPos, null, Color.White, hourRot, new Vector2(hour.Width / 2, hour.Height / 2), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(minute, mainPos, null, Color.White, minuteRot, new Vector2(minute.Width / 2, minute.Height / 2), 1, SpriteEffects.None, 0);
            if (!hpDone)
            {
                for (int i = 0; i < partCount; i++)
                {
                    spriteBatch.Draw(part, mainPos, hpRecs[i], hpColor,
                        (float)((angle / -2) - (angle * i)) + rotation + (float)(currentAngle * angle),
                        new Vector2(part.Width / 2, 50), 1, SpriteEffects.None, 0);
                }
            }
            spriteBatch.Draw(dot, mainPos + hpPos, hpRec, baseColor, 0,
                    new Vector2(0, 47), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(dot, mainPos + hpPos, currentHPrec, hpColor, 0,
                    new Vector2(0, 47), 1, SpriteEffects.None, 0);


            spriteBatch.Draw(emblems[0], mainPos + emblemPos[0] + emblemPos3[0], null, Color.White, 0, new Vector2(emblems[0].Width / 2, emblems[0].Height / 2), emblemScale[0], SpriteEffects.None, 0);
            spriteBatch.Draw(emblems[1], mainPos + emblemPos[1] + emblemPos3[1], null, Color.White, 0, new Vector2(emblems[1].Width / 2, emblems[1].Height / 2), emblemScale[1], SpriteEffects.None, 0);
            spriteBatch.Draw(emblems[2], mainPos + emblemPos[2] + emblemPos3[2], null, Color.White, 0, new Vector2(emblems[2].Width / 2, emblems[2].Height / 2), emblemScale[2], SpriteEffects.None, 0);
            spriteBatch.Draw(dot, mainPos + mpPos, mpRec, baseColor, 0,
                    new Vector2(0, 47), 1, SpriteEffects.None, 0);
            spriteBatch.Draw(dot, mainPos + mpPos, currentMPrec, mpColor, 0,
                new Vector2(0, 47), 1, SpriteEffects.None, 0);


            //Text

            spriteBatch.DrawString(baseFont, currentHP + "/" + maxHP, new Vector2(220,18),Color.Blue);
            spriteBatch.DrawString(baseFont, currentMP + "/" + maxMP, new Vector2(220,42), Color.Blue);

            spriteBatch.End();
        }

        private void HPupdate()
        {
            if (mainPos.X != 70)
            {
                mainPos.X += 5;
            }
            else if (currentAngle < partCount)
            {
                rotation += (float)angle / 10;
                hpRecs[currentAngle].Width -= 2;
                hpRec.Width += 2;
                if (currentHPrec.Width < (int)Math.Round((float)(((float)(20 * partCount) / maxHP)) * currentHP))
                {
                    currentHPrec.Width += 2;
                }
                else
                {
                    currentHPrec.Width = (int)Math.Round((float)(((float)(20 * partCount) / maxHP)) * currentHP);
                }

                if (rotation >= angle)
                {
                    currentAngle++;
                    rotation = 0;
                }
            }
            else if (setCounter < 18)
            {
                hpPos.X += 3;
                if (!IsOdd(setCounter))
                {
                    hpRec.Height += 1;
                    currentHPrec.Height += 1;
                }
                setCounter++;
            }
            else
            {
                hpDone = true;
            }
        }
        private void MPupdate()
        {
            if (!emblemSet[0])
            {
                if (!emblemSet[3])
                {
                    if (emblemPos[0].Y < emblemPos2[0].Y)
                    {
                        emblemPos[0].X += 1;
                        emblemPos[0].Y += 5;
                    }
                    else
                    {
                        emblemSet[3] = true;
                    }
                }
                else if (!emblemSet[6])
                {
                    if (emblemPos[0].Y > emblemPos2[0].Y - 40)
                    {
                        emblemPos[0].X -= 1;
                        emblemPos[0].Y -= 3;
                    }
                    else
                    {
                        emblemSet[6] = true;
                    }
                }
                else 
                {
                    if (emblemPos[0].X > emblemPos2[0].X)
                    {
                        emblemPos[0].X -= 1;
                    }
                    else
                    {
                        emblemPos[0].X = emblemPos2[0].X;
                    }
                    if (emblemPos[0].Y < emblemPos2[0].Y)
                    {
                        emblemPos[0].Y += 3;
                    }
                    else
                    {
                        emblemPos[0].Y = emblemPos2[0].Y;
                    }
                    if (emblemScale[0] > 0.8f)
                    {
                        emblemScale[0] -= 0.02f;
                    }
                    else
                    {
                        emblemScale[0] = 0.8f;
                    }
                    if (emblemPos[0].X <= emblemPos2[0].X
                        && emblemPos[0].Y >= emblemPos2[0].Y
                        && emblemScale[0] <= 0.8f)
                    {
                        emblemSet[0] = true;
                    }
                }
            }
            else if (!emblemSet[1])
            {
                if (!emblemSet[4])
                {
                    if (emblemPos[1].Y < emblemPos2[1].Y)
                    {
                        emblemPos[1].X += 1;
                        emblemPos[1].Y += 5;
                    }
                    else
                    {
                        emblemSet[4] = true;
                    }
                }
                else if (!emblemSet[7])
                {
                    if (emblemPos[1].Y > emblemPos2[1].Y - 40)
                    {
                        emblemPos[1].X -= 1;
                        emblemPos[1].Y -= 3;
                    }
                    else
                    {
                        emblemSet[7] = true;
                    }
                }
                else
                {
                    if (emblemPos[1].X > emblemPos2[1].X)
                    {
                        emblemPos[1].X -= 1;
                    }
                    else
                    {
                        emblemPos[1].X = emblemPos2[1].X;
                    }
                    if (emblemPos[1].Y < emblemPos2[1].Y)
                    {
                        emblemPos[1].Y += 3;
                    }
                    else
                    {
                        emblemPos[1].Y = emblemPos2[1].Y;
                    }
                    if (emblemScale[1] > 0.35f)
                    {
                        emblemScale[1] -= 0.05f;
                    }
                    else
                    {
                        emblemScale[1] = 0.35f;
                    }
                    if (emblemPos[1].X <= emblemPos2[1].X
                        && emblemPos[1].Y >= emblemPos2[1].Y
                        && emblemScale[1] <= 0.35f)
                    {
                        emblemSet[1] = true;
                    }
                }
            }
            else if (!emblemSet[2])
            {
                if (!emblemSet[5])
                {
                    if (emblemPos[2].Y < emblemPos2[2].Y)
                    {
                        emblemPos[2].X += 1;
                        emblemPos[2].Y += 5;
                    }
                    else
                    {
                        emblemSet[5] = true;
                    }
                }
                else if (!emblemSet[8])
                {
                    if (emblemPos[2].Y > emblemPos2[2].Y - 40)
                    {
                        emblemPos[2].X -= 1;
                        emblemPos[2].Y -= 3;
                    }
                    else
                    {
                        emblemSet[8] = true;
                    }
                }
                else
                {
                    if (emblemPos[2].X > emblemPos2[2].X)
                    {
                        emblemPos[2].X -= 1;
                    }
                    else
                    {
                        emblemPos[2].X = emblemPos2[2].X;
                    }
                    if (emblemPos[2].Y < emblemPos2[2].Y)
                    {
                        emblemPos[2].Y += 3;
                    }
                    else
                    {
                        emblemPos[2].Y = emblemPos2[2].Y;
                    }
                    if (emblemScale[2] > 0.35f)
                    {
                        emblemScale[2] -= 0.05f;
                    }
                    else
                    {
                        emblemScale[1] = 0.35f;
                    }
                    if (emblemPos[2].X <= emblemPos2[2].X
                        && emblemPos[2].Y >= emblemPos2[2].Y
                        && emblemScale[2] <= 0.35f)
                    {
                        emblemSet[2] = true;
                    }
                }
            }
            else if (mpRec.Width < 184)
            {
                mpRec.Width += 2;
                if (currentMPrec.Width < (int)Math.Round((float)(((float)184 / maxMP)) * currentMP))
                {
                    currentMPrec.Width += 2;
                }
                else
                {
                    currentMPrec.Width = (int)Math.Round((float)(((float)184 / maxMP)) * currentMP);
                }
            }
            else
            {
                mpDone = true;
            }
        }
        private void switchLeft()
        {
            if (emblemPos3[1].X < emblemPos2[0].X - emblemPos[1].X)
            {
                emblemPos3[1].X += 1;
            }
            else
            {
                emblemPos3[1].X = emblemPos2[0].X - emblemPos[1].X;
            }
            if (emblemPos3[1].Y > emblemPos2[0].Y - emblemPos[1].Y)
            {
                emblemPos3[1].Y -= 3;
            }
            else
            {
                emblemPos3[1].Y = emblemPos2[0].Y - emblemPos[1].Y;
            }
            if (emblemScale[1] < 0.8f)
            {
                emblemScale[1] += 0.05f;
            }
            else
            {
                emblemScale[1] = 0.8f;
            }


            if (emblemPos3[2].X > emblemPos2[1].X - emblemPos[2].X)
            {
                emblemPos3[2].X -= 3;
            }
            else
            {
                emblemPos3[2].X = emblemPos2[1].X - emblemPos[2].X;
            }
            if (emblemPos3[2].Y < emblemPos2[1].Y - emblemPos[2].Y)
            {
                emblemPos3[2].Y += 2;
            }
            else
            {
                emblemPos3[2].Y = emblemPos2[1].Y - emblemPos[2].Y;
            }
            if (emblemScale[2] > 0.35f)
            {
                emblemScale[2] -= 0.05f;
            }
            else
            {
                emblemScale[2] = 0.35f;
            }


            if (emblemPos3[0].X < emblemPos2[2].X - emblemPos[0].X)
            {
                emblemPos3[0].X += 1;
            }
            else
            {
                emblemPos3[0].X = emblemPos2[2].X - emblemPos[0].X;
            }
            if (emblemPos3[0].Y < emblemPos2[2].Y - emblemPos[0].Y)
            {
                emblemPos3[0].Y += 2;
            }
            else
            {
                emblemPos3[0].Y = emblemPos2[2].Y - emblemPos[0].Y;
            }
            if (emblemScale[0] > 0.35f)
            {
                emblemScale[0] -= 0.05f;
            }
            else
            {
                emblemScale[0] = 0.35f;
            }

            if ((emblemPos3[1] == emblemPos2[0] - emblemPos[1]) &&
                (emblemPos3[2] == emblemPos2[1] - emblemPos[2]) &&
                (emblemPos3[0] == emblemPos2[2] - emblemPos[0]))
            {
                for (int i = 0; i < 3; i++)
                {
                    emblemPos3[i] = new Vector2();
                }
                emblemScale[0] = 0.8f;
                emblemScale[1] = 0.35f;
                emblemScale[2] = 0.35f;

                Texture2D temp = emblems[0];
                emblems[0] = emblems[1];
                emblems[1] = emblems[2];
                emblems[2] = temp;

                switching = false;
                startLeft = false;
            }

        }
        private void switchRight()
        {
            if (emblemPos3[2].X > emblemPos2[0].X - emblemPos[2].X)
            {
                emblemPos3[2].X -= 1;
            }
            else
            {
                emblemPos3[2].X = emblemPos2[0].X - emblemPos[2].X;
            }
            if (emblemPos3[2].Y > emblemPos2[0].Y - emblemPos[2].Y)
            {
                emblemPos3[2].Y -= 3;
            }
            else
            {
                emblemPos3[2].Y = emblemPos2[0].Y - emblemPos[2].Y;
            }
            if (emblemScale[2] < 0.8f)
            {
                emblemScale[2] += 0.05f;
            }
            else
            {
                emblemScale[2] = 0.8f;
            }


            if (emblemPos3[0].X > emblemPos2[1].X - emblemPos[0].X)
            {
                emblemPos3[0].X -= 1;
            }
            else
            {
                emblemPos3[0].X = emblemPos2[1].X - emblemPos[0].X;
            }
            if (emblemPos3[0].Y < emblemPos2[1].Y - emblemPos[0].Y)
            {
                emblemPos3[0].Y += 2;
            }
            else
            {
                emblemPos3[0].Y = emblemPos2[1].Y - emblemPos[0].Y;
            }
            if (emblemScale[0] > 0.35f)
            {
                emblemScale[0] -= 0.05f;
            }
            else
            {
                emblemScale[0] = 0.35f;
            }


            if (emblemPos3[1].X < emblemPos2[2].X - emblemPos[1].X)
            {
                emblemPos3[1].X += 3;
            }
            else
            {
                emblemPos3[1].X = emblemPos2[2].X - emblemPos[1].X;
            }
            if (emblemPos3[1].Y < emblemPos2[2].Y - emblemPos[1].Y)
            {
                emblemPos3[1].Y += 2;
            }
            else
            {
                emblemPos3[1].Y = emblemPos2[2].Y - emblemPos[1].Y;
            }
            if (emblemScale[1] > 0.35f)
            {
                emblemScale[1] -= 0.05f;
            }
            else
            {
                emblemScale[1] = 0.35f;
            }

            if ((emblemPos3[2] == emblemPos2[0] - emblemPos[2]) &&
                (emblemPos3[0] == emblemPos2[1] - emblemPos[0]) &&
                (emblemPos3[1] == emblemPos2[2] - emblemPos[1]))
            {
                for (int i = 0; i < 3; i++)
                {
                    emblemPos3[i] = new Vector2();
                }
                emblemScale[0] = 0.8f;
                emblemScale[1] = 0.35f;
                emblemScale[2] = 0.35f;

                Texture2D temp = emblems[2];
                emblems[2] = emblems[1];
                emblems[1] = emblems[0];
                emblems[0] = temp;

                switching = false;
                startRight = false;
            }

        }
        private void controls()
        {
            if (!switching)
            {
                if (CheckKey(Keys.S) || CheckKey(Buttons.LeftShoulder))
                {
                    switching = true;
                    startLeft = true;

                    if (currentEmblem > 0)
                    {
                        currentEmblem--;
                    }
                    else
                    {
                        currentEmblem = 2;
                    }
                }
                else if (CheckKey(Keys.D) || CheckKey(Buttons.RightShoulder))
                {
                    switching = true;
                    startRight = true;

                    if (currentEmblem < 2)
                    {
                        currentEmblem++;
                    }
                    else
                    {
                        currentEmblem = 0;
                    }
                }
            }
            if (startLeft)
            {
                switchLeft();
            }
            if (startRight)
            {
                switchRight();
            }
        }
        public void refresh(int maxHP, int currentHP, int maxMP, int currentMP)
        {
            if (hpDone)
            {
                this.maxHP = maxHP;
                this.currentHP = currentHP; 
                currentHPrec.Width = (int)Math.Round((float)(((float)(20 * partCount) / maxHP)) * currentHP);
            }
            if (mpDone)
            {
                this.maxMP = maxMP;
                this.currentMP = currentMP;
                currentMPrec.Width = (int)Math.Round((float)(((float)mpRec.Width / maxMP)) * currentMP);
            }
        }

        protected static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }

        private bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        private bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        private bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        private bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        private bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        private bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }

        public bool MpDone
        {
            get { return mpDone; }
            set { mpDone = value; }
        }
        public int CurrentEmblem
        {
            get { return currentEmblem; }
            set { currentEmblem = value; }
        }
    }
}
