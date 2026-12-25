using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LLib
{
    public class EnvironmentLight : MonoBehaviour
    {
        [SerializeField] private Color _dayColor = Color.white;
        [SerializeField] private Color _nightColor = Color.blue;

        [SerializeField] private float _dayIntensity = 1f;
        [SerializeField] private float _nightIntensity = 0.5f;

        private Light _light;
        private Light2D _light2D;
        
        private EnvironmentManager Manager => EnvironmentManager.Instance;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _light2D = GetComponent<Light2D>();
        }

        private void Start()
        {
            if (Manager == null)
            {
                enabled = false;
            }
            
            Manager.environmentLights.Add(this);
        }

        private void OnDestroy()
        {
            if (Manager != null)
            {
                Manager.environmentLights.Remove(this);
            }
        }

        public void Apply(float t)
        {
            Color color = Color.Lerp(_dayColor, _nightColor, t);
            float intensity = Mathf.Lerp(_dayIntensity, _nightIntensity, t);

            if (_light != null)
            {
                _light.color = color;
                _light.intensity = intensity;
            }

            if (_light2D != null)
            {
                _light2D.color = color;
                _light2D.intensity = intensity;
            }
        }
    }
}

