using UnityEngine;
using System.Collections;

public class BirdController : MonoBehaviour {

    public float flyPower = 100;

    public AudioClip flyClip;
    public AudioClip gameOverClip;
    public AudioClip point;

    private AudioSource audioSource;
    private Animator anim;
    GameObject obj;
    GameObject gameController;
	// Use this for initialization
	void Start () {
        obj = gameObject;
        audioSource = obj.GetComponent<AudioSource>();
        audioSource.clip = flyClip;
        anim = obj.GetComponent<Animator>();
        anim.SetFloat("flyPower",0);
        anim.SetBool("isDead", false);

        if (gameController == null)
        {
            gameController = GameObject.FindGameObjectWithTag("GameController");
        }
	}
	
	// Update is called once per frame
	void Update () {
	    if (Input.GetKey(KeyCode.Q))
        {
            if (!gameController.GetComponent<GameController>().isEndGame)   // ktra game kết thúc chưa
                audioSource.Play();     // Phát âm thanh hiện tại được gán cho audioSource (trong trường hợp này là clip flyClip)
            obj.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, flyPower));   // Làm chim nhảy lên x không đổi y đổi     
        }
        anim.SetFloat("flyPower", obj.GetComponent<Rigidbody2D>().linearVelocity.y);    // Cập nhật hoạt ảnh của chim dựa trên vận tốc dọc theo y
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        EndGame();
    }    

    void OnTriggerEnter2D(Collider2D other) // Kiểm tra giữa đối tg đi xuyên qua 1 đối tượng khác
    {
        audioSource.clip = point;
        gameController.GetComponent<GameController>().GetPoint();
    }

    void EndGame()
    {
        anim.SetBool("isDead", true);
        audioSource.clip = gameOverClip;
        audioSource.Play();
        gameController.GetComponent<GameController>().EndGame();
    }
}
