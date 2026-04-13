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
    class BorderTile : StageTile
    {
        private Rectangle[] sourceRects = new Rectangle[4];
        private bool[] directionsFree = new bool[4];
        private List<BorderTile> borderTiles;

        public BorderTile(int frame, int xGrid, int yGrid, List<BorderTile> borderTiles)
            : base(frame,xGrid,yGrid)
        {
            setSourceRects(borderTiles);
        }

        public void setSourceRects(List<BorderTile> borderTiles)
        {
            this.borderTiles = borderTiles;
            for (int i = 0; i < directionsFree.Length; i++)
            {
                directionsFree[i] = false;
            }
            for (int i = 0; i < borderTiles.Count; i++)
            {
                if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(0,1)))
                {
                    directionsFree[(int)Direction.up] = true;
                }
                if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(0, -1)))
                {
                    directionsFree[(int)Direction.down] = true;
                }
                if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(1, 0)))
                {
                    directionsFree[(int)Direction.right] = true;
                }
                if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(-1, 0)))
                {
                    directionsFree[(int)Direction.left] = true;
                }
            }

            setTopLeft();
            setTopRight();
            setBottomLeft();
            setBottomRight();
        }

        private void setTopLeft()
        {
            if (!directionsFree[(int)Direction.up] &&
                !directionsFree[(int)Direction.left])
            {
                sourceRects[0] = new Rectangle((100 * frame) + 0, 0, 20, 20);
            }
            else if (!directionsFree[(int)Direction.up] &&
                directionsFree[(int)Direction.left])
            {
                sourceRects[0] = new Rectangle((100 * frame) + 40, 0, 20, 20);
            }
            else if (directionsFree[(int)Direction.up] &&
                !directionsFree[(int)Direction.left])
            {
                sourceRects[0] = new Rectangle((100 * frame) + 0, 40, 20, 20);
            }
            else if (directionsFree[(int)Direction.up] &&
                directionsFree[(int)Direction.left])
            {
                for (int i = 0; i < borderTiles.Count; i++)
                {
                    if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(-1, 1)))
                    {
                        sourceRects[0] = new Rectangle((100 * frame) + 40, 40, 20, 20);
                        return;
                    }
                }
                sourceRects[0] = new Rectangle((100 * frame) + 80, 60, 20, 20);
            }
        }
        private void setTopRight()
        {
            if (!directionsFree[(int)Direction.up] &&
                !directionsFree[(int)Direction.right])
            {
                sourceRects[1] = new Rectangle((100 * frame) + 60, 0, 20, 20);
            }
            else if (!directionsFree[(int)Direction.up] &&
                directionsFree[(int)Direction.right])
            {
                sourceRects[1] = new Rectangle((100 * frame) + 20, 0, 20, 20);
            }
            else if (directionsFree[(int)Direction.up] &&
                !directionsFree[(int)Direction.right])
            {
                sourceRects[1] = new Rectangle((100 * frame) + 60, 40, 20, 20);
            }
            else if (directionsFree[(int)Direction.up] &&
                directionsFree[(int)Direction.right])
            {
                for (int i = 0; i < borderTiles.Count; i++)
                {
                    if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(1, 1)))
                    {
                        sourceRects[1] = new Rectangle((100 * frame) + 20, 40, 20, 20);
                        return;
                    }
                }
                sourceRects[1] = new Rectangle((100 * frame) + 80, 40, 20, 20);
            }
        }
        private void setBottomLeft()
        {
            if (!directionsFree[(int)Direction.down] &&
                !directionsFree[(int)Direction.left])
            {
                sourceRects[2] = new Rectangle((100 * frame) + 0, 60, 20, 20);
            }
            else if (!directionsFree[(int)Direction.down] &&
                directionsFree[(int)Direction.left])
            {
                sourceRects[2] = new Rectangle((100 * frame) + 40, 60, 20, 20);
            }
            else if (directionsFree[(int)Direction.down] &&
                !directionsFree[(int)Direction.left])
            {
                sourceRects[2] = new Rectangle((100 * frame) + 0, 20, 20, 20);
            }
            else if (directionsFree[(int)Direction.down] &&
                directionsFree[(int)Direction.left])
            {
                for (int i = 0; i < borderTiles.Count; i++)
                {
                    if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(-1, -1)))
                    {
                        sourceRects[2] = new Rectangle((100 * frame) + 40, 20, 20, 20);
                        return;
                    }
                }
                sourceRects[2] = new Rectangle((100 * frame) + 80, 20, 20, 20);
            }
        }
        private void setBottomRight()
        {
            if (!directionsFree[(int)Direction.down] &&
                !directionsFree[(int)Direction.right])
            {
                sourceRects[3] = new Rectangle((100 * frame) + 60, 60, 20, 20);
            }
            else if (!directionsFree[(int)Direction.down] &&
                directionsFree[(int)Direction.right])
            {
                sourceRects[3] = new Rectangle((100 * frame) + 20, 60, 20, 20);
            }
            else if (directionsFree[(int)Direction.down] &&
                !directionsFree[(int)Direction.right])
            {
                sourceRects[3] = new Rectangle((100 * frame) + 60, 20, 20, 20);
            }
            else if (directionsFree[(int)Direction.down] &&
                directionsFree[(int)Direction.right])
            {
                for (int i = 0; i < borderTiles.Count; i++)
                {
                    if (borderTiles[i].gridLoc == (this.gridLoc + new Vector2(1, -1)))
                    {
                        sourceRects[3] = new Rectangle((100 * frame) + 20, 20, 20, 20);
                        return;
                    }
                }
                sourceRects[3] = new Rectangle((100 * frame) + 80, 0, 20, 20);
            }
        }

        public Rectangle[] SourceRects
        {
            get { return sourceRects; }
            set { sourceRects = value; }
        }
    }
}
