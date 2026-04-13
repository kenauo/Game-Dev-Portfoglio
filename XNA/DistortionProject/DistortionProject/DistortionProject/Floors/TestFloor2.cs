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
using DistortionProject.Tiles;

namespace DistortionProject.Floors
{
    class TestFloor2 : Floor
    {
        public TestFloor2(Game game, Layers.Map map)
            : base(game, map)
        {
        }

        public override List<Tile> loadItems()
        {
            adjustSwitch();
            changeMove();
           
            return Item;
        }
        public override void EditFloor()
        {
            floor[22][15] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[22][16] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[22][17] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[22][18] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[22][19] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[22][20] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[22][21] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[23][15] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[23][16] = new FloorTile(floorTileSheet, floorTile.open);
            floor[23][17] = new FloorTile(floorTileSheet, floorTile.open);
            floor[23][18] = new FloorTile(floorTileSheet, floorTile.open);
            floor[23][19] = new FloorTile(floorTileSheet, floorTile.open);
            floor[23][20] = new FloorTile(floorTileSheet, floorTile.open);
            floor[23][21] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[24][15] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[24][16] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][17] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][18] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][19] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][20] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][21] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[25][15] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[25][16] = new FloorTile(floorTileSheet, floorTile.open);
            floor[25][17] = new FloorTile(floorTileSheet, floorTile.open);
            floor[25][18] = new FloorTile(floorTileSheet, floorTile.open);
            floor[25][19] = new FloorTile(floorTileSheet, floorTile.open);
            floor[25][20] = new FloorTile(floorTileSheet, floorTile.open);
            floor[25][21] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[26][15] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[26][16] = new FloorTile(floorTileSheet, floorTile.open);
            floor[26][17] = new FloorTile(floorTileSheet, floorTile.open);
            floor[26][18] = new FloorTile(floorTileSheet, floorTile.open);
            floor[26][19] = new FloorTile(floorTileSheet, floorTile.open);
            floor[26][20] = new FloorTile(floorTileSheet, floorTile.open);
            floor[26][21] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[27][15] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[27][16] = new FloorTile(floorTileSheet, floorTile.open);
            floor[27][17] = new FloorTile(floorTileSheet, floorTile.open);
            floor[27][18] = new FloorTile(floorTileSheet, floorTile.open);
            floor[27][19] = new FloorTile(floorTileSheet, floorTile.open);
            floor[27][20] = new FloorTile(floorTileSheet, floorTile.open);
            floor[27][21] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[28][15] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[28][16] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[28][17] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[28][18] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[28][19] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[28][20] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[28][21] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
        }
    }
}
