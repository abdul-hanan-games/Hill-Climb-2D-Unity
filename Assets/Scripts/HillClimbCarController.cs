using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Hill Climb style 2D car controller.
// Setup:
// 1. Car Body object par Rigidbody2D, BoxCollider2D aur ye script lagao.
// 2. Front aur Rear wheel alag GameObjects hon. Har wheel par SpriteRenderer,
//    Rigidbody2D aur CircleCollider2D ho.
// 3. Car Body par do WheelJoint2D lagao. Ek ka Connected Body front wheel,
//    dusre ka Connected Body rear wheel rakho.
// 4. Is script ke Front Wheel Joint aur Rear Wheel Joint fields mein wohi
//    do WheelJoint2D drag karo.
// 5. TerrainGenerator ke Player field mein Car Body drag karo.
//
// Controls:
// D ya Right Arrow = Gas
// A ya Left Arrow  = Brake / Reverse
// Hawa mein Gas car ko peeche ghumata hai, Brake aage ghumata hai.

[RequireComponent(typeof(Rigidbody2D))]
public class HillClimbCarController : MonoBehaviour
{
    [Header("Wheel Joints")]
    public WheelJoint2D frontWheelJoint;
    public WheelJoint2D rearWheelJoint;

    [Header("Drive")]
    [Tooltip("Wheel ki zyada se zyada motor speed, degrees per second mein.")]
    public float driveMotorSpeed = 1600f;
    [Tooltip("Brake dabane par reverse motor speed.")]
    public float reverseMotorSpeed = 700f;
    [Tooltip("Motor ki taqat. Car pahari par na charhe to isay barhao.")]
    public float motorTorque = 250f;
    [Tooltip("Gas chhorne par halki engine braking.")]
    public float engineBrakeTorque = 25f;

    [Header("Suspension")]
    [Tooltip("Suspension ki sakhti. Kam value = naram, zyada jhoola. Zyada value = sakht, kam jhoola.")]
    public float suspensionFrequency = 3f;
    [Tooltip("Jhoola kitni jaldi ruke. Kam = zyada dair uchhle, zyada = jaldi settle ho.")]
    public float suspensionDamping = 0.5f;

    [Header("Air Control")]
    [Tooltip("Hawa mein car ko ghumane wali taqat.")]
    public float airTorque = 8f;

    [Header("Camera Follow")]
    [Tooltip("Khaali ho to Main Camera khud use hoga.")]
    public Camera followCamera;
    public Vector3 cameraOffset = new Vector3(2.5f, 1.5f, -10f);
    public float cameraSmoothTime = 0.25f;

    private Rigidbody2D body;
    private Vector3 cameraVelocity;
    private float startX;
    private bool gasButtonHeld;
    private HillClimbFuel fuel;
    private bool brakeButtonHeld;
    private readonly List<ContactPoint2D> contacts = new List<ContactPoint2D>();

    public float DistanceMeters => Mathf.Max(0f, transform.position.x - startX);
    public float SpeedKmh => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;
    public bool IsGrounded => IsWheelGrounded(frontWheelJoint) || IsWheelGrounded(rearWheelJoint);

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        fuel = FindFirstObjectByType<HillClimbFuel>();
        startX = transform.position.x;

        // Wazan ka center neeche rakhne se car gas par peeche nahi ultti.
        body.centerOfMass = new Vector2(0f, -0.35f);
        body.angularDamping = 0.5f;

        // Car ki body par ragad (friction) taqreeban zero rakho, taake
        // body zameen se ragad kha kar car ko aage na dhakele.
        // Aage badhna sirf tyres ka kaam hai.
        Collider2D bodyCollider = GetComponent<Collider2D>();
        if (bodyCollider != null)
        {
            bodyCollider.sharedMaterial = new PhysicsMaterial2D("CarBody")
            {
                friction = 0.05f,
                bounciness = 0f
            };
        }

        if (followCamera == null)
        {
            followCamera = Camera.main;
        }

