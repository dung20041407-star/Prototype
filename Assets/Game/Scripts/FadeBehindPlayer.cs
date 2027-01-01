using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

[RequireComponent(typeof(SpriteRenderer))]
[DisallowMultipleComponent]
public sealed class FadeBehindPlayer : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float fadedOpacity = 0.35f;
    [SerializeField, Min(0f)] private float fadeSeconds = 0.18f;

    private SpriteRenderer obstacle;
    private float originalAlpha;
    private float opacity;

    private void OnEnable()
    {
        obstacle = GetComponent<SpriteRenderer>();
        originalAlpha = obstacle.color.a;
        opacity = 1f;
    }

    private void OnDisable()
    {
        if (obstacle && opacity != 1f) SetOpacity(1f);
    }

    private void LateUpdate()
    {
        var player = PlayerDontDestroyOnload.Instance;
        bool hidden = player && obstacle.enabled && obstacle.sprite &&
                      CoversPlayer(player.transform.position);
        float target = hidden ? fadedOpacity : 1f;
        if (opacity == target) return;
        SetOpacity(fadeSeconds <= 0f || fadedOpacity >= 1f ? target :
            Mathf.MoveTowards(opacity, target, (1f - fadedOpacity) * Time.deltaTime / fadeSeconds));
    }

    private void SetOpacity(float value)
    {
        opacity = value;
        Color color = obstacle.color;
        color.a = originalAlpha * opacity;
        obstacle.color = color;
    }

    private bool CoversPlayer(Vector3 position)
    {
        Bounds bounds = obstacle.bounds;
        float sortY = obstacle.spriteSortPoint == SpriteSortPoint.Pivot
            ? transform.position.y : bounds.center.y;
        if (position.y <= sortY) return false;
        if (position.x < bounds.min.x - 0.15f || position.x > bounds.max.x + 0.15f ||
            position.y > bounds.max.y + 0.4f || position.y < bounds.min.y - 0.25f)
            return false;

        // Sample the body, not the weapon or the transparent padding of attack frames.
        return Contains(position) || Contains(position + Vector3.up * 0.24f) ||
               Contains(position + Vector3.down * 0.32f) ||
               Contains(position + Vector3.left * 0.15f) ||
               Contains(position + Vector3.right * 0.15f);
    }

    private bool Contains(Vector3 worldPoint)
    {
        Vector2 point = transform.InverseTransformPoint(worldPoint);
        if (obstacle.flipX) point.x = -point.x;
        if (obstacle.flipY) point.y = -point.y;

        // Read the current frame's tight mesh without allocating vertex arrays.
        Sprite sprite = obstacle.sprite;
        var vertices = sprite.GetVertexAttribute<Vector3>(VertexAttribute.Position);
        var indices = sprite.GetIndices();
        for (int i = 0; i < indices.Length; i += 3)
        {
            Vector2 a = vertices[indices[i]];
            Vector2 b = vertices[indices[i + 1]];
            Vector2 c = vertices[indices[i + 2]];
            float ab = Cross(b - a, point - a);
            float bc = Cross(c - b, point - b);
            float ca = Cross(a - c, point - c);
            if ((ab >= 0 && bc >= 0 && ca >= 0) || (ab <= 0 && bc <= 0 && ca <= 0))
                return true;
        }
        return false;
    }

    private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
}
