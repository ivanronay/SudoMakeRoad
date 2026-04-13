using Sudo_Make_Road.Model;
using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.ViewModel.ViewModels;
using Sudo_Make_Road.ViewModel.TextureHandling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.Prerendering
{
    public class ChunkManager
    {
        private GameModel _model;
        private GameViewModel _gameVM;
        public Dictionary<Vector<int>, ImageSource> Chunks { get; private set; }
        public ChunkManager(GameModel _model, GameViewModel _gameVM)
        {
            this._model = _model;
            this._gameVM = _gameVM;
            Chunks = new();
        }
        public void BakeAllMapChunks(TextureProvider textureProvider)
        {
            //Calculate how many chunks we need
            int chunksX_cnt = _model.Map.Width  / MapViewModel.CHUNK_SIZE_TILES;
            int chunksY_cnt = _model.Map.Height / MapViewModel.CHUNK_SIZE_TILES;

            for (int chunkY = 0; chunkY < chunksY_cnt; chunkY++)
            {
                for (int chunkX = 0; chunkX < chunksX_cnt; chunkX++)
                {
                    Chunks[new Vector<int>(chunkX, chunkY)] = BakeSingleChunk(textureProvider, chunkX, chunkY, 32);
                }
            }
        }
        //Resolution variable is not needed, leave it, so we can easily change default image size
        public ImageSource BakeSingleChunk(TextureProvider textureProvider, int chunkX, int chunkY, int resolution)
        {
            //the chunk's size in pixels
            int chunkPixelSize = MapViewModel.CHUNK_SIZE_TILES * resolution;

            //Creates blank image (96 is standard Windows DPI, Pbgra32 is fastest rendering format)
            RenderTargetBitmap chunkImage = new RenderTargetBitmap(chunkPixelSize, chunkPixelSize, 96, 96, PixelFormats.Pbgra32);

            //Creates a blank canvas
            DrawingVisual visual = new DrawingVisual();

            using (DrawingContext dc = visual.RenderOpen())
            {
                // Loop trough the chunks
                for (int localY = 0; localY < MapViewModel.CHUNK_SIZE_TILES; localY++)
                {
                    for (int localX = 0; localX < MapViewModel.CHUNK_SIZE_TILES; localX++)
                    {
                        // Chunk's word cordinate
                        int wordX = (chunkX * MapViewModel.CHUNK_SIZE_TILES) + localX;
                        int wordY = (chunkY * MapViewModel.CHUNK_SIZE_TILES) + localY;

                        if (wordX >= _model.Map.Width || wordY >= _model.Map.Height) continue;

                        BitmapSource texture = textureProvider.GetTexture(_model.Map[wordX, wordY].StaticObject);
                        dc.DrawImage(texture, new Rect(localX * resolution, localY * resolution, resolution, resolution));
                    }

                }
            }

            chunkImage.Render(visual);
            chunkImage.Freeze();

            return chunkImage;
        }
    }
}
