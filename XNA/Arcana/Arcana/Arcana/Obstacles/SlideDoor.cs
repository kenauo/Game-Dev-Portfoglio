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

namespace Arcana.Obstacles
{
    class SlideDoor : ObstacleBase
    {
        private bool startOpen = false, open = false, start = false, openDown = true, vertical = true, elevator = false;
        private Color color = Color.White;
        private int progress = 0, size = 3, move = 4;
        private Rectangle topSourceRect = new Rectangle(0, 0, 40, 40),
            centerSourceRect = new Rectangle(0, 40, 40, 40),
            bottomSourceRect = new Rectangle(0, 80, 40, 40);
        private Rectangle[] sourceArray = new Rectangle[3];
        private float rotation = 0;
        private Vector2 origin = new Vector2(0, 0);
        private SpriteEffects flip = SpriteEffects.None;

        public SlideDoor(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid, int size, 
            bool openDown, bool vertical, bool open, Color color, bool elevator)
            : base(game, spriteBatch, levelStage, xGrid, yGrid)
        {
            this.elevator = elevator;
            this.startOpen = open;
            if (elevator)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                topSourceRect = new Rectangle(80, 40, 40, 40);
                centerSourceRect = new Rectangle(80, 40, 40, 40);
                bottomSourceRect = new Rectangle(80, 40, 40, 40);
            }
            else
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\SlideDoor");
            }

            this.vertical = vertical;
            if (vertical)
            {
                this.blockHeight = size;
                this.size = size;
            }
            else
            {
                this.size = size;
                this.blockHeight = 1;
                this.rotation = (float) Math.PI / -2;
                origin = new Vector2(40, 0);
            }
            this.openDown = openDown;
            this.color = color;
            this.sourceArray = new Rectangle[size];
        }
        public SlideDoor(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid, int size, 
            bool openDown, bool vertical, bool open, Color color, bool elevator)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            this.elevator = elevator;
            this.startOpen = open;
            if (elevator)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                topSourceRect = new Rectangle(80, 40, 40, 40);
                centerSourceRect = new Rectangle(80, 40, 40, 40);
                bottomSourceRect = new Rectangle(80, 40, 40, 40);
            }
            else
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\SlideDoor");
            }

            this.vertical = vertical;
            if (vertical)
            {
                this.blockHeight = size;
                this.size = size;
            }
            else
            {
                this.size = size;
                this.blockHeight = 1;
                this.rotation = (float)Math.PI / -2;
                origin = new Vector2(40, 0);
            }
            this.openDown = openDown;
            this.color = color;
            this.sourceArray = new Rectangle[size];
        }

        private void moveDoor(GameTime gameTime)
        {
            if (progress < size * 40)
            {
                if (!open)
                {
                    if (openDown)
                    {
                        if (vertical)
                        {
                            spritePosition.Y += move;
                        }
                        else
                        {
                            spritePosition.X += move;
                        }


                        for (int i = size; i > 0; i--)
                        {
                            if (((size * 40) - progress) > (i-1) * 40)
                            {
                                sourceArray[i-1].Height -= move;
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (!elevator && progress < 40)
                        {
                            sourceArray[0].Y += move;
                        }
                        for (int i = size; i > 0; i--)
                        {
                            if (((size * 40) - progress) > (i - 1) * 40)
                            {
                                sourceArray[i - 1].Height -= move;
                                if (!elevator)
                                {
                                    sourceArray[i - 1].Y += move;
                                    if ((i - 1) > 0)
                                    {
                                        sourceArray[i - 2].Y += move;
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
                else
                {
                    if (openDown)
                    {
                        if (vertical)
                        {
                            spritePosition.Y -= move;
                        }
                        else
                        {
                            spritePosition.X -= move;
                        }

                        for (int i = 0; i < size; i++)
                        {
                            if (progress < (i + 1) * 40)
                            {
                                sourceArray[i].Height += move;
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (!elevator && progress >= (size - 1) * 40)
                        {
                            sourceArray[0].Y -= move;
                        }
                        for (int i = 0; i < size; i++)
                        {
                            if (progress < (i + 1) * 40)
                            {
                                sourceArray[i].Height += move;
                                if (!elevator)
                                {
                                    sourceArray[i].Y -= move;
                                    if (i > 0)
                                    {
                                        sourceArray[i - 1].Y -= move;
                                    }
                                }
                                break;
                            }
                        }
                    }
                }

                int currentSize = 0;
                for (int i = 0; i < sourceArray.Length; i++)
                {
                    currentSize += sourceArray[i].Height;
                }
                if (vertical)
                {
                    SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, 40, currentSize);
                }
                else
                {
                    SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, currentSize, 40);
                }
                setBorders();
                progress += move;
            }
            else
            {
                start = false;
                StandBy = false;
                progress = 0;
                if (open)
                {
                    open = false;
                }
                else
                {
                    open = true;
                    removeBorders();
                }
            }
        }
        private void removeBorders()
        {
            for (int i = 0; i < borderRecs.Length; i++)
            {
                borderRecs[i] = new Rectangle();
            }
        }

        public override void interact()
        {
            start = true;
            StandBy = true;
        }

        public override void Initialize()
        {
            if (!Set)
            {
                open = false;
                if (vertical)
                {
                    setObstaclePosition(XGrid, YGrid);
                    SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, 40, size * 40);
                    setBorders();
                }
                else
                {
                    setObstaclePosition(XGrid, YGrid);
                    SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, size * 40, 40);
                    setBorders();
                }

                sourceArray[0] = topSourceRect;
                for (int i = 1; i < (size - 1); i++)
                {
                    sourceArray[i] = centerSourceRect;
                }
                sourceArray[size - 1] = bottomSourceRect;
                Set = true;

                if (startOpen)
                {
                    interact();
                }
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (start)
            {
                moveDoor(gameTime);
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            //spriteBatch.Draw(sprite, spritePosition + stageOffset, sourceRect, color, rotation, origin, 1, SpriteEffects.None, 0);

            for (int i = 0; i < size; i++)
            {
                Vector2 offset = new Vector2(0, 40 * i);
                if (!vertical)
                {
                    offset = new Vector2(40 * i,0);
                }
                spriteBatch.Draw(sprite, SpritePosition + stageOffset + offset, sourceArray[i], color, rotation, origin, 1, flip, 0);
            }

            drawAfter();
        }

        public bool Open
        {
            get { return open; }
            set { open = value; }
        }
        public SpriteEffects Flip
        {
            get { return flip; }
            set { flip = value; }
        }
        public int Size
        {
            get { return size; }
            set { size = value; }
        }
        public bool OpenDown
        {
            get { return openDown; }
            set { openDown = value; }
        }
        public bool Vertical
        {
            get { return vertical; }
            set { vertical = value; }
        }
        public bool StartOpen
        {
            get { return startOpen; }
            set { startOpen = value; }
        }
        public bool Elevator
        {
            get { return elevator; }
            set { elevator = value; }
        }
    }
}
