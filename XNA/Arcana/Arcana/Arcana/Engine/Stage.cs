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
    class Stage : Microsoft.Xna.Framework.DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;
        private float scale = 1;
        private bool show = false;

        //Tile info
        private Texture2D tileSheet;
        private Texture2D borderTileSheet;
        private Texture2D BGtileSheet;
        private static int tileWidth = 40, tileHeight = 40;

        //Grid info
        private List<StageTile> tiles = new List<StageTile>();
        private List<BorderTile> borderTiles = new List<BorderTile>();
        private List<BackgroundTile> BGtiles = new List<BackgroundTile>();
        private List<Decoration> decorations = new List<Decoration>();
        private Vector2 stageOffset;

        public Stage(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.tileSheet = game.Content.Load<Texture2D>("Level\\Tile");
            this.borderTileSheet = game.Content.Load<Texture2D>("Level\\BorderTile");
            this.BGtileSheet = game.Content.Load<Texture2D>("Level\\BGTile");
        }
        public Stage(Game game, SpriteBatch spriteBatch, float scale)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.tileSheet = game.Content.Load<Texture2D>("Level\\Tile");
            this.borderTileSheet = game.Content.Load<Texture2D>("Level\\BorderTile");
            this.BGtileSheet = game.Content.Load<Texture2D>("Level\\BGTile");
            this.scale = scale;
            show = true;
        }

        public void setTile(int frame,int xGrid, int yGrid)
        {
            tiles.Add(new StageTile(frame, xGrid, yGrid));
        }
        public void setBorderTile(int frame, int xGrid, int yGrid)
        {
            borderTiles.Add(new BorderTile(frame,xGrid,yGrid,borderTiles));

            for (int i = 0; i < borderTiles.Count; i++)
            {
                borderTiles[i].setSourceRects(borderTiles);
            }
        }
        public void setBGTile(int frame, int xGrid, int yGrid)
        {
            BGtiles.Add(new BackgroundTile(frame, xGrid, yGrid));
        }
        public void setDecoration(int xGrid, int yGrid, String decoration)
        {
            decorations.Add(new Decoration(game,xGrid, yGrid, decoration));
        }

        public bool checkTile(int xGrid, int yGrid)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                if (tiles[i].TileLocation.X / 40 == xGrid &&
                    (tiles[i].TileLocation.Y) / -40 == yGrid)
                {
                    return false;
                }
            }

            for (int i = 0; i < borderTiles.Count; i++)
            {
                if (borderTiles[i].TileLocation.X / 40 == xGrid &&
                    (borderTiles[i].TileLocation.Y) / -40 == yGrid)
                {
                    return false;
                }
            }

            return true;
        }
        public bool checkBGTile(int xGrid, int yGrid)
        {
            for (int i = 0; i < BGtiles.Count; i++)
            {
                if (BGtiles[i].TileLocation.X/40 == xGrid &&
                    (BGtiles[i].TileLocation.Y)/-40 == yGrid)
                {
                    return false;
                }
            }

            return true;
        }
        public bool checkDecoration(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            for (int i = 0; i < decorations.Count; i++)
            {
                Rectangle decorationRec = new Rectangle((int)decorations[i].SpritePosition.X, (int)decorations[i].SpritePosition.Y,
                (int)decorations[i].Sprite.Width, (int)decorations[i].Sprite.Height);

                if (selectRec.Intersects(decorationRec))
                {
                    return false;
                }
            }
            return true;
        }

        public void deleteTile(int xGrid, int yGrid)
        {
            for (int i = 0; i < tiles.Count; i++)
            {
                if (tiles[i].TileLocation.X / 40 == xGrid &&
                    (tiles[i].TileLocation.Y) / -40 == yGrid)
                {
                    tiles.RemoveAt(i);
                    i--;
                }
            }
        }
        public void deleteBorderTile(int xGrid, int yGrid)
        {
            for (int i = 0; i < borderTiles.Count; i++)
            {
                if (borderTiles[i].TileLocation.X / 40 == xGrid &&
                    (borderTiles[i].TileLocation.Y) / -40 == yGrid)
                {
                    borderTiles.RemoveAt(i);
                    i--;
                }
            }

            for (int i = 0; i < borderTiles.Count; i++)
            {
                borderTiles[i].setSourceRects(borderTiles);
            }
        }
        public void deleteBGTile(int xGrid, int yGrid)
        {
            for (int i = 0; i < BGtiles.Count; i++)
            {
                if (BGtiles[i].TileLocation.X / 40 == xGrid &&
                    (BGtiles[i].TileLocation.Y) / -40 == yGrid)
                {
                    BGtiles.RemoveAt(i);
                    i--;
                }
            }
        }
        public void deleteDecoration(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            for (int i = 0; i < decorations.Count; i++)
            {
                Rectangle decorationRec = new Rectangle((int)decorations[i].SpritePosition.X, (int)decorations[i].SpritePosition.Y,
                (int)decorations[i].Sprite.Width, (int)decorations[i].Sprite.Height);

                if (selectRec.Intersects(decorationRec))
                {
                    decorations.RemoveAt(i);
                    i--;
                }
            }
        }

        public override void Draw(GameTime gameTime)
        {
            if (!show)
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(Scale));
            }
            else
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(scale) * Matrix.CreateTranslation(new Vector3(640, 80, 0)));

                stageOffset = new Vector2();
            }

            for (int i = 0; i < BGtiles.Count; i++)
            {
                spriteBatch.Draw(BGtileSheet, BGtiles[i].TileLocation + stageOffset, BGtiles[i].TileSource, Color.White);
            }
            for (int i = 0; i < decorations.Count; i++)
            {
                spriteBatch.Draw(decorations[i].Sprite, decorations[i].SpritePosition + stageOffset, Color.White);
            }
            for (int i = 0; i < tiles.Count; i++)
            {
                spriteBatch.Draw(tileSheet, tiles[i].TileLocation + stageOffset, tiles[i].TileSource, Color.White);
            }
            for (int i = 0; i < borderTiles.Count; i++)
            {
                spriteBatch.Draw(borderTileSheet, borderTiles[i].TileLocation + stageOffset, borderTiles[i].SourceRects[0], Color.White);
                spriteBatch.Draw(borderTileSheet, borderTiles[i].TileLocation + new Vector2(20,0) + stageOffset, 
                    borderTiles[i].SourceRects[1], Color.White);
                spriteBatch.Draw(borderTileSheet, borderTiles[i].TileLocation + new Vector2(0, 20) + stageOffset, 
                    borderTiles[i].SourceRects[2], Color.White);
                spriteBatch.Draw(borderTileSheet, borderTiles[i].TileLocation + new Vector2(20, 20) + stageOffset, 
                    borderTiles[i].SourceRects[3], Color.White);
            }

            spriteBatch.End();
        }
        protected override void Dispose(bool disposing)
        {
            if (game.Components != null)
            {
                game.Components.Remove(this);
            }
            base.Dispose(disposing);
        }

        public static int TileHeight
        {
            get { return Stage.tileHeight; }
        }
        public static int TileWidth
        {
            get { return Stage.tileWidth; }
        }
        public List<StageTile> Tiles
        {
            get { return tiles; }
            set { tiles = value; }
        }
        public List<BorderTile> BorderTiles
        {
            get { return borderTiles; }
            set { borderTiles = value; }
        }
        public List<BackgroundTile> BGtiles1
        {
            get { return BGtiles; }
            set { BGtiles = value; }
        }
        public List<Decoration> Decorations
        {
            get { return decorations; }
            set { decorations = value; }
        }
        public Vector2 StageOffset
        {
            get { return stageOffset; }
            set { stageOffset = value; }
        }
        public float Scale
        {
            get { return scale; }
            set { scale = value; }
        }
    }
}
