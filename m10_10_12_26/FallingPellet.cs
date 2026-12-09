using UnityEngine;
public class FallingPellet : MonoBehaviour
{
public float fallSpeed = 3f;
void Update()
{
transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
if (transform.position.y < -6f)
{
Destroy(gameObject);
}
}
}