        ConfigureJoint(frontWheelJoint);
        ConfigureJoint(rearWheelJoint);
    }

    private void FixedUpdate()
    {
        // Fuel khatam ho to gas aur brake dono kaam chhor dete hain,
        // car sirf apni raftaar se aahista aahista rukti hai.
        bool fuelEmpty = fuel != null && fuel.IsEmpty;
        bool gas = !fuelEmpty && (gasButtonHeld || IsGasKeyPressed());
        bool brake = !fuelEmpty && (brakeButtonHeld || IsBrakeKeyPressed());

        float targetMotorSpeed = 0f;
        float targetTorque = engineBrakeTorque;

        if (gas)
        {
            // Unity 2D mein aage roll hona clockwise hai, is liye speed negative hai.
            targetMotorSpeed = -driveMotorSpeed;
            targetTorque = motorTorque;
        }
        else if (brake)
        {
            targetMotorSpeed = reverseMotorSpeed;
            targetTorque = motorTorque;
        }

        // Motor sirf us tyre par chalega jo zameen ko chhu raha ho.
        // Agar car peeche wale hisse par khari ho aur tyre hawa mein hon,
        // to gas dabane se car aage nahi sarkegi, bilkul asal car ki tarah.
        SetMotor(frontWheelJoint, targetMotorSpeed, targetTorque,
            IsWheelGrounded(frontWheelJoint));
        SetMotor(rearWheelJoint, targetMotorSpeed, targetTorque,
            IsWheelGrounded(rearWheelJoint));

        if (!IsGrounded)
        {
            if (gas)
            {
                body.AddTorque(airTorque);
            }
            else if (brake)
            {
                body.AddTorque(-airTorque);
            }
        }
    }

    private void LateUpdate()
    {
        if (followCamera == null) return;

        Vector3 targetPosition = transform.position + cameraOffset;
        targetPosition.z = cameraOffset.z;

        followCamera.transform.position = Vector3.SmoothDamp(
            followCamera.transform.position,
            targetPosition,
            ref cameraVelocity,
            cameraSmoothTime
        );
    }

    private void ConfigureJoint(WheelJoint2D joint)
    {
        if (joint == null) return;

        joint.useMotor = true;

        JointSuspension2D suspension = joint.suspension;
        suspension.frequency = suspensionFrequency;
        suspension.dampingRatio = suspensionDamping;
        suspension.angle = 90f;
        joint.suspension = suspension;
    }

    private void SetMotor(WheelJoint2D joint, float motorSpeed, float maxTorque,
        bool grounded)
    {
        if (joint == null) return;

        if (!grounded)
        {
            joint.useMotor = false;
            return;
        }

        JointMotor2D motor = joint.motor;
        motor.motorSpeed = motorSpeed;
        motor.maxMotorTorque = maxTorque;
        joint.motor = motor;
        joint.useMotor = true;
    }

    private bool IsWheelGrounded(WheelJoint2D joint)
    {
        if (joint == null || joint.connectedBody == null) return false;

        contacts.Clear();
        joint.connectedBody.GetContacts(contacts);

        foreach (ContactPoint2D contact in contacts)
        {
            if (contact.normal.y > 0f)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsGasKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        return keyboard != null &&
               (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed);
#else
        return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
#endif
    }

    private bool IsBrakeKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        return keyboard != null &&
               (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
#else
        return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
#endif
    }

    // Mobile UI buttons ke liye: button ke Pointer Down par GasDown,
    // Pointer Up par GasUp call karo. Brake ke liye bhi isi tarah.
    public bool GasHeld => !(fuel != null && fuel.IsEmpty) && (gasButtonHeld || IsGasKeyPressed());
    public bool BrakeHeld => !(fuel != null && fuel.IsEmpty) && (brakeButtonHeld || IsBrakeKeyPressed());

    public void GasDown() => gasButtonHeld = true;
    public void GasUp() => gasButtonHeld = false;
    public void BrakeDown() => brakeButtonHeld = true;
    public void BrakeUp() => brakeButtonHeld = false;
}
