using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour {
    private Light flickeringLight;
    [SerializeField] private float minIntensity = 0.2f;
    [SerializeField] private float maxIntensity = 0.8f;

    public bool IsFlicker { get; set; } = true;
	
    // Use this for initialization
	void Awake () {
        flickeringLight = GetComponent<Light>();
        StartCoroutine(Flicker());    	
	}

    IEnumerator Flicker()
    {
        while (IsFlicker)
        {
            if (Random.Range(0, 2) % 2 == 0)
            {
                yield return new WaitForSeconds(Random.Range(0.1f, 0.5f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.5f, 1.0f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.8f, 1.0f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.8f, 1.0f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.8f, 1.0f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.5f, 1.0f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.3f, 0.4f));

                flickeringLight.intensity = Random.Range(minIntensity, minIntensity + 0.2f);
                yield return new WaitForSeconds(Random.Range(0.2f, 0.4f));
                flickeringLight.intensity = maxIntensity;

                yield return new WaitForSeconds(Random.Range(0.5f, 1.0f));
            }
            else
            {
                yield return new WaitForSeconds(Random.Range(0.2f, 0.5f));
            }
        }
    }
}
