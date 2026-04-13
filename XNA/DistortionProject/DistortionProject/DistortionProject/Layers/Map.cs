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

    class Map : Microsoft.Xna.Framework.DrawableGameComponent
    {
        public Floors.Floor Floor;
        List<Tiles.FloorTile[]> currentFloor;
        List<Tiles.Tile> items;
        Vector2 currentTilePosition = new Vector2(280, 250);
        public Point CTI;

        Texture2D miniMapBG;
        Vector2 miniMapPosition = new Vector2(210, 110);

        bool allowMove = true;
        bool miniMap = false;

        public Direction Directionection;
        Vector2 tileMove = new Vector2(0, 0);
        Vector2 shadowOffset = new Vector2(5, 10);
        public bool moving;
        public bool moveConfirm;
        int conmfirmDelay = 0;
        int move = 4;
        int axisMove = 5;
        int sideMove = 5;
        Keys currentKey;

        public bool moveUp = false;
        public bool moveDown = false;
        public bool moveLeft = false;
        public bool moveRight = false;

        float timer = 0f;
        float interval = 100f;
        int spriteFrame = 0;
        int spriteWidth = 25;
        int spriteHeight = 35;
        Rectangle spriteSourceRect;
        Vector2 spritePosition = new Vector2(300, 210);
        Texture2D gohan;

        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        SpriteBatch spriteBatch;

        public Map(Game game,
            SpriteBatch spriteBatch)
            : base(game)
        {
            this.spriteBatch = spriteBatch;
            loadFloor(game, new Floors.TestFloor(game, this), new Point(24, 35));
            
            miniMapBG = game.Content.Load<Texture2D>("MinimapBG");
            gohan = Game.Content.Load<Texture2D>("gohan");
        }
        public void loadFloor(Game game, Floors.Floor floor, Point CTI)
        {
            Floor = floor;
            currentFloor = Floor.CreateFloor();

            items = Floor.loadItems();

            this.CTI = CTI;
            currentFloor[CTI.X][CTI.Y].Effect();
            discoverTiles();
        }
        public void discoverTiles()
        {
            currentFloor[CTI.X][CTI.Y].Discover();

            if (currentFloor[CTI.X][CTI.Y].Down)
            {
                int nextX = CTI.X;
                int nextY = CTI.Y + 1;

                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                {
                    nextX = 50;
                    nextY = 0;
                }
                currentFloor[nextX][nextY].Discover();
            }

            if (currentFloor[CTI.X][CTI.Y].Up)
            {
                int nextX = CTI.X;
                int nextY = CTI.Y - 1;

                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                {
                    nextX = 50;
                    nextY = 0;
                }
                currentFloor[nextX][nextY].Discover();
            }

            if (currentFloor[CTI.X][CTI.Y].Right)
            {
                int nextX = CTI.X + 1;
                int nextY = CTI.Y;

                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                {
                    nextX = 50;
                    nextY = 0;
                }
                currentFloor[nextX][nextY].Discover();
            }

            if (currentFloor[CTI.X][CTI.Y].Left)
            {
                int nextX = CTI.X - 1;
                int nextY = CTI.Y;

                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                {
                    nextX = 50;
                    nextY = 0;
                }
                currentFloor[nextX][nextY].Discover();
            }
        }
        public override void Initialize()
        {
            base.Initialize();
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
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();

            if (allowMove)
            {
                #region moving controls
                if (!moving && moveConfirm)
                {
                    if (CheckKey(Keys.Down) || moveDown)
                    {
                        #region down

                        int nextX = CTI.X;
                        int nextY = CTI.Y + 1;

                        if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                        {
                            nextX = 50;
                            nextY = 0;
                        }

                        if (currentFloor[CTI.X][CTI.Y].Down)
                        {
                            Directionection = Direction.down;
                            moving = true;
                        }
                        #endregion
                    }
                    else if (CheckKey(Keys.Up) || moveUp)
                    {
                        #region up
                        int nextX = CTI.X;
                        int nextY = CTI.Y - 1;

                        if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                        {
                            nextX = 50;
                            nextY = 0;
                        }

                        if (currentFloor[CTI.X][CTI.Y].Up)
                        {
                            Directionection = Direction.up;
                            moving = true;
                        }
                        #endregion
                    }
                    else if (CheckKey(Keys.Right) || moveRight)
                    {
                        #region right
                        int nextX = CTI.X + 1;
                        int nextY = CTI.Y;

                        if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                        {
                            nextX = 50;
                            nextY = 0;
                        }

                        if (currentFloor[CTI.X][CTI.Y].Right)
                        {
                            Directionection = Direction.right;
                            moving = true;
                        }
                        #endregion
                    }
                    else if (CheckKey(Keys.Left) || moveLeft)
                    {
                        #region left
                        int nextX = CTI.X - 1;
                        int nextY = CTI.Y;

                        if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                        {
                            nextX = 50;
                            nextY = 0;
                        }

                        if (currentFloor[CTI.X][CTI.Y].Left)
                        {
                            Directionection = Direction.left;
                            moving = true;
                        }
                        #endregion
                    }
                }
                else if (!moving && !moveConfirm)
                {
                    #region move confirm
                    if (CheckKey(Keys.Down))
                    {
                        spriteFrame = 7;
                        Directionection = Direction.down;
                        conmfirmDelay++;
                        if (conmfirmDelay > 3)
                        {
                            moveConfirm = true;
                        }
                    }
                    else if (CheckKey(Keys.Up))
                    {
                        spriteFrame = 1;
                        Directionection = Direction.up;
                        conmfirmDelay++;
                        if (conmfirmDelay > 3)
                        {
                            moveConfirm = true;
                        }
                    }
                    else if (CheckKey(Keys.Right))
                    {
                        spriteFrame = 4;
                        Directionection = Direction.right;
                        conmfirmDelay++;
                        if (conmfirmDelay > 3)
                        {
                            moveConfirm = true;
                        }
                    }
                    else if (CheckKey(Keys.Left))
                    {
                        spriteFrame = 10;
                        Directionection = Direction.left;
                        conmfirmDelay++;
                        if (conmfirmDelay > 3)
                        {
                            moveConfirm = true;
                        }
                    }
                    #endregion
                }

                if (ReleaseKey(currentKey))
                {
                    moveConfirm = false;
                    conmfirmDelay = 0;
                }

                if (moving)
                {
                    moveTile(gameTime);
                }
                #endregion
                #region examin controls
                if (CheckTap(Keys.Z))
                {
                    switch (Directionection)
                    {
                        case Direction.down:
                            {
                                int nextX = CTI.X;
                                int nextY = CTI.Y + 1;

                                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                                {
                                    nextX = 50;
                                    nextY = 0;
                                }

                                if (!currentFloor[nextX][nextY].Down)
                                {
                                    currentFloor[CTI.X][CTI.Y + 1].ExaminEffect();
                                }
                                break;
                            }
                        case Direction.up:
                            {
                                int nextX = CTI.X;
                                int nextY = CTI.Y - 1;

                                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                                {
                                    nextX = 50;
                                    nextY = 0;
                                }

                                if (!currentFloor[nextX][nextY].Up)
                                {
                                    currentFloor[CTI.X][CTI.Y - 1].ExaminEffect();
                                }
                                
                                break;
                            }
                        case Direction.right:
                            {
                                int nextX = CTI.X + 1;
                                int nextY = CTI.Y;

                                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                                {
                                    nextX = 50;
                                    nextY = 0;
                                }

                                if (!currentFloor[nextX][nextY].Right)
                                {
                                    currentFloor[CTI.X + 1][CTI.Y].ExaminEffect();
                                }
                                
                                break;
                            }
                        case Direction.left:
                            {
                                int nextX = CTI.X - 1;
                                int nextY = CTI.Y;

                                if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                                {
                                    nextX = 50;
                                    nextY = 0;
                                }

                                if (!currentFloor[nextX][nextY].Left)
                                {
                                    currentFloor[CTI.X - 1][CTI.Y].ExaminEffect();
                                }
                                
                                break;
                            }
                        default:
                            break;
                    }
                    Floor.changeMove();
                }
                #endregion
            }

            if (CheckTap(Keys.A))
            {
                if (miniMap)
                {
                    miniMap = false;
                    allowMove = true;
                }
                else
                {
                    miniMap = true;
                    allowMove = false;
                }
            }

            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }
        public void moveTile(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds * 2;
            if (timer > interval)
            {
                spriteFrame++;
                timer = 0f;
            }

            switch (Directionection)
            {
                case Direction.down:
                    {
                        if (spriteFrame >= 9)
                        {
                            spriteFrame = 6;
                        }

                        tileMove.Y -= move;
                        tileMove.X += axisMove;
                        if (tileMove.Y < -36)
                        {
                            moving = false;
                            spriteFrame = 7;
                            tileMove.X = 0;
                            tileMove.Y = 0;
                            CTI.Y += 1;
                            currentFloor[CTI.X][CTI.Y].NextIndex = CTI;
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                currentFloor[CTI.X][CTI.Y].Item.NextIndex = CTI;
                            }
                            CTI = currentFloor[CTI.X][CTI.Y].NextIndex;
                            currentFloor[CTI.X][CTI.Y].Effect();
                            
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                CTI = currentFloor[CTI.X][CTI.Y].Item.NextIndex;
                            }
                            moveDown = false;
                            
                            discoverTiles();
                        }
                        break;
                    }
                case Direction.up:
                    {
                        if (spriteFrame >= 3)
                        {
                            spriteFrame = 0;
                        }

                        tileMove.Y += move;
                        tileMove.X -= axisMove;
                        if (tileMove.Y > 36)
                        {
                            moving = false;
                            spriteFrame = 1;
                            tileMove.X = 0;
                            tileMove.Y = 0;
                            CTI.Y -= 1;
                            currentFloor[CTI.X][CTI.Y].NextIndex = CTI;
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                currentFloor[CTI.X][CTI.Y].Item.NextIndex = CTI;
                            }
                            CTI = currentFloor[CTI.X][CTI.Y].NextIndex;
                            currentFloor[CTI.X][CTI.Y].Effect();
                            
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                CTI = currentFloor[CTI.X][CTI.Y].Item.NextIndex;
                            }
                            moveUp = false;

                            discoverTiles();
                        }
                        break;
                    }
                case Direction.right:
                    {
                        if (spriteFrame >= 6)
                        {
                            spriteFrame = 3;
                        }

                        tileMove.X -= sideMove;
                        if (tileMove.X < -49)
                        {
                            moving = false;
                            spriteFrame = 4;
                            tileMove.X = 0;
                            CTI.X += 1;
                            currentFloor[CTI.X][CTI.Y].NextIndex = CTI;
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                currentFloor[CTI.X][CTI.Y].Item.NextIndex = CTI;
                            }
                            CTI = currentFloor[CTI.X][CTI.Y].NextIndex;
                            currentFloor[CTI.X][CTI.Y].Effect();
                            
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                CTI = currentFloor[CTI.X][CTI.Y].Item.NextIndex;
                            }
                            moveRight = false;

                            discoverTiles();
                        }
                        break;
                    }
                case Direction.left:
                    {
                        if (spriteFrame >= 12)
                        {
                            spriteFrame = 9;
                        }

                        tileMove.X += sideMove;
                        if (tileMove.X > 49)
                        {
                            moving = false;
                            spriteFrame = 10;
                            tileMove.X = 0;
                            CTI.X -= 1;
                            currentFloor[CTI.X][CTI.Y].NextIndex = CTI;
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                currentFloor[CTI.X][CTI.Y].Item.NextIndex = CTI;
                            }
                            CTI = currentFloor[CTI.X][CTI.Y].NextIndex;
                            currentFloor[CTI.X][CTI.Y].Effect();
                           
                            if (currentFloor[CTI.X][CTI.Y].Item != null)
                            {
                                CTI = currentFloor[CTI.X][CTI.Y].Item.NextIndex;
                            }
                            moveLeft = false;

                            discoverTiles();
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            for (int i = 0; i < 50; i++)
            {
                for (int a = 0; a < 50; a++)
                {
                    Vector2 tilePosition = new Vector2(currentTilePosition.X - (50 * (CTI.X - i) - (46 * (CTI.Y - a))), currentTilePosition.Y - (36 * (CTI.Y - a)));
                    spriteBatch.Draw(currentFloor[i][a].Tile, tilePosition + tileMove + shadowOffset, currentFloor[i][a].ShadowRect, Color.White, 0, new Vector2(0, 0), 1, SpriteEffects.None, 0);
                    spriteBatch.Draw(currentFloor[i][a].Tile, tilePosition + tileMove, currentFloor[i][a].SourceRect, Color.White, 0, new Vector2(0, 0), 1, currentFloor[i][a].Flip, 0);
                }
            }

            for (int i = 0; i < items.Count; i++)
            {
                Vector2 itemPosition = new Vector2(currentTilePosition.X - (50 * (CTI.X - items[i].Index1) - (46 * (CTI.Y - items[i].Index2))), currentTilePosition.Y - (36 * (CTI.Y - items[i].Index2)));
                spriteBatch.Draw(items[i].Tile, itemPosition + tileMove,items[i].SourceRect, items[i].Color1);  
            }

            spriteSourceRect = new Rectangle(spriteFrame * spriteWidth, 0, spriteWidth, spriteHeight);
            spriteBatch.Draw(gohan, spritePosition, spriteSourceRect, Color.White, 0, new Vector2(0, 0), 2, SpriteEffects.None, 0);

            if (miniMap)
            {
                DrawMinimap();
            }

            spriteBatch.End();
        }
        public void DrawMinimap()
        {
            spriteBatch.Draw(miniMapBG, miniMapPosition, Color.White);

            for (int i = 0; i < 50; i++)
            {
                for (int a = 0; a < 50; a++)
                {
                    Vector2 miniPosition = new Vector2(5 * (i + 1), 5 * (a + 1));
                    spriteBatch.Draw(currentFloor[i][a].Tile, miniMapPosition + miniPosition, currentFloor[i][a].MiniRect, Color.White, 0, new Vector2(0, 0), 1, currentFloor[i][a].Flip, 0);
                }
            }

            for (int i = 0; i < items.Count; i++)
            {
                Vector2 miniPosition = new Vector2(5 * (items[i].Index1 + 1), 5 * (items[i].Index2 + 1));
                spriteBatch.Draw(items[i].Tile,miniMapPosition + miniPosition, items[i].MiniRect, items[i].Color1);
            }
        }
    }
}
