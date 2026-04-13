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
    class TestFloor : Floor
    {
        public TestFloor(Game game, Layers.Map map)
            : base(game, map)
        {
        }

        public override List<Tile> loadItems()
        {
            Item.Add(new Tiles.Switch(game, Color.Green, 22, 30));
            Item.Add(new Tiles.SwitchBlock(game, Color.Green, 23, 31, true));
            Item.Add(new Tiles.SwitchBlock(game, Color.Green, 21, 27, true));
            Item.Add(new Tiles.SwitchBlock(game, Color.Green, 20, 28, false));
            Item.Add(new Tiles.SwitchBlock(game, Color.Green, 22, 26, false));
            Item.Add(new Tiles.SwitchBlock(game, Color.Green, 24, 30, false));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 21, 31));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 20, 31));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 19, 31));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 18, 27));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 20, 27));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 19, 27));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 18, 33));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 18, 34));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 18, 35));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 16, 31));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 16, 32));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 16, 33));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 16, 34));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 16, 35));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 30));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 31));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 32));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 33));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 34));
            Item.Add(new Tiles.OneWay(game, map, Color.Maroon, 14, 35));
            Item.Add(new Tiles.Teleporter(game, Color.White, 14, 29, new Point(17, 31)));
            Item.Add(new Tiles.Teleporter(game, Color.White, 16, 30, new Point(22, 33)));

            Item.Add(new Tiles.Stairs(game, map, Color.White, 24, 27, new TestFloor2(game, map), new Point(25, 18)));

            adjustSwitch();
            changeMove();
           
            return Item;
        }
        public override void EditFloor()
        {
            floor[14][29] = new FloorTile(floorTileSheet, floorTile.downBox);
            floor[14][30] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][31] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][32] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][33] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][34] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][35] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[14][36] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[15][36] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[16][30] = new FloorTile(floorTileSheet, floorTile.downBox);
            floor[16][31] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[16][32] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[16][33] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[16][34] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[16][35] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[16][36] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[17][24] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[17][25] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[17][26] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[17][27] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[17][28] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[17][31] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[17][32] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[17][36] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][24] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][27] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][28] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][31] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][32] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[18][33] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[18][34] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[18][35] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[18][36] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[19][24] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[19][27] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[19][28] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[19][29] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[19][30] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[19][31] = new FloorTile(floorTileSheet, floorTile.open);
            floor[19][32] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
            floor[19][36] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[20][24] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[20][27] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[20][28] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[20][29] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[20][30] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[20][31] = new FloorTile(floorTileSheet, floorTile.open);
            floor[20][32] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[20][33] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[20][34] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[20][35] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[20][36] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
            floor[21][24] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[21][27] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[21][28] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[21][29] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[21][30] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[21][31] = new FloorTile(floorTileSheet, floorTile.open);
            floor[21][32] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[21][33] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
            floor[22][24] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[22][25] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[22][26] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[22][27] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[22][28] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
            floor[22][30] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[22][31] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[22][32] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[22][33] = new FloorTile(floorTileSheet, floorTile.upBox);
            floor[23][26] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[23][27] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[23][28] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[23][31] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[23][32] = new FloorTile(floorTileSheet, floorTile.leftRightPassage);
            floor[23][34] = new FloorTile(floorTileSheet, floorTile.topLeftCorner);
            floor[23][35] = new FloorTile(floorTileSheet, floorTile.leftWall);
            floor[23][36] = new FloorTile(floorTileSheet, floorTile.bottomleftCorner);
            floor[24][26] = new FloorTile(floorTileSheet, floorTile.upWall);
            floor[24][27] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][28] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][29] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[24][30] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[24][31] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[24][32] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[24][33] = new FloorTile(floorTileSheet, floorTile.upDownPassage);
            floor[24][34] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][35] = new FloorTile(floorTileSheet, floorTile.open);
            floor[24][36] = new FloorTile(floorTileSheet, floorTile.downWall);
            floor[25][26] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[25][27] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[25][28] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);
            floor[25][34] = new FloorTile(floorTileSheet, floorTile.topRightCorner);
            floor[25][35] = new FloorTile(floorTileSheet, floorTile.rightWall);
            floor[25][36] = new FloorTile(floorTileSheet, floorTile.bottomRightCorner);


        }
    }
}
