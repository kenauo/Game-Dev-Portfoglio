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
    abstract class Floor
    {
        public Texture2D floorTileSheet;
        public List<FloorTile[]> floor = new List<FloorTile[]>();
        public List<Tile> Item = new List<Tile>();
        public Game game;
        public Layers.Map map;

        public Floor(Game game, Layers.Map map)
        {
            this.game = game;
            this.floorTileSheet = game.Content.Load<Texture2D>("TileSheet");
            this.map = map;
        }

        public List<FloorTile[]> CreateFloor()
        {
            for (int i = 0; i < 50; i++)
            {
                FloorTile[] tileRow = new FloorTile[100];
                for (int a = 0; a < 50; a++)
                {
                    tileRow[a] = new FloorTile(floorTileSheet,floorTile.empty);
                }
                floor.Add(tileRow);
            }
            FloorTile[] dummyBlock = { new FloorTile(floorTileSheet, floorTile.empty) };
            floor.Add(dummyBlock);

            EditFloor();

            return floor;
        }
        public abstract List<Tile> loadItems();
        public void adjustSwitch()
        {
            List<Tile> switches = new List<Tile>();
            for (int i = 0; i < Item.Count; i++)
            {
                if (Item[i].TName == TileName.Switch)
                {
                    switches.Add(Item[i]);
                }
            }

            for (int i = 0; i < switches.Count; i++)
            {
                for (int a = 0; a < Item.Count; a++)
                {
                    if (Item[a].TName == TileName.SwitchBlock && switches[i].Color1 == Item[a].Color1)
                    {
                        switches[i].AdjItem.Add(Item[a]);
                    }
                }
            }
        }
        public void changeMove()
        {
            for (int i = 0; i < Item.Count; i++)
            {
                floor[Item[i].Index1][Item[i].Index2].Item = Item[i];

                if (Item[i].AllowMove)
                {
                    int nextX = Item[i].Index1;
                    int nextY = Item[i].Index2 + 1;

                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    floor[nextX][nextY].setFloorType(floor[nextX][nextY].Floortile1);

                    if (floor[nextX][nextY].Discovered)
                    {
                        floor[nextX][nextY].Discover();
                    }

                    nextX = Item[i].Index1;
                    nextY = Item[i].Index2 - 1;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    floor[nextX][nextY].setFloorType(floor[nextX][nextY].Floortile1);

                    if (floor[nextX][nextY].Discovered)
                    {
                        floor[nextX][nextY].Discover();
                    }

                    nextX = Item[i].Index1 + 1;
                    nextY = Item[i].Index2;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    floor[nextX][nextY].setFloorType(floor[nextX][nextY].Floortile1);

                    if (floor[nextX][nextY].Discovered)
                    {
                        floor[nextX][nextY].Discover();
                    }

                    nextX = Item[i].Index1 - 1;
                    nextY = Item[i].Index2;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    floor[nextX][nextY].setFloorType(floor[nextX][nextY].Floortile1);

                    if (floor[nextX][nextY].Discovered)
                    {
                        floor[nextX][nextY].Discover();
                    }
                }
            }
            for (int i = 0; i < Item.Count; i++)
            {
                if(!Item[i].AllowMove)
                {
                    int nextX = Item[i].Index1;
                    int nextY = Item[i].Index2 + 1;

                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    if (floor[nextX][nextY].Up)
                    {
                        floor[nextX][nextY].AdjItem.Add(floor[Item[i].Index1][Item[i].Index2]);
                    }
                    floor[nextX][nextY].Up = false;
                    
                    

                    nextX = Item[i].Index1;
                    nextY = Item[i].Index2 - 1;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    if (floor[nextX][nextY].Down)
                    {
                        floor[nextX][nextY].AdjItem.Add(floor[Item[i].Index1][Item[i].Index2]);
                    }
                    floor[nextX][nextY].Down = false;
                   

                    nextX = Item[i].Index1 + 1;
                    nextY = Item[i].Index2;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    if (floor[nextX][nextY].Left)
                    {
                        floor[nextX][nextY].AdjItem.Add(floor[Item[i].Index1][Item[i].Index2]);
                    }
                    floor[nextX][nextY].Left = false;
                    

                    nextX = Item[i].Index1 - 1;
                    nextY = Item[i].Index2;
                    if (nextX < 0 || nextX > 49 || nextY < 0 || nextY > 49)
                    {
                        nextX = 50;
                        nextY = 0;
                    }
                    if (floor[nextX][nextY].Right)
                    {
                        floor[nextX][nextY].AdjItem.Add(floor[Item[i].Index1][Item[i].Index2]);
                    }
                    floor[nextX][nextY].Right = false;
                    
                }
            }

        }
        public abstract void EditFloor();
    }
}
