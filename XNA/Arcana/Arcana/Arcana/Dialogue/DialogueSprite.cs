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

namespace Arcana.Dialogue
{
    enum DialogueSpritePosition { Left, Center, Right }
    enum DialogueSpriteAction
    {
        enterLeft,
        enterCenter,
        enterRight,
        leaveLeft,
        leaveRight,
        leaveDown,
        moveRight,
        moveLeft,
        flipFalse,
        flipTrue,
        switchFrame
    }
    enum Expression { Happy = 0, Talking = 1, Surprised = 2, Giveup = 3, Angry = 4}

    class DialogueSprite : Microsoft.Xna.Framework.DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;

        //Sprite info
        private Texture2D sprite;
        private Rectangle spriteSource;
        private Vector2 spritePosition = new Vector2(0,0), spriteOrigin = new Vector2(0,0), spriteOffset = new Vector2(0,-30);
        private int yOriginInset = 100, spriteWidth = 220;

        //Effect info
        private bool flip = false, finished = true;
        private bool entering, moving, leaving;
        private int enterDistance = 100, enterSpeed = 200, enterDest = 0,
            moveSpeed = 0, moveDest = 0,
            leaveSpeed = 200, leaveDest = 0;
        private SpriteEffects spriteFlip = SpriteEffects.None;
        private DialogueSpritePosition Position = DialogueSpritePosition.Left;


