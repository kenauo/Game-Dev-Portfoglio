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
    enum PlatformType {normal, elevatorFloor, elevatorCieling, display };

    class Platform : ObstacleBase
    {
        private int blockWidth = 3, move = 0, speed = 150;
        private float progress = 0;
        private Direction dir = Direction.down;
        private bool reverse = false;
        private Rectangle leftSourceRect = new Rectangle(0,0,40,40),
            centerSourceRect = new Rectangle(40,0,40,40),
            rightSourceRect = new Rectangle(80,0,40,40),
            moveRect;
        private PlatformType platformType = PlatformType.normal;
        private SpriteEffects flip = SpriteEffects.None;
        private LevelBase level;

        public Platform(Game game, SpriteBatch spriteBatch, Stage levelStage, LevelBase level, int xGrid, int yGrid, 
            int blockWidth, PlatformType platformType, int move, Direction dir, bool flip)
            : base(game, spriteBatch,levelStage, xGrid, yGrid)
        {
            //Main info
            this.blockHeight = 1;
            this.blockWidth = blockWidth;
            this.platformType = platformType;
            this.move = move;
            this.dir = dir;
            this.level = level;

            if (platformType == PlatformType.elevatorFloor)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                leftSourceRect.Y = 80;
                centerSourceRect.Y = 80;
                rightSourceRect.Y = 80;
                if (flip)
                {
                    leftSourceRect.X = 80;
                    rightSourceRect.X = 0;
                    this.flip = SpriteEffects.FlipHorizontally;
                }
            }
            else if (platformType == PlatformType.elevatorCieling)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                if (flip)
                {
                    leftSourceRect.X = 80;
                    rightSourceRect.X = 0;
                    this.flip = SpriteEffects.FlipHorizontally;
                }
            }
            else
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Platform");
                moveRect = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y - 5, blockWidth * 40, 5);
                if (blockWidth == 1)
                {
                    leftSourceRect.Width = 20;
                    rightSourceRect.Width = 20;
                    rightSourceRect.X += 20;
                }
            }
        }
        public Platform(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid,
            int blockWidth, PlatformType platformType, int move, Direction dir, bool flip)
            : base(game, spriteBatch, xGrid, yGrid,scale)
        {
            //Main info
            this.blockHeight = 1;
            this.blockWidth = blockWidth;
            this.platformType = platformType;
            this.move = move;
            this.dir = dir;

            if (platformType == PlatformType.elevatorFloor)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                leftSourceRect.Y = 80;
                centerSourceRect.Y = 80;
                rightSourceRect.Y = 80;
                if (flip)
                {
                    leftSourceRect.X = 80;
                    rightSourceRect.X = 0;
                    this.flip = SpriteEffects.FlipHorizontally;
                }
            }
            else if (platformType == PlatformType.elevatorCieling)
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
                if (flip)
                {
                    leftSourceRect.X = 80;
                    rightSourceRect.X = 0;
                    this.flip = SpriteEffects.FlipHorizontally;
                }
            }
            else
            {
                this.sprite = game.Content.Load<Texture2D>("Obstacle\\Platform");
                if (blockWidth == 1)
                {
                    leftSourceRect.Width = 20;
                    rightSourceRect.Width = 20;
                    rightSourceRect.X += 20;
                }
            }
        }

        public override void setBorders()
        {
            base.setBorders();
            borderRecs[(int)borderLoc.up].Height = 40;
        }
        public override void Initialize()
        {
            if (!Set)
            {
                progress = 0;
                reverse = false;
                setObstaclePosition(XGrid, YGrid);
                SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, 40 * blockWidth, 40);
                setBorders();
                Set = true;
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (platformType == PlatformType.normal)
            {
                moveRect = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y - 5, blockWidth * 40, 5);

                switch (dir)
                {
                    case Direction.left:
                        {
                            if (!reverse)
                            {
                                movePlatform(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            else
                            {
                                movePlatform(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            break;
                        }
                    case Direction.right:
                        {
                            if (!reverse)
                            {
                                movePlatform(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            else
                            {
                                movePlatform(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(-speed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            break;
                        }
                    case Direction.up:
                        {
                            if (!reverse)
                            {
                                movePlatform(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            else
                            {
                                movePlatform(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            break;
                        }
                    case Direction.down:
                        {
                            if (!reverse)
                            {
                                movePlatform(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(0, speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            else
                            {
                                movePlatform(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                if (level.Player.BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                {
                                    level.Player.moveSprite(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                }
                                for (int i = 0; i < level.Characters.Count; i++)
                                {
                                    if (level.Characters[i].BorderRecs[(int)borderLoc.down].Intersects(moveRect))
                                    {
                                        level.Characters[i].moveSprite(new Vector2(0, -speed) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                                    }
                                }
                            }
                            break;
                        }
                    default:
                        break;
                }
               
                if (!reverse)
                {
                    progress += speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (progress > (move * 40))
                    {
                        reverse = true;
                    }
                }
                else
                {
                    progress -= speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    if (progress < 0)
                    {
                        reverse = false;
                    }
                }

            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);


            if (blockWidth > 1)
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset, leftSourceRect, Color.White, 0, new Vector2(), 1, flip, 0);

                for (int i = 0; i < (blockWidth - 2); i++)
                {
                    spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(40 * (i + 1), 0), centerSourceRect, Color.White, 
                        0, new Vector2(), 1, flip, 0);
                }

                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(40 * (blockWidth - 1), 0), rightSourceRect, Color.White, 
                    0, new Vector2(), 1, flip, 0);
            }
            else
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset, leftSourceRect, Color.White, 0, new Vector2(), 1, flip, 0);
                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(20, 0), rightSourceRect, Color.White, 
                    0, new Vector2(), 1, flip, 0);
            }
            

            spriteBatch.End();
        }

        public int BlockWidth
        {
            get { return blockWidth; }
            set { blockWidth = value; }
        }
        public int Move
        {
            get { return move; }
            set { move = value; }
        }
        public Direction Dir
        {
            get { return dir; }
            set { dir = value; }
        }
        public PlatformType PlatformType
        {
            get { return platformType; }
            set { platformType = value; }
        }
    }
}