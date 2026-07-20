using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class CharacterController : MonoBehaviour



{
    public Button[] Buttons; // 유니티 버튼 기능을 배열로 넣고 , Buttons 라는 이름으로 관리하겠다.
    public ButtonAction Character; // 클래스 가져오는 거랑 똑같음
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Buttons[0].onClick.AddListener(Character.MoveUp);       // 상
        Buttons[1].onClick.AddListener(Character.MoveDown);     // 하
        Buttons[2].onClick.AddListener(Character.MoveLeft);     // 좌
        Buttons[3].onClick.AddListener(Character.MoveRight);    // 우



   

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
