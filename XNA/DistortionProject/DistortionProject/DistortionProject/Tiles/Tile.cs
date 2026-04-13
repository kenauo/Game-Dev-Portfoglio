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

namespace DistortionProject.Tiles
{
    enum TileName
    {
        FloorTile, Switch, SwitchBlock
    }

    interface Tile
    {
        TileName TName
        {
            get;
            set;
        }

        bool Discovered
        {
            get;
            set;
        }

        Texture2D Tile
        {
            get;
            set;
        }

        bool Up
        {
            get;
            set;
        }

        bool Down
        {
            get;
            set;
        }

        bool Left
        {
            get;
            set;
        }

        bool Right
        {
            get;
            set;
        }

        bool AllowMove
        {
            get;
            set;
        }

        SpriteEffects Flip
        {
            get;
            set;
        }

        Rectangle SourceRect
        {
            get;
            set;
        }

        Rectangle MiniRect
        {
            get;
            set;
        }

        Rectangle ShadowRect
        {
            get;
            set;
        }

        Point NextIndex
        {
            get;
            set;
        }

        Color Color1
        {
            get;
            set;
        }

        int Index1
        {
            get;
            set;
        }

        int Index2
        {
            get;
            set;
        }
        Tile Item
        {
            get;
            set;
        }
        List<Tile> AdjItem
        {
            get;
            set;
        }

        void Discover();
        void Effect();
        void ExaminEffect();
    }
}
