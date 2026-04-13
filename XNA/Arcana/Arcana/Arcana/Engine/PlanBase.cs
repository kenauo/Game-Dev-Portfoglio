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

namespace Arcana.Engine
{
    public enum PlanDirection { up, down, left, right };

    class PlanBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;

        //target info
        protected Texture2D iconRed, iconBlue;
        protected List<PlanTarget> targets = new List<PlanTarget>();
        protected PlanTarget currentTarget;
        protected Vector2 targetOffset, nextTargetOffset, movingOffset;
        protected bool intertacting = false;

        //direction info
        protected PlanDirection currentDir;
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;
        protected bool allowControls = true, moving = false;
        protected int move = 5;

        //sprite info
        protected Texture2D character;
        protected Texture2D plan;
        protected float timer = 0f, interval = 100f;
        protected int spriteFrame = 7, spriteWidth = 60, spriteHeight = 60;
        protected Rectangle spriteSourceRect;
        protected Vector2 spritePosition = new Vector2(380, 270), planPosition = new Vector2(-112,-458);

        public PlanBase(Game game, SpriteBatch spriteBatch, int targetIndex)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;

            Initialize();
            setCurrentTarget(targetIndex);
        }

        protected virtual void setTargets()
        {

        }
        public virtual void setCurrentTarget(int index)
        {
            currentTarget = targets[index];
            targetOffset = spritePosition - currentTarget.location;
            targetOffset.Y += ((spriteHeight + currentTarget.icon.Height)/2) + 10;
            targetOffset.X += (Convert.ToInt32(Math.Floor((float)spriteWidth / 3)));
        }


        private void moveTile(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds * 2;
            if (timer > interval)
            {
                spriteFrame++;
                timer = 0f;
            }

            switch (currentDir)
            {
                case PlanDirection.down:
                    {
                        if (spriteFrame >= 9)
                        {
                            spriteFrame = 6;
                        }
                        movingOffset.Y -= move;
                        if (movingOffset.Y < nextTargetOffset.Y)
                        {
                            currentTarget = currentTarget.Down;
                            spriteFrame = 7;
                            endMove();
                        }
                        break;
                    }
                case PlanDirection.up:
                    {
                        if (spriteFrame >= 3)
                        {
                            spriteFrame = 0;
                        }
                        movingOffset.Y += move;
                        if (movingOffset.Y > nextTargetOffset.Y)
                        {
                            currentTarget = currentTarget.Up;
                            spriteFrame = 1;
                            endMove();
                        }
                        break;
                    }
                case PlanDirection.right:
                    {
                        if (spriteFrame >= 6)
                        {
                            spriteFrame = 3;
                        }
                        movingOffset.X -= move;
                        if (movingOffset.X < nextTargetOffset.X)
                        {
                            currentTarget = currentTarget.Right;
                            spriteFrame = 4;
                            endMove();
                        }

                        break;
                    }
                case PlanDirection.left:
                    {
                        if (spriteFrame >= 12)
                        {
                            spriteFrame = 9;
                        }
                        movingOffset.X += move;
                        if (movingOffset.X > nextTargetOffset.X)
                        {
                            currentTarget = currentTarget.Left;
                            spriteFrame = 10;
                            endMove();
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        private void endMove()
        {
            if (currentTarget.isRelay)
            {
                if ((currentDir == PlanDirection.right && currentTarget.Up != null) ||
                    (currentDir == PlanDirection.left && currentTarget.Up != null))
                {
                    spriteFrame = 0;
                    currentDir = PlanDirection.up;
                    nextTargetOffset = currentTarget.location - currentTarget.Up.location;
                }
                else if ((currentDir == PlanDirection.right && currentTarget.Down != null) ||
                    (currentDir == PlanDirection.left && currentTarget.Down != null))
                {
                   spriteFrame = 6;
                   currentDir = PlanDirection.down;
                   nextTargetOffset = currentTarget.location - currentTarget.Down.location;
                }
                else if ((currentDir == PlanDirection.up && currentTarget.Right != null) ||
                    (currentDir == PlanDirection.down && currentTarget.Right != null))
                {
                    spriteFrame = 3;
                    currentDir = PlanDirection.right;
                    nextTargetOffset = currentTarget.location - currentTarget.Right.location;
                }
                else if ((currentDir == PlanDirection.up && currentTarget.Left != null) ||
                    (currentDir == PlanDirection.down && currentTarget.Left != null))
                {
                    spriteFrame = 9;
                    currentDir = PlanDirection.left;
                    nextTargetOffset = currentTarget.location - currentTarget.Left.location;
                }
            }
            else
            {
                moving = false;
                allowControls = true;
                spriteFrame = 7;
            }
            movingOffset = new Vector2(0, 0);
            targetOffset = spritePosition - currentTarget.location;
            targetOffset.Y += ((spriteHeight + currentTarget.icon.Height) / 2) + 10;
            targetOffset.X += (Convert.ToInt32(Math.Floor((float)spriteWidth / 3)));
        }

        public override void Initialize()
        {
            this.iconRed = game.Content.Load<Texture2D>("Plan\\IconRed");
            this.iconBlue = game.Content.Load<Texture2D>("Plan\\IconBlue");
            this.character = game.Content.Load<Texture2D>("Plan\\MC");
            this.plan = game.Content.Load<Texture2D>("Plan\\Plan");

            setTargets();
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            if (allowControls)
            {

                if ((CheckTap(Keys.Down) || CheckTap(Buttons.DPadDown)) && currentTarget.Down != null)
                {
                    spriteFrame = 6;
                    currentDir = PlanDirection.down;
                    nextTargetOffset = currentTarget.location - currentTarget.Down.location;
                    moving = true;
                    allowControls = false;
                }
                else if ((CheckTap(Keys.Up) || CheckTap(Buttons.DPadUp)) && currentTarget.Up != null)
                {
                    spriteFrame = 0;
                    currentDir = PlanDirection.up;
                    nextTargetOffset = currentTarget.location - currentTarget.Up.location;
                    moving = true;
                    allowControls = false;
                }
                else if ((CheckTap(Keys.Right) || CheckTap(Buttons.DPadRight)) && currentTarget.Right != null)
                {
                    spriteFrame = 3;
                    currentDir = PlanDirection.right;
                    nextTargetOffset = currentTarget.location - currentTarget.Right.location;
                    moving = true;
                    allowControls = false;
                }
                else if ((CheckTap(Keys.Left) || CheckTap(Buttons.DPadLeft)) && currentTarget.Left != null)
                {
                    spriteFrame = 9;
                    currentDir = PlanDirection.left;
                    nextTargetOffset = currentTarget.location - currentTarget.Left.location;
                    moving = true;
                    allowControls = false;
                }

                if ((CheckTap(Keys.Z) || CheckKey(Buttons.A)) && !moving && !intertacting)
                {
                    currentTarget.interact();
                    allowControls = false;
                    intertacting = true;
                }
                else if ((CheckTap(Keys.Z) || CheckKey(Buttons.A)) && intertacting)
                {
                    intertacting = false;
                }
            }
            else
            {
                if (!moving)
                {
                    if (currentTarget.arcade)
                    {
                        game.Components.Remove(this);
                        this.Dispose();
                    }
                    else if (currentTarget.level != null)
                    {
                        game.Components.Remove(this);
                        this.Dispose();
                    }
                    else if (currentTarget.chatBox != null && currentTarget.chatBox.Finished == true)
                    {
                        allowControls = true;
                        game.Components.Remove(currentTarget.chatBox);
                    }
                }
            }

            if (moving)
            {
                moveTile(gameTime);
            }

            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            spriteBatch.Draw(plan,planPosition + targetOffset + movingOffset, Color.White);
            for (int i = 0; i < targets.Count; i++)
            {
                spriteBatch.Draw(targets[i].icon, targets[i].location + targetOffset + movingOffset, Color.White);
            }
            
            spriteSourceRect = new Rectangle(spriteFrame * spriteWidth, 0, spriteWidth, spriteHeight);
            spriteBatch.Draw(character, spritePosition, spriteSourceRect, Color.White, 0, new Vector2(0, 0), 1, SpriteEffects.None, 0);
            //spriteBatch.Draw(character, spritePosition + new Vector2(100,0), spriteSourceRect, Color.White, 0, new Vector2(0, 0), 3, SpriteEffects.None, 0);
            //spriteBatch.Draw(character, spritePosition + new Vector2(200, 0), spriteSourceRect, Color.White, 0, new Vector2(0, 0), new Vector2(3.1f,3.3f), SpriteEffects.None, 0);


            spriteBatch.End();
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
    }
}
