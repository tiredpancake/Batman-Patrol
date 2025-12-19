using UnityEngine;


public class GothamPatrol : MonoBehaviour
{
    public enum BatmanState { Normal, Stealth, Alert }

    public BatmanState currentState = BatmanState.Normal;
    public bool isBatmobile = false;
    
    /// <summary>
    /// از دو متغیر پایینی برای عوض شدن بین ماشین و بتمن استفاده میشود 
    /// </summary>
    public GameObject batmanVisual;
    public GameObject batmobileVisual;
   
    public GameObject batSignal;     
    public GameObject alertLightRed; 
    public GameObject alertLightBlue;
    public AudioSource alarmSource;  
    public UnityEngine.Rendering.Universal.Light2D globalLight; 
        
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float stealthSpeed = 2.5f;


    /// <summary>
    /// برای تغییر سرعت بین نور ابی و قرمز محسوب میشود 
    /// </summary>
    private float flashTimer;

    void Update()
    {
        HandleInputs();
        HandleMovement();
        HandleStateLogic();
    }

    /// <summary>
    /// مدیریت ورودی‌های کیبورد برای تغییر وضعیت 
    /// </summary>
   void HandleInputs()
   {
        /// <summary>
        /// با فشردن کلید کاراکتر بتمن و ماشین جابه‌جا خواهد شد 
        /// </summary>
        if (Input.GetKeyDown(KeyCode.F))
        {
            isBatmobile = !isBatmobile;
            batmanVisual.SetActive(!isBatmobile);
            batmobileVisual.SetActive(isBatmobile);
        }

        /// <summary>
        ///  با فشردن کلید ایجاد حالت stealth
        /// </summary>
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (currentState == BatmanState.Stealth)
                currentState = BatmanState.Normal; 
            else
                currentState = BatmanState.Stealth;
        }

        /// <summary>
        ///  با فشردن کلید ایجاد حالت alert
        /// </summary>        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentState == BatmanState.Alert)
                currentState = BatmanState.Normal; 
            else
                currentState = BatmanState.Alert; 
        }

        /// <summary>
        ///  با فشردن کلید ایجاد حالت normal
        /// </summary>  
        if (Input.GetKeyDown(KeyCode.N))
        {
            currentState = BatmanState.Normal;
        }

        /// <summary>
        ///  فعال کردن signal
        /// </summary>        
        if (Input.GetKeyDown(KeyCode.B))
        {
            batSignal.SetActive(!batSignal.activeSelf);
        }
}

    /// <summary>
    /// مدیریت حرکت کاراکتر 
    /// </summary>
    void HandleMovement()
    {
        /// <summary>
        /// استفاده از input manager 
        /// </summary>
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        float currentSpeed = walkSpeed;

        /// <summary>
        ///  اعمال سرعت با توجه به وضعیت و کلید ها
        /// </summary>
        if (currentState == BatmanState.Stealth)
        {
            currentSpeed = stealthSpeed;
        }
        else if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = runSpeed; 
        }

        /// <summary>
        ///   بردار حرکت و نرمال سازی
        /// </summary>
         Vector3 direction = new Vector3(horizontalInput, verticalInput, 0);

        if (direction.magnitude > 1)
        {
            direction.Normalize();
        }

        transform.position += direction * currentSpeed * Time.deltaTime;

        /// <summary>
        ///  تعیین جهت کاراکتر با توجه به سمت حرکت
        /// </summary>
        if (horizontalInput < 0.01f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = false;
        }
        else if (horizontalInput > -0.01f)
        {
            GetComponentInChildren<SpriteRenderer>().flipX = true;
        }
    }

    /// <summary>
    /// مدیریت حالت ها
    /// </summary>
    void HandleStateLogic()
    {
        /// <summary>
        /// چرخش سیگنال 
        /// </summary>
        if (batSignal.activeSelf)
        {
            batSignal.transform.Rotate(Vector3.forward * 25f * Time.deltaTime);
        }

        /// <summary>
        ///حالت مخفی کاری نور صحنه کم میشود و اگر قبلا در حالت هشدار بوده است آلارم قطع خواهد شد 
        /// </summary>
        if (currentState == BatmanState.Stealth)
        {
            globalLight.intensity = 0.3f;
            
            if (alarmSource.isPlaying) alarmSource.Stop();
            alertLightRed.SetActive(false);
            alertLightBlue.SetActive(false);
        }
        /// <summary>
        ///حالت هشدار که نور صغحه به حالت عادی باز میگردد و با توجه به تایمر نور آبی و قرمز نشان داده میشود 
        /// </summary>
        else if (currentState == BatmanState.Alert)
        {
            globalLight.intensity = 1.0f;
            
            if (!alarmSource.isPlaying) alarmSource.Play();
            flashTimer += Time.deltaTime;
            if (flashTimer > 0.3f)
            {
                alertLightRed.SetActive(!alertLightRed.activeSelf);
                alertLightBlue.SetActive(!alertLightRed.activeSelf);
                flashTimer = 0;
            }
        }
        /// <summary>
        ///حالت نرمال صفحه که اگر در حالت هشدار بوده است آلارم قطع شود 
        /// </summary>
        else
        {
            globalLight.intensity = 1.0f;

            if (alarmSource.isPlaying) alarmSource.Stop();
            alertLightRed.SetActive(false);
            alertLightBlue.SetActive(false);
        }
    }
}
