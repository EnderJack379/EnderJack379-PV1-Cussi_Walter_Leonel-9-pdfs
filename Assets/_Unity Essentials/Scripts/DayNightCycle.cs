using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Light))]
public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duración real (segundos) que tarda un día completo (360°)")]
    public float secondsPerDay = 120f;

    [Tooltip("Inicio del día en horas (0 - 24). 0 = medianoche, 12 = mediodía")]
    [Range(0f, 24f)]
    public float startHour = 8f;

    [Tooltip("Velocidad multipicativa para acelerar/ralentizar el ciclo en runtime")]
    public float timeScale = 1f;

    [Tooltip("Si está activado, el ciclo se pausa en el editor y en runtime")]
    public bool paused = false;

    [Tooltip("Eje local alrededor del cual rota la luz (por defecto X: rotación sol/altura)")]
    public Vector3 rotationAxis = Vector3.right;

    [Tooltip("Si true, el objeto rotará también en Play Mode solamente (ignora ExecuteAlways en editor)")]
    public bool applyInEditor = true;

    // Hora actual en el día (0..24)
    [SerializeField, HideInInspector]
    private float currentHour;

    private void OnEnable()
    {
        // Inicializa la hora actual según startHour si no hay valor previo
        currentHour = startHour % 24f;
        ApplyRotationFromHour(currentHour);
    }

    private void Update()
    {
        if (!Application.isPlaying && !applyInEditor) return;
        if (secondsPerDay <= 0f) return;
        if (paused) return;

        float delta = Time.deltaTime * timeScale;
        // progreso del día: 24 horas => 360 grados
        float hoursPerSecond = 24f / secondsPerDay;
        currentHour += hoursPerSecond * delta;
        currentHour %= 24f;

        ApplyRotationFromHour(currentHour);
    }

    private void ApplyRotationFromHour(float hour)
    {
        // Convertir horas (0..24) a ángulo: 0h -> -90° (medianoche bajo el horizonte)
        // 6h -> 0° (amanecer), 12h -> 90° (mediodía alto), 18h -> 180° (atardecer)
        float angle = (hour / 24f) * 360f - 90f;
        Quaternion rot = Quaternion.AngleAxis(angle, rotationAxis.normalized);
        transform.localRotation = rot;
    }

    // API pública para obtener progreso o ajustar la hora
    public float GetCurrentHour() => currentHour;
    public void SetCurrentHour(float hour)
    {
        currentHour = Mathf.Repeat(hour, 24f);
        ApplyRotationFromHour(currentHour);
    }
}