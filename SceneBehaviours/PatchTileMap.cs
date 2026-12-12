using UnityEngine;
using tk2dRuntime.TileMap;

public class PatchTileMap : MonoBehaviour
{
    public int width;
    public int height;
    public int columns;
    public int rows;
    public int partSizeX;
    public int partSizeY;
    public GameObject renderData;

    private void Awake()
    {
        // use default tile map values when the scene does not set them
        if (width <= 0)
        {
            width = 30;
        }

        if (height <= 0)
        {
            height = 17;
        }

        if (columns <= 0)
        {
            columns = 1;
        }

        if (rows <= 0)
        {
            rows = 1;
        }

        if (partSizeX <= 0)
        {
            partSizeX = width;
        }

        if (partSizeY <= 0)
        {
            partSizeY = height;
        }

        if (renderData == null)
        {
            // finds tile map data in the scene
            renderData = GameObject.Find("TileMap Render Data");
        }

        if (renderData == null)
        {
            return;
        }

        // sets up the tile map using the scene data
        tk2dTileMap tileMap = gameObject.AddComponent<tk2dTileMap>();
        Transform chunk = renderData.transform.Find("Scenemap/Chunk 0 0");
        if (chunk == null)
        {
            // use the first chunk if it doesnt not have usual name
            chunk = renderData.transform.GetChild(0);
        }

        tileMap.renderData = renderData;
        tileMap.width = width;
        tileMap.height = height;
        tileMap.partitionSizeX = partSizeX;
        tileMap.partitionSizeY = partSizeY;
        tileMap.Layers = new Layer[]
        {
            new Layer(0, width, height, partSizeX, partSizeY)
            {
                gameObject = chunk.gameObject,
                numColumns = columns,
                numRows = rows
            }
        };
        tileMap.ColorChannel = new ColorChannel(width, height, partSizeX, partSizeY)
        {
            clearColor = Color.white,
            numColumns = columns,
            numRows = rows
        };
    }
}
