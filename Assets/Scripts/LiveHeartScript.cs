using TMPro;
using UnityEngine;

public class LiveHeartScript : MonoBehaviour
{
    private Vector3 _targetPosition;
    private Vector3 _targetSize;
    private Vector3 _startPosition;
    private Vector3 _startSize;
    private float _totalDistance;
    private TextMeshProUGUI _text;

    public void SetLiveHeart(Vector3 target, TextMeshProUGUI text)
    {
        _targetPosition = target;
        _text = text;
        _startPosition = transform.position;
        _startSize = transform.localScale;

        float size = (float)Screen.width / Screen.height * 1.15f;
        _targetSize = new Vector3(size, size, 0);
        _targetPosition.z = _startPosition.z;
        _totalDistance = Vector3.Distance(_startPosition, _targetPosition);
    }

    void Update()
    {
        Vector3 position = transform.position;
        _targetPosition.z = position.z;
        float distance = Vector3.Distance(_targetPosition, position);
        float distanceFromStart = Vector3.Distance(_startPosition, position);

        MoveToHeart(distance, distanceFromStart);
        ChangeSize(distanceFromStart);
    }

    private void MoveToHeart(float distance, float distanceFromStart)
    {
        // ≈сли закончил движение
        if (distance <= 0.005f)
        {
            // √арантированно устанавливаем точный финальный размер.
            transform.localScale = _targetSize;
            _text.text = PlayerPrefs.GetInt("Lives").ToString();
            Destroy(gameObject);
            return;
        }

        float speed = distanceFromStart <= 0.1f ? distanceFromStart + 0.7f : distance / 0.1f;
        speed = Mathf.Min(speed, 15f);
        MainUtils.MoveToWaypoint(_targetPosition, gameObject, speed);
    }

    private void ChangeSize(float distanceFromStart)
    {
        if (_totalDistance <= Mathf.Epsilon)
        {
            transform.localScale = _targetSize;
            return;
        }

        float progress = Mathf.Clamp01(distanceFromStart / _totalDistance);
        // ¬ начале размер мен€етс€ немного быстрее, а ближе к цели плавно догон€ет target.
        // ѕри progress = 1 easedProgress тоже всегда равен 1, поэтому финальный размер точный.
        float easedProgress = 1f - Mathf.Pow(1f - progress, 2f);
        transform.localScale = Vector3.Lerp(_startSize, _targetSize, easedProgress);
    }
}
