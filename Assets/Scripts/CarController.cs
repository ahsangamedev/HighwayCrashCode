using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    public WheelCollider frontRightWheelCollider;
    public WheelCollider backRightWheelCollider;
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider backLeftWheelCollider;


    public Transform frontRightWheelTransform;
    public Transform frontLeftWheelTransform;
    public Transform backRightWheelTransform;
    public Transform backLeftWheelTransform;


    public Transform carCentreOfMassTransform;
    public Rigidbody rigidBody;


    [SerializeField] UIManager uiManager;

    public float motorForce = 100f;
    public float steeringAngle = 30f;
    public float brakeForce = 1000f;

    


    float verticalInput;
    float horizontalInput;
    // Start is called before the first frame update

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }


    void Start()
    {
        rigidBody.centerOfMass = carCentreOfMassTransform.localPosition;
    }


    public void SetUiManager(UIManager manager) {
        uiManager = manager;
    
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MotorForce();
        UpdateWheels();

        GetInput();
        Steering();

        ApplyBrakes();
        PowerSteering();

        print(CarSpeed());
    }


    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }


    void ApplyBrakes()
    {

        if (Input.GetKey(KeyCode.Space))
        {
            frontRightWheelCollider.brakeTorque = brakeForce;
            backRightWheelCollider.brakeTorque = brakeForce;
            frontLeftWheelCollider.brakeTorque = brakeForce;
            backLeftWheelCollider.brakeTorque = brakeForce;

            rigidBody.drag = 1f;

        }
        else
        {
            frontRightWheelCollider.brakeTorque = 0f;
            backRightWheelCollider.brakeTorque = 0f;
            frontLeftWheelCollider.brakeTorque = 0f;
            backLeftWheelCollider.brakeTorque = 0f;

            rigidBody.drag = 0f;
        }
        
    }

    void MotorForce()
    {
        frontRightWheelCollider.motorTorque = motorForce * verticalInput;
        frontLeftWheelCollider.motorTorque = motorForce * verticalInput;
    }

    void Steering()
    {
        frontRightWheelCollider.steerAngle = steeringAngle * horizontalInput;
        frontLeftWheelCollider.steerAngle = steeringAngle * horizontalInput;
    }

    void PowerSteering()
    {
        if(horizontalInput == 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0,0,0), Time.deltaTime);
        }


    }


    void UpdateWheels()
    {
        RotateWheel(frontRightWheelCollider, frontRightWheelTransform);
        RotateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        RotateWheel(backRightWheelCollider, backRightWheelTransform);
        RotateWheel(backLeftWheelCollider, backLeftWheelTransform);
    }

    void RotateWheel(WheelCollider wheelCollider, Transform tranform)
    {
        Vector3 pos;
        Quaternion rot;

        wheelCollider.GetWorldPose(out pos, out rot);

        tranform.position = pos;
        tranform.rotation = rot;
    }


    public float CarSpeed()
    {
        float speed = rigidBody.velocity.magnitude * 1.609f;
        return speed;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "TrafficVehicle")
        {



            StartCoroutine(GameOverDelay());
            
        }
    }

    IEnumerator GameOverDelay()
    {
        GetComponent<CarSound>().PlayHitSound();
        yield return new WaitForSeconds(1f);
        AudioManager.instance.StopLevel01Music();

        GetComponent<CarSound>().StopAllCarsSound();

        uiManager.GameOver();

    }



}