        public DialogueSprite(Game game, SpriteBatch spriteBatch, String sprite)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.sprite = game.Content.Load<Texture2D>("Dialogue\\" + sprite);
            spriteSource = new Rectangle(0, 0, this.sprite.Width, this.sprite.Height);
        }

        public DialogueSprite(Game game, SpriteBatch spriteBatch, String sprite, int width, int frame)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.sprite = game.Content.Load<Texture2D>("Dialogue\\" + sprite);
            this.spriteWidth = width;
            setSource(frame);
        }


        private void setSource(int frame)
        {
            spriteSource = new Rectangle(frame * spriteWidth, 0, spriteWidth, sprite.Height);
        }
        private void enter(DialogueSpritePosition Position, int[] args)
        {
            int inset = 0;
            if (args != null)
            {
                enterSpeed += args[0];
                if (args.Length > 1)
                {
                    inset = args[1];
                }
                if (args.Length > 2)
                {
                    inset = -inset;
                }
            }

            this.Position = Position;
            switch (Position)
            {
                case DialogueSpritePosition.Left:
                    {
                        spritePosition.X = spriteOrigin.X - enterDistance;
                        enterDest = (int) spriteOrigin.X + inset;
                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        spritePosition.X = game.Window.ClientBounds.Width/2 + inset;
                        spritePosition.Y += enterDistance;
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        spritePosition.X = game.Window.ClientBounds.Width - spriteOrigin.X + enterDistance;
                        enterDest = (int) (game.Window.ClientBounds.Width - spriteOrigin.X - inset);
                        break;
                    }
                default:
                    break;
            }
            entering = true;
        }
        private void leave(DialogueSpritePosition Position, int[] args)
        {
            if (args != null)
            {
                leaveSpeed += args[0];
            }

            this.Position = Position;
            switch (Position)
            {
                case DialogueSpritePosition.Left:
                    {
                        leaveDest = -200;
                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        leaveDest = game.Window.ClientBounds.Width + 400;
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        leaveDest = game.Window.ClientBounds.Width + 200;
                        break;
                    }
                default:
                    break;
            }
            leaving = true;
        }
        private void move(DialogueSpritePosition Direction, int[] args)
        {
            if (args != null)
            {
                if (args.Length > 1)
                {
                    moveSpeed = args[1];
                }
                else
                {
                    moveSpeed = 200;
                }
            }


            this.Position = Direction;

            switch (Direction)
            {
                case DialogueSpritePosition.Left:
                    {
                        moveDest =(int) spritePosition.X - args[0];
                        moving = true;
                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        moveDest = (int)spritePosition.X + args[0];
                        moving = true;
                        break;
                    }
                default:
                    break;
            }
        }
        public void action(DialogueSpriteAction Action, int[] args)
        {
            finished = false;
            switch (Action)
            {
                case DialogueSpriteAction.enterLeft:
                    {
                        enter(DialogueSpritePosition.Left, args);
                        break;
                    }
                case DialogueSpriteAction.enterCenter:
                    {
                        enter(DialogueSpritePosition.Center, args);
                        break;
                    }
                case DialogueSpriteAction.enterRight:
                    {
                        enter(DialogueSpritePosition.Right, args);
                        break;
                    }
                case DialogueSpriteAction.leaveLeft:
                    {
                        leave(DialogueSpritePosition.Left, args);
                        break;
                    }
                case DialogueSpriteAction.leaveRight:
                    {
                        leave(DialogueSpritePosition.Right, args);
                        break;
                    }
                case DialogueSpriteAction.leaveDown:
                    {
                        leave(DialogueSpritePosition.Center, args);
                        break;
                    }
                case DialogueSpriteAction.moveLeft:
                    {
                        move(DialogueSpritePosition.Left, args);
                        break;
                    }
                case DialogueSpriteAction.moveRight:
                    {
                        move(DialogueSpritePosition.Right, args);
                        break;
                    }
                case DialogueSpriteAction.flipFalse:
                    {
                        flip = false;
                        finished = true;
                        break;
                    }
                case DialogueSpriteAction.flipTrue:
                    {
                        flip = true;
                        finished = true;
                        break;
                    }
                case DialogueSpriteAction.switchFrame:
                    {
                        setSource(args[0]);
                        finished = true;
                        break;
                    }
                default:
                    break;
            }
        }

        private void enterUpdate(GameTime gameTime)
        {
            switch (Position)
            {
                case DialogueSpritePosition.Left:
                    {
                        spritePosition.X += enterSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X > enterDest)
                        {
                            spritePosition.X = enterDest;
                            entering = false;
                            finished = true;
                        }
                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        spritePosition.Y -= enterSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.Y < game.Window.ClientBounds.Height - yOriginInset)
                        {
                            spritePosition.Y = game.Window.ClientBounds.Height - yOriginInset;
                            entering = false;
                            finished = true;
                        }
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        spritePosition.X -= enterSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X < enterDest)
                        {
                            spritePosition.X = enterDest;
                            entering = false;
                            finished = true;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        private void leaveUpdate(GameTime gameTime)
        {
            switch (Position)
            {
                case DialogueSpritePosition.Left:
                    {
                        spritePosition.X -= leaveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X < leaveDest)
                        {
                            spritePosition.X = leaveDest;
                            leaving = false;
                            finished = true;
                        }
                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        spritePosition.Y += leaveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.Y > leaveDest)
                        {
                            spritePosition.Y = leaveDest;
                            leaving = false;
                            finished = true;
                        }
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        spritePosition.X += leaveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X > leaveDest)
                        {
                            spritePosition.X = leaveDest;
                            leaving = false;
                            finished = true;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        private void moveUpdate(GameTime gameTime)
        {
            switch (Position)
            {
                case DialogueSpritePosition.Left:
                    {
                        spritePosition.X -= moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X < moveDest)
                        {
                            spritePosition.X = moveDest;
                            moving = false;
                            finished = true;
                        }

                        break;
                    }
                case DialogueSpritePosition.Center:
                    {
                        break;
                    }
                case DialogueSpritePosition.Right:
                    {
                        spritePosition.X += moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (spritePosition.X > moveDest)
                        {
                            spritePosition.X = moveDest;
                            moving = false;
                            finished = true;
                        }
                        break;
                    }
                default:
                    break;
            }
        }

        public override void Initialize()
        {
            if (spriteSource == new Rectangle())
            {
                spriteSource = new Rectangle(0, 0, sprite.Width, sprite.Height);
            }
            spriteOrigin.X = spriteSource.Width / 2;
            spriteOrigin.Y = spriteSource.Height - yOriginInset;
            spritePosition.Y = game.Window.ClientBounds.Height - 100;
            spritePosition.X = -500;
        }
        public override void Update(GameTime gameTime)
        {
            if (entering)
            {
                enterUpdate(gameTime);
            }
            if (leaving)
            {
                leaveUpdate(gameTime);
            }
            if (moving)
            {
                moveUpdate(gameTime);
            }


            if (flip)
            {
                spriteFlip = SpriteEffects.FlipHorizontally;
            }
            else
            {
                spriteFlip = SpriteEffects.None;
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(sprite, spritePosition + spriteOffset, spriteSource, Color.White, 0, spriteOrigin, 1, spriteFlip, 1);

            spriteBatch.End();
        }

        public bool Flip
        {
            get { return flip; }
            set { flip = value; }
        }
        public bool Finished
        {
            get { return finished; }
            set { finished = value; }
        }
    }
}
