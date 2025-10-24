using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int cardID;
    public GameManagerCard gameManagerCard;
    private bool isFlipped;
    public Image cardImage;
    void Start()
    {
        isFlipped = false;
        cardImage.sprite = GameManagerCard.Instance.cardBack;
    }

    public void FlipCard()
    {
        if (isFlipped)
            return;

       if ( gameManagerCard.firstCard == null || gameManagerCard.secondCard == null)
        {
            isFlipped = true; 
            cardImage.sprite = gameManagerCard.cardFaces[cardID];
            gameManagerCard.CardFlipped(this);
        }
    }
    
    public void HideCard()
    {
        isFlipped = false;
        cardImage.sprite = gameManagerCard.cardBack;
    }
}
