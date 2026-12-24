using UnityEngine;

// Engine ki awaaz speed ke saath tez hoti hai, coin collect par ding bajta hai.
// Setup: terrain wale "object" par lagao, dono sound files assign karo.
public class HillClimbSound : MonoBehaviour
{
    [Tooltip("Engine ki loop wali awaaz.")]
    public AudioClip engineClip;
    [Tooltip("Coin collect honay ki awaaz.")]
    public AudioClip coinClip;
    [Tooltip("Fuel canister collect honay ki awaaz.")]
    public AudioClip fuelClip;
    [Tooltip("Engine ki awaaz kitni tez ho. Zyada value = zyada awaaz.")]
    [Range(0f, 1f)] public float engineVolume = 0.6f;

    private AudioSource engineSource;
    private AudioSource coinSource;
    private HillClimbCarController car;
    private Rigidbody2D body;
    private HillClimbCoinSpawner coins;
    private int lastCoins;
    private HillClimbFuel fuel;
    private float lastFuel = 1f;

    private void Awake()
    {
        car = FindFirstObjectByType<HillClimbCarController>();
        coins = FindFirstObjectByType<HillClimbCoinSpawner>();
        fuel = FindFirstObjectByType<HillClimbFuel>();
        if (car != null) body = car.GetComponent<Rigidbody2D>();

        engineSource = gameObject.AddComponent<AudioSource>();
        engineSource.clip = engineClip;
        engineSource.loop = true;
        engineSource.volume = engineVolume;
        if (engineClip != null) engineSource.Play();

        coinSource = gameObject.AddComponent<AudioSource>();
        coinSource.volume = 0.8f;
        if (coins != null) lastCoins = coins.CoinsCollected;
    }

    private void Update()
    {
        // Accelerator dabane par engine ki awaaz foran tez aur unchi hoti hai,
        // chhorne par wapas idle par aa jati hai, bilkul asli car ki tarah.
        // Menu, Pause ya Game Over par time ruka hota hai, wahan engine
        // ki awaaz band kar do. Game chalne par khud wapas aa jayegi.
        if (engineSource != null && Time.timeScale == 0f)
        {
            engineSource.volume = Mathf.Lerp(engineSource.volume, 0f,
                Time.unscaledDeltaTime * 8f);
            return;
        }

        if (body != null && engineSource != null && car != null)
        {
            float speed = body.linearVelocity.magnitude;
            float speedPart = Mathf.Clamp(speed / 14f, 0f, 0.7f);
            float gasPart = car.GasHeld ? 0.9f : (car.BrakeHeld ? 0.45f : 0f);
            float targetPitch = 0.65f + speedPart + gasPart + Mathf.Sin(Time.time * 9f) * 0.015f;
            engineSource.pitch = Mathf.Lerp(engineSource.pitch, targetPitch,
                Time.deltaTime * (targetPitch > engineSource.pitch ? 2.2f : 3.5f));
            // Awaaz bhi speed aur gas ke saath barhti hai: khari car halki,
            // tez car full awaaz. Natural feel isi se aati hai.
            float volumePart = 0.45f + speedPart * 0.6f + (car.GasHeld ? 0.35f : 0f);
            float targetVolume = Mathf.Clamp(engineVolume * volumePart / 0.6f, 0f, 1f);
            engineSource.volume = Mathf.Lerp(engineSource.volume, targetVolume,
                Time.deltaTime * 6f);
        }

        // Fuel achanak full ho jaye to matlab canister collect hua.
        if (fuel != null)
        {
            if (fuel.Fuel01 > lastFuel + 0.05f && fuelClip != null)
                coinSource.PlayOneShot(fuelClip);
            lastFuel = fuel.Fuel01;
        }

        if (coins != null && coins.CoinsCollected > lastCoins)
        {
            lastCoins = coins.CoinsCollected;
            if (coinClip != null) coinSource.PlayOneShot(coinClip);
        }
    }
}
