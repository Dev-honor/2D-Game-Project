using UnityEngine;
public class FallingBlock : MonoBehaviour {

    public Vector2 speedMinMax;
    float _speed;

    public float visibleHeightThreshold;

    void Start() {
        _speed = Mathf.Lerp (speedMinMax.x, speedMinMax.y, Difficulty.GetDifficultyPercent ());
        visibleHeightThreshold = -Camera.main.orthographicSize - transform.localScale.y;
    }

    void Update() {
        transform.Translate (Vector3.down * _speed * Time.deltaTime, Space.Self);

        if (transform.position.y < visibleHeightThreshold) {
            Destroy (gameObject);
        }
    }
}