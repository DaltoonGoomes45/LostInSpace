using UnityEngine;
namespace LostInSpace.Environment
{
    [DefaultExecutionOrder(500)]
    public sealed class SignalParallax : MonoBehaviour
    {
        public Camera view;
        public SpriteRenderer[] layers;
        public Sprite[] backgrounds;
        public float[] speeds = { .09f, .32f };
        public float[] boundaries = { 32, 86 };
        public int Sector { get; private set; }
        void LateUpdate()
        {
            Vector3 p = view.transform.position;
            Sector = p.x < boundaries[0] ? 0 : p.x < boundaries[1] ? 1 : 2;
            for (int i=0;i<layers.Length;i++)
            {
                var layer = layers[i];
                var tile = backgrounds[Sector * layers.Length + i];
                if (layer.sprite != tile) layer.sprite = tile;
                float scale = Mathf.Max(1,view.orthographicSize / 5f);
                float width = tile.bounds.size.x * scale;
                int count = Mathf.CeilToInt(view.orthographicSize * view.aspect / width) + 1;
                layer.size = new Vector2((2*count+1)*tile.bounds.size.x,tile.bounds.size.y);
                layer.transform.localScale = Vector3.one * scale;
                layer.transform.position = new Vector3(p.x - Mathf.Repeat(p.x*speeds[i]+width*.5f,width)+width*.5f,
                    p.y - Mathf.Clamp(p.y*speeds[i],-.8f,.8f), 0);
            }
        }
    }
}
