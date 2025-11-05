using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    public GameObject[] images;      // 3 ảnh của bạn
    public float speed = 2f;         // tốc độ di chuyển
    private float imageWidth;        // chiều rộng 1 ảnh

    void Start()
    {
        // Lấy chiều rộng từ SpriteRenderer hoặc RectTransform
        imageWidth = images[0].GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        // Di chuyển từng ảnh sang trái
        foreach (GameObject img in images)
        {
            img.transform.Translate(Vector3.left * speed * Time.deltaTime);

            // Nếu ảnh ra khỏi màn hình → đưa ra phía bên phải cuối cùng
            if (img.transform.position.x < -imageWidth)
            {
                float rightMost = GetRightMostX();
                img.transform.position = new Vector3(rightMost + imageWidth, img.transform.position.y, img.transform.position.z);
            }
        }
    }

    float GetRightMostX()
    {
        float maxX = images[0].transform.position.x;
        foreach (GameObject img in images)
        {
            if (img.transform.position.x > maxX)
                maxX = img.transform.position.x;
        }
        return maxX;
    }
}
